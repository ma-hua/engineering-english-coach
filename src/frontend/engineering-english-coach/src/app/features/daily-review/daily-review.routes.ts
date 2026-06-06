import { Routes } from '@angular/router';

export const DAILY_REVIEW_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/review-session/review-session.component').then(m => m.ReviewSessionComponent)
  }
];
