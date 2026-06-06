import { Routes } from '@angular/router';

export const VOCABULARY_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/word-list/word-list.component').then(m => m.WordListComponent)
  },
  {
    path: 'new',
    loadComponent: () => import('./components/word-form/word-form.component').then(m => m.WordFormComponent)
  },
  {
    path: ':id',
    loadComponent: () => import('./components/word-detail/word-detail.component').then(m => m.WordDetailComponent)
  },
  {
    path: ':id/edit',
    loadComponent: () => import('./components/word-form/word-form.component').then(m => m.WordFormComponent)
  }
];
