import {NgModule} from '@angular/core';
import {CommonModule} from '@angular/common';
import {FormsModule, ReactiveFormsModule} from '@angular/forms';
import {HttpClientJsonpModule} from '@angular/common/http';
import {HttpClientModule} from '@angular/common/http';
import {ModalModule} from 'ngx-bootstrap/modal';
import {BsDropdownModule} from 'ngx-bootstrap/dropdown';
import {TabsModule} from 'ngx-bootstrap/tabs';
import {BsDatepickerConfig, BsDatepickerModule, BsDaterangepickerConfig, BsLocaleService} from '@node_modules/ngx-bootstrap/datepicker';
import {AppRoutingModule} from './app-routing.module';
import {ServiceProxyModule} from '@shared/service-proxies/service-proxy.module';
import {NgxBootstrapDatePickerConfigService} from '../assets/ngx-bootstrap/ngx-bootstrap-datepicker-config.service';
import {SubheaderModule} from '@app/shared/common/sub-header/subheader.module';
import { NgxSpinnerModule, NgxSpinnerComponent } from 'ngx-spinner';
import {HeaderComponent} from '@app/shared/layout/header/header.component';
import {HeaderLeftNavbarComponent} from '@app/shared/layout/header/header-left-navbar/header-left-navbar.component';
import {HeaderLanguageMenuComponent} from '@app/shared/layout/header/header-language/header-language-menu.component';
import {HeaderUserMenuComponent} from '@app/shared/layout/header/header-user-menu/header-user-menu.component';
import {HeaderMenuComponent} from '@app/shared/layout/header/header-menu/header-menu.component';
import {FooterComponent} from '@app/shared/layout/footer/footer.component';
import {SidebarComponent} from '@app/shared/layout/sidebar/sidebar.component';
import {SidebarLogoComponent} from '@app/shared/layout/sidebar/sidebar-logo/sidebar-logo.component';
import {SidebarUserPanelComponent} from '@app/shared/layout/sidebar/sidebar-user-panel/sidebar-user-panel.component';
import {SidebarMenuComponent} from '@app/shared/layout/sidebar/sidebar-menu/sidebar-menu.component';
import {ThemeSelectorComponent} from '@app/shared/layout/header/theme-selector/theme-selector.component';
import {HeaderNotificationsComponent} from '@app/shared/layout/notifications/header-notifications.component';
import {ChangeProfilePictureModalComponent} from '@app/shared/layout/profile/change-profile-picture-modal.component';
import {AppComponent} from '@app/app.component';
import {MySettingsModalComponent} from '@app/shared/layout/profile/my-settings-modal.component';
import {ChangePasswordModalComponent} from '@app/shared/layout/profile/change-password-modal.component';
import { NotificationsComponent } from './shared/layout/notifications/notifications.component';
import { NotificationSettingsModalComponent } from './shared/layout/notifications/notification-settings-modal.component';
import { UserNotificationHelper } from './shared/layout/notifications/UserNotificationHelper';
import {UtilsModule} from '@shared/utils/utils.module';
import {AppCommonModule} from '@app/shared/common/app-common.module';
import {KendoModule} from '@shared/kendo/kendo.module';
import {MaterialModule} from '@shared/material/material.module';
import {ImageCropperModule} from 'ngx-image-cropper';
import { AssetSourceComponentComponent } from './EmployeeAssetsRecord/asset-source/asset-source.component';
import { AssetTypeComponentComponent } from './EmployeeAssetsRecord/asset-type/asset-type.component';
import { AssetModelComponent } from './EmployeeAssetsRecord/asset-model/asset-model.component';

@NgModule({
    declarations: [
        AppComponent,
        HeaderComponent,
        HeaderLeftNavbarComponent,
        HeaderLanguageMenuComponent,
        HeaderUserMenuComponent,
        HeaderMenuComponent,
        FooterComponent,
        SidebarComponent,
        SidebarLogoComponent,
        SidebarUserPanelComponent,
        SidebarMenuComponent,
        ThemeSelectorComponent,
        NotificationsComponent,
        HeaderNotificationsComponent,
        NotificationSettingsModalComponent,
        ChangeProfilePictureModalComponent,
        MySettingsModalComponent,
        ChangePasswordModalComponent,
        AssetSourceComponentComponent,
        AssetTypeComponentComponent,
        AssetModelComponent ],
    imports: [
        CommonModule,
        FormsModule,
        HttpClientModule,
        HttpClientJsonpModule,
        ModalModule.forRoot(),
        TabsModule.forRoot(),
        BsDropdownModule.forRoot(),
        BsDatepickerModule.forRoot(),
        AppRoutingModule,
        UtilsModule,
        AppCommonModule.forRoot(),
        ServiceProxyModule,
        ImageCropperModule,
        NgxSpinnerModule,
        SubheaderModule,
        KendoModule,
        MaterialModule
    ],
    providers: [
        UserNotificationHelper,
        { provide: BsDatepickerConfig, useFactory: NgxBootstrapDatePickerConfigService.getDatepickerConfig },
        { provide: BsDaterangepickerConfig, useFactory: NgxBootstrapDatePickerConfigService.getDaterangepickerConfig },
        { provide: BsLocaleService, useFactory: NgxBootstrapDatePickerConfigService.getDatepickerLocale },
    ],
    exports: []
})
export class AppModule {
}
