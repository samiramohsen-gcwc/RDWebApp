import { NgModule } from '@angular/core';
import { HTTP_INTERCEPTORS } from '@angular/common/http';
import {AppHttpInterceptor, RefreshTokenService} from 'app-ng2-module';

import * as ApiServiceProxies from './service-proxies';
import {LeaderRefreshTokenService} from '@app/shared/common/auth/leader-refresh-token.service';

@NgModule({
    providers: [

        ApiServiceProxies.ReportsServiceProxy,
        ApiServiceProxies.TenantSettingsServiceProxy,
        ApiServiceProxies.PermissionServiceProxy,
        ApiServiceProxies.CommonLookupServiceProxy,
        ApiServiceProxies.ProfileServiceProxy,
        ApiServiceProxies.WebLogServiceProxy,
        ApiServiceProxies.CachingServiceProxy,
        ApiServiceProxies.AuditLogServiceProxy,
        ApiServiceProxies.OrganizationUnitServiceProxy,
        ApiServiceProxies.RoleServiceProxy,
        ApiServiceProxies.SessionServiceProxy,
        ApiServiceProxies.TenantServiceProxy,
        ApiServiceProxies.UserServiceProxy,
        ApiServiceProxies.TokenAuthServiceProxy,
        ApiServiceProxies.AccountServiceProxy,
        ApiServiceProxies.ConfigurationServiceProxy,
        ApiServiceProxies.NotificationServiceProxy,
        { provide: RefreshTokenService, useClass: LeaderRefreshTokenService },
        { provide: HTTP_INTERCEPTORS, useClass: AppHttpInterceptor, multi: true }
    ]
})
export class ServiceProxyModule { }
