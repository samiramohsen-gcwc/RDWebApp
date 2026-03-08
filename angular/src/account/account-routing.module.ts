import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';
import { LoginComponent } from './login/login.component';
import { RegisterComponent } from './register/register.component';
import { AccountComponent } from './account.component';
import { AccountRouteGuard } from './auth/account-route-guard';
import { RaqamySsoComponent } from './raqamy-sso/raqamy-sso.component';

@NgModule({
    imports: [
        RouterModule.forChild([
            {
                path: '',
                component: AccountComponent,
                children: [
                    { path: 'login', component: LoginComponent,  canActivate: [AccountRouteGuard] },
                    { path: 'raqamy-sso', component: RaqamySsoComponent, canActivate: [AccountRouteGuard] },
                    { path: 'register', component: RegisterComponent ,  canActivate: [AccountRouteGuard]}
                ]
            }
        ])
    ],
    exports: [
        RouterModule
    ]
})
export class AccountRoutingModule { }
