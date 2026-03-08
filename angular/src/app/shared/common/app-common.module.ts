import {CommonModule} from '@angular/common';
import {ModuleWithProviders, NgModule} from '@angular/core';
import {FormsModule, ReactiveFormsModule} from '@angular/forms';
import {AppLocalizationService} from '@app/shared/common/localization/app-localization.service';
import {TemplateCommonModule} from '@shared/common/common.module';
import {UtilsModule} from '@shared/utils/utils.module';
import {ModalModule} from 'ngx-bootstrap/modal';
import {TabsModule} from 'ngx-bootstrap/tabs';
import {BsDropdownModule} from 'ngx-bootstrap/dropdown';
import {
  BsDatepickerModule,
  BsDatepickerConfig,
  BsDaterangepickerConfig,
  BsLocaleService,
} from 'ngx-bootstrap/datepicker';
import {AppAuthService} from './auth/app-auth.service';
import {AppRouteGuard} from './auth/auth-route-guard';
import {EntityTypeHistoryModalComponent} from './entityHistory/entity-type-history-modal.component';
import {EntityChangeDetailModalComponent} from './entityHistory/entity-change-detail-modal.component';
import {DateTimeService} from './timing/date-time.service';
import {NgxBootstrapDatePickerConfigService} from 'assets/ngx-bootstrap/ngx-bootstrap-datepicker-config.service';
import {KendoModule} from '@shared/kendo/kendo.module';
import {MaterialModule} from '@shared/material/material.module';
import {UsersComboComponent} from '@app/shared/common/editors/users-combo.component';
import {OrganizationUnitsComboComponent} from '@app/shared/common/editors/organization-units-combo.component';
import {DocumentActionsComponent} from '@app/shared/common/document-actions/document-actions.component';
import {KeyValueListManagerComponent} from '@app/shared/common/key-value-list-manager/key-value-list-manager.component';
import {
  PasswordInputWithShowButtonComponent
} from '@app/shared/common/password-input-with-show-button/password-input-with-show-button.component';
import {
  OrganizationUnitsMultiSelectComponent
} from '@app/shared/common/editors/organization-units-multi-select.component';

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    ModalModule.forRoot(),
    UtilsModule,
    TemplateCommonModule,
    TabsModule.forRoot(),
    BsDropdownModule.forRoot(),
    BsDatepickerModule.forRoot(),
    KendoModule,
    MaterialModule
  ],
  declarations: [
    EntityTypeHistoryModalComponent,
    EntityChangeDetailModalComponent,
    UsersComboComponent,
    OrganizationUnitsComboComponent,
    OrganizationUnitsMultiSelectComponent,
    DocumentActionsComponent,
    KeyValueListManagerComponent,
    PasswordInputWithShowButtonComponent,
   
],

  exports: [
    EntityTypeHistoryModalComponent,
    EntityChangeDetailModalComponent,
    UsersComboComponent,
    OrganizationUnitsComboComponent,
    OrganizationUnitsMultiSelectComponent,
    DocumentActionsComponent,
    KeyValueListManagerComponent,
    PasswordInputWithShowButtonComponent,

  ],
  providers: [
    DateTimeService,
    AppLocalizationService,
    {provide: BsDatepickerConfig, useFactory: NgxBootstrapDatePickerConfigService.getDatepickerConfig},
    {provide: BsDaterangepickerConfig, useFactory: NgxBootstrapDatePickerConfigService.getDaterangepickerConfig},
    {provide: BsLocaleService, useFactory: NgxBootstrapDatePickerConfigService.getDatepickerLocale},
  ]
})
export class AppCommonModule {
  static forRoot(): ModuleWithProviders<AppCommonModule> {
    return {
      ngModule: AppCommonModule,
      providers: [AppAuthService, AppRouteGuard],
    };
  }
}
