import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../core/services/api.service';
import { WrongWordDto } from '../../shared/models/models';

@Injectable({ providedIn: 'root' })
export class WrongWordsService {
  private readonly api = inject(ApiService);

  getWrongWords(): Observable<WrongWordDto[]> {
    return this.api.get<WrongWordDto[]>('wrongwords');
  }

  resolveWrongWord(wordId: number): Observable<void> {
    return this.api.post<void>(`wrongwords/${wordId}/resolve`, {});
  }
}
