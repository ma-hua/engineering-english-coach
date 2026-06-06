import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../core/services/api.service';
import { ReviewWordDto, SubmitReviewRequest, SubmitReviewResponse } from '../../shared/models/models';

@Injectable({ providedIn: 'root' })
export class DailyReviewService {
  private readonly api = inject(ApiService);

  getTodaysWords(): Observable<ReviewWordDto[]> {
    return this.api.get<ReviewWordDto[]>('review/today');
  }

  submitReview(request: SubmitReviewRequest): Observable<SubmitReviewResponse> {
    return this.api.post<SubmitReviewResponse>('review/submit', request);
  }
}
