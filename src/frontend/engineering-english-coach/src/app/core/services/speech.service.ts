import { Injectable, signal } from '@angular/core';
import { Observable, Subject } from 'rxjs';

/**
 * Speech service providing:
 *  - TTS via browser built-in SpeechSynthesis
 *  - STT via browser PCM capture -> backend WebSocket proxy -> Qwen realtime ASR
 */
@Injectable({ providedIn: 'root' })
export class SpeechService {
  readonly speaking = signal(false);
  readonly recording = signal(false);
  get listening() { return this.recording; }
  readonly transcript = signal('');
  readonly error = signal<string | null>(null);

  get isRecognitionSupported(): boolean {
    return typeof WebSocket !== 'undefined' && !!navigator.mediaDevices?.getUserMedia && !!window.AudioContext;
  }

  private readonly synthesis = window.speechSynthesis;

  private mediaStream: MediaStream | null = null;
  private audioContext: AudioContext | null = null;
  private sourceNode: MediaStreamAudioSourceNode | null = null;
  private processorNode: ScriptProcessorNode | null = null;
  private mutedSink: GainNode | null = null;
  private socket: WebSocket | null = null;
  private connectResolver: (() => void) | null = null;
  private connectRejecter: ((reason?: unknown) => void) | null = null;
  private finalTranscript$?: Subject<string>;

  constructor() {
    window.speechSynthesis.onvoiceschanged = () => this.synthesis.getVoices();
  }

  speak(text: string, rate = 0.9): void {
    this.stopSpeaking();
    const utterance = new SpeechSynthesisUtterance(text);
    utterance.lang = 'en-US';
    utterance.rate = rate;
    utterance.pitch = 1;

    const voice = this.pickEnglishVoice();
    if (voice) utterance.voice = voice;

    utterance.onstart = () => this.speaking.set(true);
    utterance.onend = () => this.speaking.set(false);
    utterance.onerror = () => this.speaking.set(false);

    this.synthesis.speak(utterance);
  }

  stopSpeaking(): void {
    this.synthesis.cancel();
    this.speaking.set(false);
  }

  async startRecording(): Promise<void> {
    if (this.recording()) return;
    if (!this.isRecognitionSupported) {
      this.error.set('Realtime voice input is not supported in this browser.');
      return;
    }

    this.abortRecording();
    this.error.set(null);
    this.transcript.set('');

    try {
      this.mediaStream = await navigator.mediaDevices.getUserMedia({ audio: true });
    } catch {
      this.error.set('Microphone access denied. Please allow microphone access in your browser settings.');
      return;
    }

    try {
      await this.openRealtimeSocket();
      await this.startPcmStreaming();
      this.recording.set(true);
    } catch (error) {
      console.error('[SpeechService] Failed to start realtime voice input:', error);
      this.error.set('Failed to start realtime voice input. Please try again.');
      this.abortRecording();
    }
  }

  stopRecording(): Observable<string> {
    const subject = new Subject<string>();

    if (!this.socket) {
      queueMicrotask(() => {
        subject.next(this.transcript());
        subject.complete();
      });
      return subject.asObservable();
    }

    this.finalTranscript$ = subject;
    this.recording.set(false);
    this.stopAudioPipeline();
    this.sendSocketEvent({ type: 'stop' });

    return subject.asObservable();
  }

  abortRecording(): void {
    this.recording.set(false);
    this.stopAudioPipeline();
    this.finalizeTranscript(this.transcript());
    this.closeSocket();
    this.releaseMediaStream();
  }

  clearError(): void {
    this.error.set(null);
  }

  private async openRealtimeSocket(): Promise<void> {
    this.closeSocket();

    await new Promise<void>((resolve, reject) => {
      this.connectResolver = resolve;
      this.connectRejecter = reject;

      const socket = new WebSocket(this.buildRealtimeSocketUrl());
      this.socket = socket;

      socket.onopen = () => {
        this.sendSocketEvent({ type: 'start', language: 'en' });
      };

      socket.onmessage = (event) => {
        try {
          const message = JSON.parse(String(event.data)) as RealtimeSpeechMessage;
          this.handleSocketMessage(message);
        } catch (error) {
          console.error('[SpeechService] Failed to parse speech event:', error);
        }
      };

      socket.onerror = () => {
        this.error.set('Realtime speech connection failed.');
        this.connectRejecter?.(new Error('socket error'));
        this.connectResolver = null;
        this.connectRejecter = null;
      };

      socket.onclose = () => {
        if (this.connectRejecter) {
          this.connectRejecter(new Error('socket closed before ready'));
          this.connectResolver = null;
          this.connectRejecter = null;
        }
        if (this.recording()) {
          this.recording.set(false);
          this.error.set('Realtime speech connection was closed.');
        }
      };
    });
  }

