import { AfterViewChecked, ChangeDetectionStrategy, Component, effect, ElementRef, inject, OnDestroy, OnInit, signal, ViewChild } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatChipsModule } from '@angular/material/chips';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MeetingSimService } from '../../meeting-sim.service';
import { ConversationDto, ConversationMessageDto } from '../../../../shared/models/models';
import { SpeechService } from '../../../../core/services/speech.service';

@Component({
  selector: 'app-chat-interface',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterLink, FormsModule,
    MatCardModule, MatButtonModule, MatIconModule,
    MatFormFieldModule, MatInputModule, MatExpansionModule, MatChipsModule, MatTooltipModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './chat-interface.component.html',
  styleUrl: './chat-interface.component.scss',
})
export class ChatInterfaceComponent implements OnInit, AfterViewChecked, OnDestroy {
  @ViewChild('messagesEnd') private messagesEnd!: ElementRef;

  private readonly route = inject(ActivatedRoute);
  private readonly meetingSvc = inject(MeetingSimService);
  readonly speech = inject(SpeechService);

  conversation = signal<ConversationDto | null>(null);
  messageInput = '';
  sending = signal(false);
  hints = signal<string[]>([]);
  loadingHints = signal(false);
  private shouldScroll = false;
  private lastMessageCount = 0;
  private voiceBaseText = '';

  constructor() {
    effect(() => {
      const transcript = this.speech.transcript();
      if (!this.speech.recording()) {
        return;
      }

      const trimmed = transcript.trim();
      this.messageInput = trimmed
        ? (this.voiceBaseText ? `${this.voiceBaseText} ${trimmed}` : trimmed)
        : this.voiceBaseText;
    });
  }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.params['id']);
    this.meetingSvc.getConversation(id).subscribe(c => {
      this.conversation.set(c);
      this.lastMessageCount = c.messages.length;
      this.shouldScroll = true;

      // Auto-speak the AI opening message if conversation is active and has messages
      if (c.isActive && c.messages.length > 0) {
        const lastAssistant = c.messages.filter(m => m.role === 'assistant').pop();
        if (lastAssistant) {
          this.speakMessage(lastAssistant.content);
        }
      }
    });
  }

  ngAfterViewChecked(): void {
    if (this.shouldScroll) {
      this.scrollToBottom();
      this.shouldScroll = false;
    }
  }

  ngOnDestroy(): void {
    this.speech.abortRecording();
    this.speech.stopSpeaking();
  }

  speakMessage(content: string): void {
    this.speech.speak(content, 0.9);
  }

  stopSpeaking(): void {
    this.speech.stopSpeaking();
  }

  toggleVoiceInput(): void {
    if (this.speech.recording()) {
      this.speech.stopRecording().subscribe(text => {
        if (text) {
          const finalText = text.trim();
          this.messageInput = finalText
            ? (this.voiceBaseText ? `${this.voiceBaseText} ${finalText}` : finalText)
            : this.voiceBaseText;
        }
        this.voiceBaseText = '';
      });
    } else {
      this.voiceBaseText = this.messageInput.trim();
      void this.speech.startRecording();
    }
  }

  requestHints(): void {
    const conv = this.conversation();
    if (!conv || this.loadingHints()) return;
    this.loadingHints.set(true);
    this.hints.set([]);
    this.meetingSvc.generateHints(conv.id).subscribe({
      next: (h) => { this.hints.set(h); this.loadingHints.set(false); },
      error: () => { this.loadingHints.set(false); }
    });
  }

  useHint(text: string): void {
    this.messageInput = text;
    this.hints.set([]);
  }

  send(): void {
    const content = this.messageInput.trim();
    const conv = this.conversation();
    if (!content || !conv || !conv.isActive) return;

    this.sending.set(true);
    this.messageInput = '';

    this.meetingSvc.sendMessage(conv.id, content).subscribe(updated => {
      this.conversation.set(updated);
      this.sending.set(false);
      this.shouldScroll = true;

      // Auto-speak the latest assistant response
      const lastAssistant = updated.messages.filter(m => m.role === 'assistant').pop();
      if (lastAssistant && updated.messages.length > this.lastMessageCount) {
        this.speakMessage(lastAssistant.content);
      }
      this.lastMessageCount = updated.messages.length;
    });
  }

  endConversation(): void {
    const conv = this.conversation();
    if (!conv) return;
    this.speech.stopSpeaking();
    this.meetingSvc.endConversation(conv.id).subscribe(() => {
      this.meetingSvc.getConversation(conv.id).subscribe(c => this.conversation.set(c));
    });
  }

  pauseConversation(): void {
    const conv = this.conversation();
    if (!conv || !conv.isActive) return;
    this.meetingSvc.pauseConversation(conv.id).subscribe(() => {
      this.meetingSvc.getConversation(conv.id).subscribe(c => this.conversation.set(c));
    });
  }

  resumeConversation(): void {
    const conv = this.conversation();
    if (!conv || !conv.isPaused) return;
    this.meetingSvc.resumeConversation(conv.id).subscribe(() => {
      this.meetingSvc.getConversation(conv.id).subscribe(c => this.conversation.set(c));
    });
  }

  hasFeedback(msg: ConversationMessageDto): boolean {
    return !!(msg.grammarFeedback || msg.vocabularyFeedback || msg.betterWording);
  }

  private scrollToBottom(): void {
    try { this.messagesEnd?.nativeElement?.scrollIntoView({ behavior: 'smooth' }); } catch {}
  }
}
