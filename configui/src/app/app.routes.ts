import { Routes } from '@angular/router';

export const routes: Routes = [
    { 
        path: '',
        loadComponent: () => import('./comps/pages/home/home.component').then(m => m.HomeComponent),
        canActivate: []
    },
    {
        path: 'error-page/:code',
        loadComponent: () => import('./comps/common/error-page/error-page.component').then(c => c.ErrorPageComponent),
        canActivate: []
    },
    {
        path: 'listeners',
        loadComponent: () => import('./comps/pages/event-listeners/event-listeners.component').then(c => c.EventListenersComponent),
        canActivate: []
    },
    {
        path: 'import-listeners',
        loadComponent: () => import('./comps/pages/import-event-listeners/import-event-listeners.component').then(c => c.ImportEventListenersComponent),
        canActivate: []
    },    
    {
        path: 'listeners/create',
        loadComponent: () => import('./comps/pages/event-listeners/create-listener/create-listener.component').then(c => c.CreateListenerComponent),
        canActivate: []
    },
    {
        path: 'admin/setup',
        loadComponent: () => import('./comps/adminpg/initial-setup/initial-setup.component').then(c => c.InitialSetupComponent),
        data: {
            hideHeaders: true
        }
    },
    {
        path: 'listeners/bulk',
        loadComponent: () => import('./comps/pages/event-listeners/new-bulk-sync/new-bulk-sync.component').then(c => c.NewBulkSyncComponent),
        canActivate: []
    },
    {
        path: 'settings',
        loadComponent: () => import('./comps/pages/instance-settings/instance-settings.component').then(c => c.InstanceSettingsComponent),
        canActivate: []
    },
    {
        path: 'targets',
        loadComponent: () => import('./comps/pages/targets/targets.component').then(c => c.TargetsComponent),
        canActivate: []
    },
    {
        path: 'logfiles',
        loadComponent: () => import('./comps/pages/logs/logs.component').then(c => c.LogsComponent),
        canActivate: []
    }
];
