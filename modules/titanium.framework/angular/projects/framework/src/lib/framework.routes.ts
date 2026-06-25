import { RouterOutletComponent } from '@abp/ng.core';
import { Routes } from '@angular/router';

export const FRAMEWORK_ROUTES: Routes = [
  {
    path: '',
    pathMatch: 'full',
    component: RouterOutletComponent,
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./components/framework.component').then(c => c.FrameworkComponent),
      },
    ],
  },
];
