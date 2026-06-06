import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { PhraseLibraryService } from '../../phrase-library.service';
import { PhraseDto, WordCategory } from '../../../../shared/models/models';
import { SpeechService } from '../../../../core/services/speech.service';

@Component({
  selector: 'app-phrase-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [FormsModule, MatCardModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatIconModule, MatButtonModule],
  template: `
    <h1>Phrase Library</h1>

    <div class="flex-row gap-16 mb-16">
      <mat-form-field appearance="outline">
        <mat-label>Search</mat-label>
        <input matInput [(ngModel)]="search" (ngModelChange)="load()" placeholder="Search phrases..." />
        <mat-icon matSuffix>search</mat-icon>
      </mat-form-field>

      <mat-form-field appearance="outline">
        <mat-label>Category</mat-label>
        <mat-select [(ngModel)]="category" (ngModelChange)="load()">
          <mat-option value="">All</mat-option>
          @for (cat of categories; track cat) {
            <mat-option [value]="cat">{{ cat }}</mat-option>
          }
        </mat-select>
      </mat-form-field>
    </div>

    @for (phrase of phrases(); track phrase.id) {
      <mat-card class="mb-16">
        <mat-card-header>
          <mat-card-title>
            "{{ phrase.text }}"
            <button mat-icon-button (click)="speak(phrase.text)" title="Listen">
              <mat-icon>volume_up</mat-icon>
            </button>
          </mat-card-title>
          <mat-card-subtitle>{{ phrase.category }}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <p><strong>Meaning:</strong> {{ phrase.meaning }}</p>
          <p><em>{{ phrase.explanation }}</em></p>
          @if (phrase.examples.length > 0) {
            <ul>
              @for (ex of phrase.examples; track $index) {
                <li class="flex-row">
                  <span>{{ ex }}</span>
                  <button mat-icon-button (click)="speak(ex)" title="Listen">
                    <mat-icon>volume_up</mat-icon>
                  </button>
                </li>
              }
            </ul>
          }
        </mat-card-content>
      </mat-card>
    }

    @if (phrases().length === 0) {
      <p>No phrases found.</p>
    }
  `
})
export class PhraseListComponent implements OnInit {
  private readonly phraseSvc = inject(PhraseLibraryService);
  private readonly speech = inject(SpeechService);
  phrases = signal<PhraseDto[]>([]);
  search = '';
  category: WordCategory | '' = '';
  readonly categories: WordCategory[] = ['Scrum', 'Agile', 'DevOps', 'Kubernetes', 'AzureDevOps', 'CloudNative', 'MedicalSoftware', 'GeneralWorkplace'];

  ngOnInit(): void { this.load(); }

  load(): void {
    this.phraseSvc.getPhrases(this.search || undefined, this.category || undefined)
      .subscribe(p => this.phrases.set(p));
  }

  speak(text: string): void {
    this.speech.speak(text);
  }
}
