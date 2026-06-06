import { Routes } from '@angular/router';

export const PHRASE_LIBRARY_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/phrase-list/phrase-list.component').then(m => m.PhraseListComponent)
  }
];
