import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../core/services/api.service';
import { ConversationDto, ConversationSummaryDto, StartConversationRequest, SendMessageRequest } from '../../shared/models/models';

@Injectable({ providedIn: 'root' })
export class MeetingSimService {
  private readonly api = inject(ApiService);

  getConversations(): Observable<ConversationSummaryDto[]> {
    return this.api.get<ConversationSummaryDto[]>('conversation');
  }

  getConversation(id: number): Observable<ConversationDto> {
    return this.api.get<ConversationDto>(`conversation/${id}`);
  }

  startConversation(request: StartConversationRequest): Observable<ConversationDto> {
    return this.api.post<ConversationDto>('conversation/start', request);
  }

  sendMessage(conversationId: number, content: string): Observable<ConversationDto> {
    return this.api.post<ConversationDto>(`conversation/${conversationId}/message`, { content } as SendMessageRequest);
  }

  endConversation(id: number): Observable<void> {
    return this.api.post<void>(`conversation/${id}/end`, {});
  }

  pauseConversation(id: number): Observable<void> {
    return this.api.post<void>(`conversation/${id}/pause`, {});
  }

  resumeConversation(id: number): Observable<void> {
    return this.api.post<void>(`conversation/${id}/resume`, {});
  }

  deleteConversation(id: number): Observable<void> {
    return this.api.delete(`conversation/${id}`);
  }

  generateHints(id: number): Observable<string[]> {
    return this.api.post<string[]>(`conversation/${id}/hints`, {});
  }
}
