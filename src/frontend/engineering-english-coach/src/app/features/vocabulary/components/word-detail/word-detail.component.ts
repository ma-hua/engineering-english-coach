import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { MatSnackBar } from '@angular/material/snack-bar';
import { VocabularyService } from '../../vocabulary.service';
import { AIExampleDto, WordDto } from '../../../../shared/models/models';
import { AIExamplesService } from '../../../ai-examples/ai-examples.service';
import { SpeechService } from '../../../../core/services/speech.service';

@Component({
  selector: 'app-word-detail',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, MatCardModule, MatButtonModule, MatIconModule, MatChipsModule, MatDividerModule],
  templateUrl: './word-detail.component.html',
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
export class WordDetailComponent implements OnInit {
  private readonly vocab = inject(VocabularyService);
  private readonly aiExamples = inject(AIExamplesService);
  private readonly route = inject(ActivatedRoute);
  private readonly snackBar = inject(MatSnackBar);
  private readonly speech = inject(SpeechService);

  word = signal<WordDto | null>(null);
  examples = signal<AIExampleDto[]>([]);
  generating = signal(false);

  ngOnInit(): void {
    const id = Number(this.route.snapshot.params['id']);
    this.loadWord(id);
  }

  private loadWord(id: number): void {
    this.vocab.getWord(id).subscribe(w => {
      this.word.set(w);
      if (w.hasAIExamples) {
        this.aiExamples.getExamples(w.id).subscribe(ex => this.examples.set(ex));
      }
    });
  }

  generateExamples(regenerate = false): void {
    const w = this.word();
    if (!w) return;
    this.generating.set(true);
    this.aiExamples.generateExamples(w.id, regenerate).subscribe({
      next: (examples) => {
        this.examples.set(examples);
        this.vocab.getWord(w.id).subscribe(updated => this.word.set(updated));
        this.snackBar.open('AI examples generated!', 'OK', { duration: 3000 });
        this.generating.set(false);
      },
      error: () => {
        this.snackBar.open('Failed to generate examples.', 'OK', { duration: 3000 });
        this.generating.set(false);
      },
    });
  }

  deleteExample(exampleId: number): void {
    this.aiExamples.deleteExample(exampleId).subscribe({
      next: () => {
        this.examples.update(ex => ex.filter(e => e.id !== exampleId));
        this.snackBar.open('Example deleted.', 'OK', { duration: 3000 });
      },
      error: () => this.snackBar.open('Failed to delete example.', 'OK', { duration: 3000 }),
    });
  }

  speak(text: string): void {
    this.speech.speak(text);
  }
}
