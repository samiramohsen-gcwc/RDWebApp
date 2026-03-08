import {NgModule} from '@angular/core';
import {RouterModule} from '@angular/router';
import {AppComponent} from './app.component';
import {AppRouteGuard} from '@app/shared/common/auth/auth-route-guard';
import {NotificationsComponent} from '@app/shared/layout/notifications/notifications.component';

@NgModule({
    imports: [
        RouterModule.forChild([
            {
                path: 'app',
                component: AppComponent,
                canActivate: [AppRouteGuard],
                canActivateChild: [AppRouteGuard],
                children: [
                    {
                        path: '',
                        children: [
                            { path: 'notifications', component: NotificationsComponent },
                            { path: '', redirectTo: '/app/admin/home', pathMatch: 'full' },
                        ],
                    },
                    {
                        path: 'admin',
                        loadChildren: () => import('./admin/admin.module').then(m => m.AdminModule),
                        data: { preload: true },
                        canLoad: [AppRouteGuard],
                    },
                    {
                        path: 'template',
                        loadChildren: () => import('./template/template.module').then(m => m.templateModule),
                        data: { preload: true },
                        canLoad: [AppRouteGuard],
                    },
                    {
                        path: '**',
                        redirectTo: 'notifications',
                    }
                ]
            }
        ])
    ],
    exports: [RouterModule]
})
export class AppRoutingModule {
}
