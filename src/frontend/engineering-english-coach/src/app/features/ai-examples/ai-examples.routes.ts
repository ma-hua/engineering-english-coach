import { Routes } from '@angular/router';

export const AI_EXAMPLES_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/examples-list/examples-list.component').then(m => m.ExamplesListComponent)
  }
];
