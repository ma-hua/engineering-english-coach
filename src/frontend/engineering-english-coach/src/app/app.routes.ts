import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadChildren: () => import('./features/dashboard/dashboard.routes').then(m => m.DASHBOARD_ROUTES)
  },
  {
    path: 'vocabulary',
    loadChildren: () => import('./features/vocabulary/vocabulary.routes').then(m => m.VOCABULARY_ROUTES)
  },
  {
    path: 'review',
    loadChildren: () => import('./features/daily-review/daily-review.routes').then(m => m.DAILY_REVIEW_ROUTES)
  },
  {
    path: 'ai-examples',
    loadChildren: () => import('./features/ai-examples/ai-examples.routes').then(m => m.AI_EXAMPLES_ROUTES)
  },
  {
    path: 'meeting-sim',
    loadChildren: () => import('./features/meeting-sim/meeting-sim.routes').then(m => m.MEETING_SIM_ROUTES)
  },
  {
    path: 'phrases',
    loadChildren: () => import('./features/phrase-library/phrase-library.routes').then(m => m.PHRASE_LIBRARY_ROUTES)
  },
  {
    path: 'wrong-words',
    loadChildren: () => import('./features/wrong-words/wrong-words.routes').then(m => m.WRONG_WORDS_ROUTES)
  },
  { path: '**', redirectTo: 'dashboard' }
];
