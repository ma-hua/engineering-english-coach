import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../core/services/api.service';
import { PhraseDto, WordCategory } from '../../shared/models/models';

@Injectable({ providedIn: 'root' })
export class PhraseLibraryService {
  private readonly api = inject(ApiService);

  getPhrases(search?: string, category?: WordCategory): Observable<PhraseDto[]> {
    return this.api.get<PhraseDto[]>('phrases', { search, category });
  }
}
