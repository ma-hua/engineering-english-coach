import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../core/services/api.service';
import { AIExampleDto } from '../../shared/models/models';

@Injectable({ providedIn: 'root' })
export class AIExamplesService {
  private readonly api = inject(ApiService);

  getExamples(wordId: number): Observable<AIExampleDto[]> {
    return this.api.get<AIExampleDto[]>(`aiexamples/words/${wordId}`);
  }

  generateExamples(wordId: number, regenerate = false): Observable<AIExampleDto[]> {
    return this.api.post<AIExampleDto[]>(`aiexamples/words/${wordId}/generate?regenerate=${regenerate}`, {});
  }

  deleteExample(exampleId: number): Observable<void> {
    return this.api.delete(`aiexamples/${exampleId}`);
  }
}
