import { inject, Injectable, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { ApiService } from '../../core/services/api.service';
import { WordDto, CreateWordRequest, UpdateWordRequest, ImportResult, WordCategory, WordDifficulty } from '../../shared/models/models';

@Injectable({ providedIn: 'root' })
export class VocabularyService {
  private readonly api = inject(ApiService);
  private _words = signal<WordDto[]>([]);
  readonly words = this._words.asReadonly();

  loadWords(search?: string, category?: WordCategory, difficulty?: WordDifficulty): Observable<WordDto[]> {
    return this.api.get<WordDto[]>('words', { search, category, difficulty }).pipe(
      tap(words => this._words.set(words))
    );
  }

  getWord(id: number): Observable<WordDto> {
    return this.api.get<WordDto>(`words/${id}`);
  }

  createWord(request: CreateWordRequest): Observable<WordDto> {
    return this.api.post<WordDto>('words', request);
  }

  updateWord(id: number, request: UpdateWordRequest): Observable<WordDto> {
    return this.api.put<WordDto>(`words/${id}`, request);
  }

  deleteWord(id: number): Observable<void> {
    return this.api.delete<void>(`words/${id}`);
  }

  importCsv(file: File): Observable<ImportResult> {
    const formData = new FormData();
    formData.append('file', file);
    return this.api.post<ImportResult>('words/import', formData);
  }
}
