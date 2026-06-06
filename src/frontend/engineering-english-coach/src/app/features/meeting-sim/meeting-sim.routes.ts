import { Routes } from '@angular/router';

export const MEETING_SIM_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./components/meeting-list/meeting-list.component').then(m => m.MeetingListComponent)
  },
  {
    path: 'new',
    loadComponent: () => import('./components/meeting-setup/meeting-setup.component').then(m => m.MeetingSetupComponent)
  },
  {
    path: ':id',
    loadComponent: () => import('./components/chat-interface/chat-interface.component').then(m => m.ChatInterfaceComponent)
  }
];
