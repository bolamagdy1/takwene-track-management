import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'tracks' },
  {
    path: 'tracks',
    title: 'Tracks · Takwene',
    loadComponent: () => import('./tracks/track-list').then((m) => m.TrackList),
  },
  {
    path: 'tracks/:id',
    title: 'Track · Takwene',
    loadComponent: () => import('./tracks/track-detail').then((m) => m.TrackDetail),
  },
  { path: '**', redirectTo: 'tracks' },
];
