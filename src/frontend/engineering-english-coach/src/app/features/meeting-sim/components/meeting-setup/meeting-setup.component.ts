import { ChangeDetectionStrategy, Component, inject, computed, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MeetingSimService } from '../../meeting-sim.service';
import { CommunicationDifficultyProfile, MeetingActivityType, ParticipantRole } from '../../../../shared/models/models';

interface RoleOption {
  value: ParticipantRole;
  label: string;
}

interface MeetingActivityOption {
  value: MeetingActivityType;
  label: string;
  description: string;
  recommendedCounterpart: ParticipantRole;
}

interface DifficultyOption {
  value: CommunicationDifficultyProfile;
  label: string;
  description: string;
  cefr: string;
}

@Component({
  selector: 'app-meeting-setup',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, ReactiveFormsModule, MatFormFieldModule, MatSelectModule, MatButtonModule, MatCardModule],
  template: `
    <h1>New Conversation Practice</h1>
    <p class="subtitle">Choose your meeting activity, AI counterpart, and communication difficulty before you start practicing.</p>

    <form [formGroup]="form" (ngSubmit)="start()" class="flex-col gap-16" style="max-width:560px">
      <mat-form-field appearance="outline" class="full-width">
        <mat-label>Your Role</mat-label>
        <mat-select formControlName="userRole">
          @for (role of roleOptions; track role.value) {
            <mat-option [value]="role.value">{{ role.label }}</mat-option>
          }
        </mat-select>
      </mat-form-field>

      <mat-form-field appearance="outline" class="full-width">
        <mat-label>Meeting Activity</mat-label>
        <mat-select formControlName="meetingActivity" (selectionChange)="onMeetingActivityChange($event.value)">
          @for (activity of meetingActivityOptions; track activity.value) {
            <mat-option [value]="activity.value">
              {{ activity.label }}
            </mat-option>
          }
        </mat-select>
      </mat-form-field>

      <mat-form-field appearance="outline" class="full-width">
        <mat-label>AI Counterpart</mat-label>
        <mat-select formControlName="counterpartRole">
          @for (role of roleOptions; track role.value) {
            <mat-option [value]="role.value">{{ role.label }}</mat-option>
          }
        </mat-select>
      </mat-form-field>

      <mat-form-field appearance="outline" class="full-width">
        <mat-label>Communication Difficulty</mat-label>
        <mat-select formControlName="difficultyProfile" (selectionChange)="selectedDifficultyValue.set($event.value)">
          @for (difficulty of difficultyOptions; track difficulty.value) {
            <mat-option [value]="difficulty.value">
              {{ difficulty.label }}
            </mat-option>
          }
        </mat-select>
      </mat-form-field>

      <mat-card class="scenario-info" appearance="outlined">
        <mat-card-content>
          @if (selectedMeetingActivity(); as activity) {
            <p><strong>{{ activity.label }}</strong></p>
            <p>{{ activity.description }}</p>
            <p class="hint-text">Recommended counterpart: {{ getRoleLabel(activity.recommendedCounterpart) }}</p>
          } @else {
            <p>Select a meeting activity to see details.</p>
          }
        </mat-card-content>
      </mat-card>

      <mat-card class="scenario-info" appearance="outlined">
        <mat-card-content>
          @if (selectedDifficulty(); as difficulty) {
            <p><strong>{{ difficulty.label }}</strong> · CEFR {{ difficulty.cefr }}</p>
            <p>{{ difficulty.description }}</p>
          } @else {
            <p>Select a difficulty profile to see how the AI will adjust its language.</p>
          }
        </mat-card-content>
      </mat-card>

      <div class="flex-row gap-16">
        <button mat-button type="button" routerLink="/meeting-sim">Cancel</button>
        <button mat-flat-button color="primary" type="submit" [disabled]="form.invalid">Start Practice</button>
      </div>
    </form>
  `,
  styles: [`
    .subtitle { color: rgba(0,0,0,0.6); margin-bottom: 16px; }
    .scenario-info { margin: 8px 0; }
    .scenario-info p { margin: 4px 0; }
    .hint-text { color: rgba(0,0,0,0.6); }
  `]
})
export class MeetingSetupComponent {
  private readonly meetingSvc = inject(MeetingSimService);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);

  readonly roleOptions: RoleOption[] = [
    { value: 'ScrumMaster', label: 'Scrum Master' },
    { value: 'Developer', label: 'Developer' },
    { value: 'QA', label: 'QA Engineer' },
    { value: 'ProductOwner', label: 'Product Owner' },
    { value: 'DevOpsEngineer', label: 'DevOps Engineer' },
    { value: 'TechnicalLead', label: 'Technical Lead' }
  ];

  readonly meetingActivityOptions: MeetingActivityOption[] = [
    {
      value: 'DailyStandup',
      label: 'Daily Standup',
      description: 'Practice short progress updates, blockers, and next steps in a live scrum setting.',
      recommendedCounterpart: 'ScrumMaster'
    },
    {
      value: 'SprintPlanning',
      label: 'Sprint Planning',
      description: 'Practice scope alignment, estimation, tradeoffs, and sprint commitment conversations.',
      recommendedCounterpart: 'ProductOwner'
    },
    {
      value: 'BacklogGrooming',
      label: 'Backlog Grooming',
      description: 'Practice clarifying stories, edge cases, dependencies, and acceptance criteria before delivery.',
      recommendedCounterpart: 'ProductOwner'
    },
    {
      value: 'SprintRetrospective',
      label: 'Sprint Retrospective',
      description: 'Practice reflection, feedback, and improvement discussions after a sprint ends.',
      recommendedCounterpart: 'ScrumMaster'
    },
    {
      value: 'DependencyDiscussion',
      label: 'Dependency Discussion',
      description: 'Practice cross-team alignment around blockers, ownership, delivery risks, and unblock actions.',
      recommendedCounterpart: 'TechnicalLead'
    }
  ];

  readonly difficultyOptions: DifficultyOption[] = [
    {
      value: 'BasicSpokenEnglish',
      label: 'Basic Spoken English',
      description: 'Simpler spoken meeting English for short updates and confident participation.',
      cefr: 'A2-B1'
    },
    {
      value: 'TechnicalDiscussion',
      label: 'Technical Discussion',
      description: 'Practical engineering language for implementation details, risks, and technical tradeoffs.',
      cefr: 'B1-B2'
    },
    {
      value: 'RequirementDiscussion',
      label: 'Requirement Discussion',
      description: 'Requirement-focused language for scope alignment, acceptance criteria, and negotiation.',
      cefr: 'B2-C1'
    },
    {
      value: 'FormalMeeting',
      label: 'Formal Meeting',
      description: 'More polished, structured meeting English for formal reviews and stakeholder-facing discussions.',
      cefr: 'C1-C2'
    }
  ];

  selectedMeetingActivityValue = signal<MeetingActivityType | ''>('DailyStandup');
  selectedDifficultyValue = signal<CommunicationDifficultyProfile | ''>('BasicSpokenEnglish');

  selectedMeetingActivity = computed<MeetingActivityOption | null>(() => {
    const val = this.selectedMeetingActivityValue();
    return val ? this.meetingActivityOptions.find(activity => activity.value === val) ?? null : null;
  });

  selectedDifficulty = computed<DifficultyOption | null>(() => {
    const val = this.selectedDifficultyValue();
    return val ? this.difficultyOptions.find(difficulty => difficulty.value === val) ?? null : null;
  });

  form = this.fb.group({
    userRole: ['Developer' as ParticipantRole, Validators.required],
    meetingActivity: ['DailyStandup' as MeetingActivityType, Validators.required],
    counterpartRole: ['ScrumMaster' as ParticipantRole, Validators.required],
    difficultyProfile: ['BasicSpokenEnglish' as CommunicationDifficultyProfile, Validators.required],
  });

  getRoleLabel(role: ParticipantRole): string {
    return this.roleOptions.find(option => option.value === role)?.label ?? role;
  }

  onMeetingActivityChange(activity: MeetingActivityType): void {
    this.selectedMeetingActivityValue.set(activity);
    const recommendation = this.meetingActivityOptions.find(option => option.value === activity)?.recommendedCounterpart;
    if (recommendation) {
      this.form.patchValue({ counterpartRole: recommendation });
    }
  }

  start(): void {
    if (this.form.invalid) return;
    const { userRole, meetingActivity, counterpartRole, difficultyProfile } = this.form.getRawValue();
    this.meetingSvc.startConversation({
      userRole: userRole!,
      meetingActivity: meetingActivity!,
      counterpartRole: counterpartRole!,
      difficultyProfile: difficultyProfile!
    }).subscribe(conv => {
      this.router.navigate(['/meeting-sim', conv.id]);
    });
  }
}
