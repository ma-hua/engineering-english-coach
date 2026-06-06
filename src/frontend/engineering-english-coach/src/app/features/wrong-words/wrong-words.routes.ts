import { Routes } from '@angular/router';

export const WRONG_WORDS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/notebook-list/notebook-list.component').then(m => m.NotebookListComponent)
  }
];
