import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatSnackBar } from '@angular/material/snack-bar';
import { DatePipe } from '@angular/common';
import { MeetingSimService } from '../../meeting-sim.service';
import { ConversationSummaryDto } from '../../../../shared/models/models';

@Component({
  selector: 'app-meeting-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, MatCardModule, MatButtonModule, MatIconModule, MatChipsModule, DatePipe],
  template: `
    <div class="flex-row mb-16">
      <h1>Meeting Simulations</h1>
      <span class="spacer"></span>
      <button mat-flat-button color="primary" routerLink="new">
        <mat-icon>add</mat-icon> New Simulation
      </button>
    </div>

    @for (conv of conversations(); track conv.id) {
      <mat-card class="mb-16 meeting-card">
        <mat-card-header [routerLink]="[conv.id]" style="cursor:pointer; flex:1">
          <mat-card-title>{{ conv.meetingActivityName }}</mat-card-title>
          <mat-card-subtitle>{{ conv.userRoleName }} with {{ conv.counterpartRoleName }} · {{ conv.difficultyProfileName }} · {{ conv.startedAt | date:'medium' }}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content [routerLink]="[conv.id]" style="cursor:pointer">
          <p>{{ conv.messageCount }} messages
            @if (conv.isPaused) { <mat-chip color="accent" selected>Paused</mat-chip> }
            @else if (!conv.endedAt) { <mat-chip color="primary" selected>Active</mat-chip> }
            @else { <mat-chip>Completed</mat-chip> }
          </p>
        </mat-card-content>
        <mat-card-actions align="end">
          <button mat-icon-button color="warn" (click)="deleteConversation(conv.id, $event)" title="Delete">
            <mat-icon>delete</mat-icon>
          </button>
        </mat-card-actions>
      </mat-card>
    }

    @if (conversations().length === 0) {
      <p>No simulations yet. <a routerLink="new">Start your first meeting simulation.</a></p>
    }
  `,
  styles: [`
    .meeting-card { display: flex; flex-direction: column; }
  `]
})
export class MeetingListComponent implements OnInit {
  private readonly meetingSvc = inject(MeetingSimService);
  private readonly snackBar = inject(MatSnackBar);
  conversations = signal<ConversationSummaryDto[]>([]);

  ngOnInit(): void {
    this.loadConversations();
  }

  private loadConversations(): void {
    this.meetingSvc.getConversations().subscribe(c => this.conversations.set(c));
  }

  deleteConversation(id: number, event: Event): void {
    event.stopPropagation();
    event.preventDefault();
    this.meetingSvc.deleteConversation(id).subscribe({
      next: () => {
        this.conversations.update(list => list.filter(c => c.id !== id));
        this.snackBar.open('Simulation deleted.', 'OK', { duration: 3000 });
      },
      error: () => this.snackBar.open('Failed to delete.', 'OK', { duration: 3000 }),
    });
  }
}
