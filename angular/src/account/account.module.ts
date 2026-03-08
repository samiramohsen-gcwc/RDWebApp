import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClientJsonpModule } from '@angular/common/http';
import { HttpClientModule } from '@angular/common/http';
import { ModalModule } from 'ngx-bootstrap/modal';
import { AccountRoutingModule } from './account-routing.module';
import { ServiceProxyModule } from '@shared/service-proxies/service-proxy.module';
import { AccountComponent } from './account.component';
import { LoginComponent } from './login/login.component';
import { RegisterComponent } from './register/register.component';
import { AccountLanguagesComponent } from './layout/account-languages.component';
import { AccountHeaderComponent } from './layout/account-header.component';
import { AccountFooterComponent } from './layout/account-footer.component';

// tenants
import { TenantChangeComponent } from './tenant/tenant-change.component';
import { TenantChangeDialogComponent } from './tenant/tenant-change-dialog.component';
import {UtilsModule} from '@shared/utils/utils.module';
import {TemplateCommonModule} from '@shared/common/common.module';
import {LoginService} from './login/login.service';
import {AccountRouteGuard} from '@account/auth/account-route-guard';
import {OAuthModule} from '@node_modules/angular-oauth2-oidc';
import {NgxCaptchaModule} from '@node_modules/ngx-captcha';
import { RaqamySsoComponent } from './raqamy-sso/raqamy-sso.component';

@NgModule({
    imports: [
        CommonModule,
        FormsModule,
        HttpClientModule,
        HttpClientJsonpModule,
        TemplateCommonModule,
        NgxCaptchaModule,
        UtilsModule,
        ServiceProxyModule,
        AccountRoutingModule,
        ModalModule.forChild(),
        OAuthModule.forRoot(),
    ],
    declarations: [
        RaqamySsoComponent,
        AccountComponent,
        LoginComponent,
        RegisterComponent,
        AccountLanguagesComponent,
        AccountHeaderComponent,
        AccountFooterComponent,
        // tenant
        TenantChangeComponent,
        TenantChangeDialogComponent,
    ],
    providers: [LoginService, AccountRouteGuard],
})
export class AccountModule {

}
