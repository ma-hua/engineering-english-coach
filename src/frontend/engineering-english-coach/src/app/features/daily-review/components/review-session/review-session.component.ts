import { ChangeDetectionStrategy, Component, inject, OnInit, signal, computed } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { DailyReviewService } from '../../daily-review.service';
import { ReviewWordDto, ReviewResult, SubmitReviewResponse } from '../../../../shared/models/models';
import { SpeechService } from '../../../../core/services/speech.service';

@Component({
  selector: 'app-review-session',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [MatCardModule, MatButtonModule, MatIconModule, MatProgressBarModule],
  templateUrl: './review-session.component.html',
  styleUrl: './review-session.component.scss',
})
export class ReviewSessionComponent implements OnInit {
  private readonly reviewService = inject(DailyReviewService);
  private readonly speech = inject(SpeechService);

  words = signal<ReviewWordDto[]>([]);
  currentIndex = signal(0);
  showAnswer = signal(false);
  sessionComplete = signal(false);
  results: Array<{ wordId: number; result: ReviewResult }> = [];
  lastResponse = signal<SubmitReviewResponse | null>(null);

  readonly currentWord = computed(() => this.words()[this.currentIndex()]);
  readonly progress = computed(() => {
    const total = this.words().length;
    return total === 0 ? 0 : (this.currentIndex() / total) * 100;
  });
  readonly totalWords = computed(() => this.words().length);
  readonly dontKnowCount = computed(() => this.results.filter(r => r.result === 'DontKnow').length);
  readonly unsureCount = computed(() => this.results.filter(r => r.result === 'Unsure').length);
  readonly knowCount = computed(() => this.results.filter(r => r.result === 'Know').length);

  ngOnInit(): void {
    this.reviewService.getTodaysWords().subscribe(words => this.words.set(words));
  }

  revealAnswer(): void {
    this.showAnswer.set(true);
  }

  submitResult(result: ReviewResult): void {
    const word = this.currentWord();
    if (!word) return;

    this.reviewService.submitReview({ wordId: word.wordId, result }).subscribe(response => {
      this.results.push({ wordId: word.wordId, result });
      this.lastResponse.set(response);

      const nextIdx = this.currentIndex() + 1;
      if (nextIdx >= this.words().length) {
        this.sessionComplete.set(true);
      } else {
        this.currentIndex.set(nextIdx);
        this.showAnswer.set(false);
      }
    });
  }

  restart(): void {
    this.reviewService.getTodaysWords().subscribe(words => {
      this.words.set(words);
      this.currentIndex.set(0);
      this.showAnswer.set(false);
      this.sessionComplete.set(false);
      this.results = [];
    });
  }

  speak(text: string): void {
    this.speech.speak(text);
  }

  speakWordWithMeaning(): void {
    const word = this.currentWord();
    if (!word) return;
    this.speech.speak(`${word.term}. ${word.meaning}`);
  }
}