  private async startPcmStreaming(): Promise<void> {
    this.audioContext = new AudioContext();
    this.sourceNode = this.audioContext.createMediaStreamSource(this.mediaStream!);
    this.processorNode = this.audioContext.createScriptProcessor(4096, 1, 1);
    this.mutedSink = this.audioContext.createGain();
    this.mutedSink.gain.value = 0;

    this.processorNode.onaudioprocess = (event) => {
      if (!this.recording() || !this.socket || this.socket.readyState !== WebSocket.OPEN) {
        return;
      }

      const input = event.inputBuffer.getChannelData(0);
      const pcmChunk = this.convertFloat32ToPcm16(input, this.audioContext?.sampleRate ?? 16000, 16000);
      if (pcmChunk.byteLength === 0) {
        return;
      }

      const pcmBuffer = pcmChunk.buffer.slice(
        pcmChunk.byteOffset,
        pcmChunk.byteOffset + pcmChunk.byteLength
      );

      this.sendSocketEvent({
        type: 'audio',
        audio: this.arrayBufferToBase64(pcmBuffer)
      });
    };

    this.sourceNode.connect(this.processorNode);
    this.processorNode.connect(this.mutedSink);
    this.mutedSink.connect(this.audioContext.destination);
  }

  private handleSocketMessage(message: RealtimeSpeechMessage): void {
    switch (message.type) {
      case 'ready':
        this.connectResolver?.();
        this.connectResolver = null;
        this.connectRejecter = null;
        break;
      case 'partial':
        this.transcript.set(message.text ?? '');
        break;
      case 'final':
        this.transcript.set(message.text ?? '');
        this.finalizeTranscript(message.text ?? '');
        break;
      case 'finished':
        this.finalizeTranscript(this.transcript());
        this.closeSocket();
        this.releaseMediaStream();
        break;
      case 'error':
        this.error.set(message.message ?? 'Realtime speech failed.');
        this.connectRejecter?.(new Error(message.message ?? 'speech error'));
        this.connectResolver = null;
        this.connectRejecter = null;
        this.finalizeTranscript('');
        this.closeSocket();
        this.releaseMediaStream();
        break;
    }
  }

  private finalizeTranscript(text: string): void {
    if (this.finalTranscript$) {
      this.finalTranscript$.next(text);
      this.finalTranscript$.complete();
      this.finalTranscript$ = undefined;
    }
  }

  private stopAudioPipeline(): void {
    this.processorNode?.disconnect();
    this.sourceNode?.disconnect();
    this.mutedSink?.disconnect();
    this.processorNode = null;
    this.sourceNode = null;
    this.mutedSink = null;

    if (this.audioContext) {
      void this.audioContext.close();
      this.audioContext = null;
    }
  }

  private closeSocket(): void {
    if (this.socket && this.socket.readyState < WebSocket.CLOSING) {
      this.socket.close();
    }
    this.socket = null;
  }

  private releaseMediaStream(): void {
    this.mediaStream?.getTracks().forEach(track => track.stop());
    this.mediaStream = null;
  }

  private sendSocketEvent(payload: object): void {
    if (!this.socket || this.socket.readyState !== WebSocket.OPEN) {
      return;
    }

    this.socket.send(JSON.stringify(payload));
  }

  private buildRealtimeSocketUrl(): string {
    const protocol = window.location.protocol === 'https:' ? 'wss:' : 'ws:';
    return `${protocol}//${window.location.host}/ws/speech/realtime`;
  }

  private convertFloat32ToPcm16(input: Float32Array, sourceSampleRate: number, targetSampleRate: number): Int16Array {
    if (sourceSampleRate === targetSampleRate) {
      return this.floatTo16BitPcm(input);
    }

    const ratio = sourceSampleRate / targetSampleRate;
    const targetLength = Math.max(1, Math.round(input.length / ratio));
    const output = new Float32Array(targetLength);

    let inputIndex = 0;
    for (let outputIndex = 0; outputIndex < targetLength; outputIndex++) {
      const nextInputIndex = Math.min(input.length, Math.round((outputIndex + 1) * ratio));
      let sum = 0;
      let count = 0;
      for (; inputIndex < nextInputIndex; inputIndex++) {
        sum += input[inputIndex];
        count++;
      }
      output[outputIndex] = count > 0 ? sum / count : 0;
    }

    return this.floatTo16BitPcm(output);
  }

  private floatTo16BitPcm(input: Float32Array): Int16Array {
    const output = new Int16Array(input.length);
    for (let i = 0; i < input.length; i++) {
      const sample = Math.max(-1, Math.min(1, input[i]));
      output[i] = sample < 0 ? sample * 0x8000 : sample * 0x7fff;
    }
    return output;
  }

  private arrayBufferToBase64(buffer: ArrayBufferLike): string {
    const bytes = new Uint8Array(buffer);
    const chunkSize = 0x8000;
    let binary = '';

    for (let index = 0; index < bytes.length; index += chunkSize) {
      const chunk = bytes.subarray(index, index + chunkSize);
      binary += String.fromCharCode(...chunk);
    }

    return btoa(binary);
  }

  private pickEnglishVoice(): SpeechSynthesisVoice | null {
    const voices = this.synthesis.getVoices();
    if (voices.length === 0) return null;
    return (
      voices.find(v => v.lang === 'en-US' && v.name.includes('Google')) ??
      voices.find(v => v.lang === 'en-US') ??
      voices.find(v => v.lang.startsWith('en')) ??
      null
    );
  }
}

type RealtimeSpeechMessage = {
  type: 'ready' | 'partial' | 'final' | 'error' | 'finished';
  text?: string;
  message?: string;
};
