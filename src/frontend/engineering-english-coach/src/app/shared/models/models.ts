export type WordCategory = 'Scrum' | 'Agile' | 'DevOps' | 'Kubernetes' | 'AzureDevOps' | 'CloudNative' | 'MedicalSoftware' | 'GeneralWorkplace';
export type WordDifficulty = 'Beginner' | 'Intermediate' | 'Advanced';
export type ReviewResult = 'DontKnow' | 'Unsure' | 'Know';
export type MeetingScenario = 'DailyStandup' | 'SprintPlanning' | 'SprintReview' | 'SprintRetrospective' | 'PiPlanning' | 'FeatureBash' | 'IncidentInvestigation' | 'RootCauseAnalysis' | 'ArchitectureReview' | 'CodeReview' | 'ProductionSupport';
export type CommunicationScenario = 'CasualConversation' | 'SimpleTechnicalDiscussion' | 'MeetingReport' | 'RequirementCommunication' | 'FormalWritten';
export type ParticipantRole = 'ScrumMaster' | 'Developer' | 'QA' | 'ProductOwner' | 'DevOpsEngineer' | 'TechnicalLead';
export type MeetingActivityType = 'DailyStandup' | 'SprintPlanning' | 'BacklogGrooming' | 'SprintRetrospective' | 'DependencyDiscussion';
export type CommunicationDifficultyProfile = 'BasicSpokenEnglish' | 'TechnicalDiscussion' | 'RequirementDiscussion' | 'FormalMeeting';
export type AIExampleContext = 'Scrum' | 'DevOps' | 'Architecture' | 'MedicalSoftware';

export interface WordDto {
  id: number;
  term: string;
  meaning: string;
  chineseMeaning?: string;
  category: WordCategory;
  categoryName: string;
  difficulty: WordDifficulty;
  difficultyName: string;
  source?: string;
  notes?: string;
  tags: string[];
  createdAt: string;
  updatedAt: string;
  nextReviewDate?: string;
  reviewCount: number;
  hasAIExamples: boolean;
}

export interface CreateWordRequest {
  term: string;
  meaning: string;
  chineseMeaning?: string;
  category: WordCategory;
  difficulty: WordDifficulty;
  source?: string;
  notes?: string;
  tags?: string[];
}

export interface UpdateWordRequest extends CreateWordRequest {
  id?: number;
}

export interface ImportResult {
  imported: number;
  failed: number;
  errors: string[];
}

export interface ReviewWordDto {
  wordId: number;
  term: string;
  meaning: string;
  chineseMeaning?: string;
  categoryName: string;
  difficultyName: string;
  tags: string[];
  aiExamples: ReviewAIExampleDto[];
  reviewCount: number;
  lastReviewedAt?: string;
}

export interface ReviewAIExampleDto {
  id: number;
  context: AIExampleContext;
  contextName: string;
  sentence: string;
}

export interface AIExampleDto {
  id: number;
  context: AIExampleContext;
  contextName: string;
  sentence: string;
}

export interface SubmitReviewRequest {
  wordId: number;
  result: ReviewResult;
}

export interface SubmitReviewResponse {
  wordId: number;
  result: ReviewResult;
  nextReviewDate: string;
  nextInterval: number;
  addedToWrongWordNotebook: boolean;
}

export interface PhraseDto {
  id: number;
  text: string;
  meaning: string;
  explanation: string;
  examples: string[];
  category: WordCategory;
  categoryName: string;
  aiExamples: PhraseAIExampleDto[];
}

export interface PhraseAIExampleDto {
  contextName: string;
  sentence: string;
}

export interface WrongWordDto {
  entryId: number;
  wordId: number;
  term: string;
  meaning: string;
  categoryName: string;
  failureCount: number;
  lastFailedAt: string;
  isResolved: boolean;
}

export interface ConversationSummaryDto {
  id: number;
  userRoleName: string;
  counterpartRoleName: string;
  meetingActivityName: string;
  difficultyProfileName: string;
  startedAt: string;
  endedAt?: string;
  pausedAt?: string;
  isPaused: boolean;
  messageCount: number;
}

export interface ConversationDto {
  id: number;
  userRole: ParticipantRole;
  userRoleName: string;
  counterpartRole: ParticipantRole;
  counterpartRoleName: string;
  meetingActivity: MeetingActivityType;
  meetingActivityName: string;
  difficultyProfile: CommunicationDifficultyProfile;
  difficultyProfileName: string;
  cefrLevel: string;
  startedAt: string;
  endedAt?: string;
  pausedAt?: string;
  isActive: boolean;
  isPaused: boolean;
  messages: ConversationMessageDto[];
}

export interface ConversationMessageDto {
  id: number;
  role: string;
  content: string;
  grammarFeedback?: string;
  vocabularyFeedback?: string;
  betterWording?: string;
  sentAt: string;
}

export interface StartConversationRequest {
  userRole: ParticipantRole;
  counterpartRole: ParticipantRole;
  meetingActivity: MeetingActivityType;
  difficultyProfile: CommunicationDifficultyProfile;
}

export interface SendMessageRequest {
  content: string;
}
