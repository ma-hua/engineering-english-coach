import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialog } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { VocabularyService } from '../../vocabulary.service';
import { WordDto, WordCategory, WordDifficulty } from '../../../../shared/models/models';
import { ConfirmDialogComponent } from '../../../../shared/components/confirm-dialog/confirm-dialog.component';
import { SpeechService } from '../../../../core/services/speech.service';

@Component({
  selector: 'app-word-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterLink, FormsModule, DatePipe,
    MatTableModule, MatButtonModule, MatIconModule,
    MatInputModule, MatFormFieldModule, MatSelectModule, MatChipsModule,
  ],
  templateUrl: './word-list.component.html',
})
export class WordListComponent implements OnInit {
  private readonly vocab = inject(VocabularyService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);
  private readonly speech = inject(SpeechService);

  readonly words = this.vocab.words;
  readonly displayedColumns = ['term', 'category', 'difficulty', 'reviewCount', 'nextReviewDate', 'actions'];

  search = '';
  category: WordCategory | '' = '';
  difficulty: WordDifficulty | '' = '';

  readonly categories: WordCategory[] = ['Scrum', 'Agile', 'DevOps', 'Kubernetes', 'AzureDevOps', 'CloudNative', 'MedicalSoftware', 'GeneralWorkplace'];
  readonly difficulties: WordDifficulty[] = ['Beginner', 'Intermediate', 'Advanced'];

  ngOnInit(): void {
    this.loadWords();
  }

  loadWords(): void {
    this.vocab.loadWords(
      this.search || undefined,
      this.category || undefined,
      this.difficulty || undefined
    ).subscribe();
  }

  deleteWord(word: WordDto): void {
    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: { title: 'Delete Word', message: `Delete "${word.term}"? This cannot be undone.`, confirmLabel: 'Delete' }
    });

    ref.afterClosed().subscribe(confirmed => {
      if (confirmed) {
        this.vocab.deleteWord(word.id).subscribe(() => {
          this.snackBar.open(`"${word.term}" deleted.`, 'OK', { duration: 3000 });
          this.loadWords();
        });
      }
    });
  }

  speak(text: string): void {
    this.speech.speak(text);
  }
}
