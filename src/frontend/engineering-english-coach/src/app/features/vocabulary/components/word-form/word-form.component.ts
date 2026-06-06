import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar } from '@angular/material/snack-bar';
import { COMMA, ENTER } from '@angular/cdk/keycodes';
import { MatChipInputEvent } from '@angular/material/chips';
import { VocabularyService } from '../../vocabulary.service';
import { WordCategory, WordDifficulty } from '../../../../shared/models/models';

@Component({
  selector: 'app-word-form',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterLink, ReactiveFormsModule,
    MatFormFieldModule, MatInputModule, MatSelectModule,
    MatButtonModule, MatChipsModule, MatIconModule,
  ],
  templateUrl: './word-form.component.html',
})
export class WordFormComponent implements OnInit {
  private readonly vocab = inject(VocabularyService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);
  private readonly fb = inject(FormBuilder);

  isEditMode = false;
  wordId?: number;
  tags = signal<string[]>([]);
  readonly separatorKeysCodes = [ENTER, COMMA] as const;

  readonly categories: WordCategory[] = ['Scrum', 'Agile', 'DevOps', 'Kubernetes', 'AzureDevOps', 'CloudNative', 'MedicalSoftware', 'GeneralWorkplace'];
  readonly difficulties: WordDifficulty[] = ['Beginner', 'Intermediate', 'Advanced'];

  form = this.fb.group({
    term: ['', [Validators.required, Validators.maxLength(200)]],
    meaning: ['', [Validators.required, Validators.maxLength(1000)]],
    chineseMeaning: [''],
    category: ['' as WordCategory, Validators.required],
    difficulty: ['' as WordDifficulty, Validators.required],
    source: [''],
    notes: [''],
  });

  ngOnInit(): void {
    this.wordId = this.route.snapshot.params['id'];
    this.isEditMode = !!this.wordId;

    if (this.isEditMode && this.wordId) {
      this.vocab.getWord(this.wordId).subscribe(word => {
        this.form.patchValue(word as any);
        this.tags.set(word.tags ?? []);
      });
    }
  }

  addTag(event: MatChipInputEvent): void {
    const value = (event.value || '').trim();
    if (value) this.tags.update(t => [...t, value]);
    event.chipInput!.clear();
  }

  removeTag(tag: string): void {
    this.tags.update(t => t.filter(x => x !== tag));
  }

  submit(): void {
    if (this.form.invalid) return;
    const value = this.form.getRawValue();
    const request = { ...value, tags: this.tags() } as any;

    const obs = this.isEditMode && this.wordId
      ? this.vocab.updateWord(this.wordId, request)
      : this.vocab.createWord(request);

    obs.subscribe(() => {
      this.snackBar.open(`Word ${this.isEditMode ? 'updated' : 'created'} successfully.`, 'OK', { duration: 3000 });
      this.router.navigate(['/vocabulary']);
    });
  }
}
