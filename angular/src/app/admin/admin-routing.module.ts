import {NgModule} from '@angular/core';
import {NavigationEnd, Router, RouterModule} from '@angular/router';
import {RolesComponent} from '@app/admin/roles/roles.component';
import {TenantSettingsComponent} from './settings/tenant-settings/tenant-settings.component';
import {AuditLogsComponent} from '@app/admin/audit-logs/audit-logs.component';
import {MaintenanceComponent} from '@app/admin/maintenance/maintenance.component';
import {OrganizationUnitsComponent} from '@app/admin/organization-units/organization-units.component';
import {AboutComponent} from '@app/admin/about/about.component';
import {HomeComponent} from '@app/admin/home/home.component';
import {UsersComponent} from '@app/admin/users/users.component';

@NgModule({
    imports: [
        RouterModule.forChild([
            {
                path: '',
                children: [
                    {
                        path: 'home',
                        component: HomeComponent,
                    },
                    {
                        path: 'about',
                        component: AboutComponent,
                    },
                    {
                        path: 'users',
                        component: UsersComponent,
                        data: {permission: 'Pages.Administration.Users'},
                    },
                    {
                        path: 'roles',
                        component: RolesComponent,
                        data: {permission: 'Pages.Administration.Roles'},
                    },
                    {
                        path: 'tenantSettings',
                        component: TenantSettingsComponent,
                        data: {permission: 'Pages.Administration.Tenant.Settings'}
                    },
                    {
                        path: 'auditLogs',
                        component: AuditLogsComponent,
                        data: {permission: 'Pages.Administration.AuditLogs'},
                    },
                    {
                        path: 'maintenance',
                        component: MaintenanceComponent,
                        data: {permission: 'Pages.Administration.Host.Maintenance'},
                    },
                    {
                        path: 'organization-units',
                        component: OrganizationUnitsComponent,
                        data: {permission: 'Pages.Administration.OrganizationUnits'},
                    },
                    {path: '', redirectTo: 'home', pathMatch: 'full'},
                    {path: '**', redirectTo: 'home'},
                ],
            },
        ]),
    ],
    exports: [RouterModule],
})
export class AdminRoutingModule {
    constructor(private router: Router) {
        router.events.subscribe((event) => {
            if (event instanceof NavigationEnd) {
                window.scroll(0, 0);
            }
        });
    }
}
