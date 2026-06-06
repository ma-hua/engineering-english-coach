import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatBadgeModule } from '@angular/material/badge';
import { MatSnackBar } from '@angular/material/snack-bar';
import { DatePipe } from '@angular/common';
import { WrongWordsService } from '../../wrong-words.service';
import { WrongWordDto } from '../../../../shared/models/models';

@Component({
  selector: 'app-notebook-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [MatTableModule, MatButtonModule, MatIconModule, MatBadgeModule, DatePipe],
  template: `
    <h1>Wrong Word Notebook</h1>
    <p>Words you answered "Don't Know" during review sessions.</p>

    <table mat-table [dataSource]="words()" class="full-width mat-elevation-z2">
      <ng-container matColumnDef="term">
        <th mat-header-cell *matHeaderCellDef>Term</th>
        <td mat-cell *matCellDef="let w"><strong>{{ w.term }}</strong></td>
      </ng-container>
      <ng-container matColumnDef="meaning">
        <th mat-header-cell *matHeaderCellDef>Meaning</th>
        <td mat-cell *matCellDef="let w">{{ w.meaning }}</td>
      </ng-container>
      <ng-container matColumnDef="failureCount">
        <th mat-header-cell *matHeaderCellDef>Failures</th>
        <td mat-cell *matCellDef="let w">
          <span [matBadge]="w.failureCount" matBadgeColor="warn" matBadgeOverlap="false">
            &nbsp;&nbsp;&nbsp;&nbsp;
          </span>
        </td>
      </ng-container>
      <ng-container matColumnDef="lastFailed">
        <th mat-header-cell *matHeaderCellDef>Last Failed</th>
        <td mat-cell *matCellDef="let w">{{ w.lastFailedAt | date:'mediumDate' }}</td>
      </ng-container>
      <ng-container matColumnDef="actions">
        <th mat-header-cell *matHeaderCellDef></th>
        <td mat-cell *matCellDef="let w">
          <button mat-icon-button color="primary" (click)="resolve(w)" title="Mark Resolved">
            <mat-icon>check_circle</mat-icon>
          </button>
        </td>
      </ng-container>

      <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
      <tr mat-row *matRowDef="let row; columns: displayedColumns;"></tr>

      @if (words().length === 0) {
        <tr class="mat-row">
          <td class="mat-cell text-center" [attr.colspan]="displayedColumns.length">
            No wrong words! Great job! Keep reviewing to stay on track.
          </td>
        </tr>
      }
    </table>
  `
})
export class NotebookListComponent implements OnInit {
  private readonly wrongWordsSvc = inject(WrongWordsService);
  private readonly snackBar = inject(MatSnackBar);

  words = signal<WrongWordDto[]>([]);
  readonly displayedColumns = ['term', 'meaning', 'failureCount', 'lastFailed', 'actions'];

  ngOnInit(): void { this.load(); }

  load(): void {
    this.wrongWordsSvc.getWrongWords().subscribe(w => this.words.set(w));
  }

  resolve(word: WrongWordDto): void {
    this.wrongWordsSvc.resolveWrongWord(word.wordId).subscribe(() => {
      this.snackBar.open(`"${word.term}" marked as resolved.`, 'OK', { duration: 3000 });
      this.load();
    });
  }
}
