import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { forkJoin } from 'rxjs';
import { VocabularyService } from '../vocabulary/vocabulary.service';
import { DailyReviewService } from '../daily-review/daily-review.service';
import { WrongWordsService } from '../wrong-words/wrong-words.service';

interface DashboardStats {
  totalWords: number;
  wordsForReview: number;
  wrongWordsCount: number;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, MatCardModule, MatButtonModule, MatIconModule],
  template: `
    <h1>Dashboard</h1>
    <p>Welcome to Engineering English Coach!</p>

    <div class="stats-grid mb-24">
      <mat-card>
        <mat-card-content class="stat-card">
          <mat-icon class="stat-icon">menu_book</mat-icon>
          <div>
            <div class="stat-value">{{ stats()?.totalWords ?? '...' }}</div>
            <div class="stat-label">Total Words</div>
          </div>
        </mat-card-content>
        <mat-card-actions>
          <button mat-button routerLink="/vocabulary">View All</button>
        </mat-card-actions>
      </mat-card>

      <mat-card>
        <mat-card-content class="stat-card">
          <mat-icon class="stat-icon" [style.color]="(stats()?.wordsForReview ?? 0) > 0 ? '#f57c00' : '#388e3c'">today</mat-icon>
          <div>
            <div class="stat-value">{{ stats()?.wordsForReview ?? '...' }}</div>
            <div class="stat-label">Due for Review</div>
          </div>
        </mat-card-content>
        <mat-card-actions>
          <button mat-flat-button color="primary" routerLink="/review">Start Review</button>
        </mat-card-actions>
      </mat-card>

      <mat-card>
        <mat-card-content class="stat-card">
          <mat-icon class="stat-icon" [style.color]="(stats()?.wrongWordsCount ?? 0) > 0 ? '#d32f2f' : '#388e3c'">error_outline</mat-icon>
          <div>
            <div class="stat-value">{{ stats()?.wrongWordsCount ?? '...' }}</div>
            <div class="stat-label">Wrong Words</div>
          </div>
        </mat-card-content>
        <mat-card-actions>
          <button mat-button routerLink="/wrong-words">View Notebook</button>
        </mat-card-actions>
      </mat-card>
    </div>

    <h2>Quick Actions</h2>
    <div class="quick-actions flex-row gap-16">
      <button mat-stroked-button routerLink="/vocabulary/new"><mat-icon>add</mat-icon> Add Word</button>
      <button mat-stroked-button routerLink="/meeting-sim/new"><mat-icon>groups</mat-icon> Start Simulation</button>
      <button mat-stroked-button routerLink="/phrases"><mat-icon>format_quote</mat-icon> Phrase Library</button>
    </div>
  `,
  styles: [`
    .stats-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 16px; }
    .stat-card { display: flex; align-items: center; gap: 16px; padding: 16px; }
    .stat-icon { font-size: 40px; height: 40px; width: 40px; color: #5c6bc0; }
    .stat-value { font-size: 32px; font-weight: 700; }
    .stat-label { color: #666; font-size: 14px; }
    .quick-actions { flex-wrap: wrap; }
  `]
})
export class DashboardComponent implements OnInit {
  private readonly vocab = inject(VocabularyService);
  private readonly reviewSvc = inject(DailyReviewService);
  private readonly wrongWordsSvc = inject(WrongWordsService);

  stats = signal<DashboardStats | null>(null);

  ngOnInit(): void {
    forkJoin({
      words: this.vocab.loadWords(),
      review: this.reviewSvc.getTodaysWords(),
      wrong: this.wrongWordsSvc.getWrongWords(),
    }).subscribe(({ words, review, wrong }) => {
      this.stats.set({
        totalWords: words.length,
        wordsForReview: review.length,
        wrongWordsCount: wrong.length,
      });
    });
  }
}
