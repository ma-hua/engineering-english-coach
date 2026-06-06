import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar } from '@angular/material/snack-bar';
import { VocabularyService } from '../../../vocabulary/vocabulary.service';
import { AIExamplesService } from '../../ai-examples.service';
import { WordDto, AIExampleDto } from '../../../../shared/models/models';
import { SpeechService } from '../../../../core/services/speech.service';

interface WordWithExamples {
  word: WordDto;
  examples: AIExampleDto[];
}

@Component({
  selector: 'app-examples-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, MatCardModule, MatButtonModule, MatIconModule],
  template: `
    <h1>AI Examples</h1>
    <p>AI-generated example sentences for your vocabulary words in different engineering contexts.</p>

    @for (item of items(); track item.word.id) {
      <mat-card class="mb-16">
        <mat-card-header>
          <mat-card-title>{{ item.word.term }}</mat-card-title>
          <mat-card-subtitle>{{ item.word.meaning }}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          @for (ex of item.examples; track ex.id) {
            <div class="example-item">
              <div class="example-text">
                <strong>{{ ex.contextName }}:</strong> {{ ex.sentence }}
              </div>
              <div class="example-actions">
                <button mat-icon-button (click)="speak(ex.sentence)" title="Listen">
                  <mat-icon>volume_up</mat-icon>
                </button>
                <button mat-icon-button color="warn" (click)="deleteExample(item.word.id, ex.id)" title="Delete">
                  <mat-icon>delete</mat-icon>
                </button>
              </div>
            </div>
          }
          @if (item.examples.length === 0) {
            <p><em>No examples generated yet.</em></p>
          }
        </mat-card-content>
        <mat-card-actions>
          <button mat-button (click)="speak(item.word.term)">
            <mat-icon>volume_up</mat-icon> Pronounce Word
          </button>
          <button mat-button (click)="generate(item.word.id, false)">
            <mat-icon>auto_awesome</mat-icon> Generate
          </button>
          @if (item.examples.length > 0) {
            <button mat-button (click)="generate(item.word.id, true)">
              <mat-icon>refresh</mat-icon> Regenerate
            </button>
          }
        </mat-card-actions>
      </mat-card>
    }

    @if (items().length === 0) {
      <p>Add vocabulary words to generate AI examples. <a routerLink="/vocabulary/new">Add a word.</a></p>
    }
  `,
  styles: [`
    .example-item {
      display: flex;
      align-items: center;
      justify-content: space-between;
      margin-bottom: 8px;
    }
    .example-text { flex: 1; }
    .example-actions { display: flex; gap: 4px; }
  `]
})
export class ExamplesListComponent implements OnInit {
  private readonly vocab = inject(VocabularyService);
  private readonly aiSvc = inject(AIExamplesService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly speech = inject(SpeechService);

  items = signal<WordWithExamples[]>([]);

  ngOnInit(): void {
    this.loadAll();
  }

  private loadAll(): void {
    this.vocab.loadWords().subscribe(words => {
      const withExamples: WordWithExamples[] = words.map(w => ({ word: w, examples: [] }));
      this.items.set(withExamples);
      words.filter(w => w.hasAIExamples).forEach(w => {
        this.aiSvc.getExamples(w.id).subscribe(examples => {
          this.items.update(items => items.map(i => i.word.id === w.id ? { ...i, examples } : i));
        });
      });
    });
  }

  generate(wordId: number, regenerate: boolean): void {
    this.aiSvc.generateExamples(wordId, regenerate).subscribe(examples => {
      this.items.update(items => items.map(i => i.word.id === wordId ? { ...i, examples } : i));
      this.snackBar.open('Examples generated!', 'OK', { duration: 3000 });
    });
  }

  deleteExample(wordId: number, exampleId: number): void {
    this.aiSvc.deleteExample(exampleId).subscribe({
      next: () => {
        this.items.update(items => items.map(i =>
          i.word.id === wordId
            ? { ...i, examples: i.examples.filter(e => e.id !== exampleId) }
            : i
        ));
        this.snackBar.open('Example deleted.', 'OK', { duration: 3000 });
      },
      error: () => this.snackBar.open('Failed to delete example.', 'OK', { duration: 3000 }),
    });
  }

  speak(text: string): void {
    this.speech.speak(text);
  }
}
