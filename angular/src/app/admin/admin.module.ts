import {NgModule} from '@angular/core';
import {AdminRoutingModule} from './admin-routing.module';
import {
    BsDatepickerConfig,
    BsDatepickerModule,
    BsDaterangepickerConfig,
    BsLocaleService,
} from 'ngx-bootstrap/datepicker';
import {NgxBootstrapDatePickerConfigService} from '../../assets/ngx-bootstrap/ngx-bootstrap-datepicker-config.service';
import {ModalModule} from 'ngx-bootstrap/modal';
import {TabsModule} from 'ngx-bootstrap/tabs';
import {TooltipModule} from 'ngx-bootstrap/tooltip';
import {PopoverModule} from 'ngx-bootstrap/popover';
import {BsDropdownModule} from 'ngx-bootstrap/dropdown';
import {SubheaderModule} from '@app/shared/common/sub-header/subheader.module';
import {HomeComponent} from '@app/admin/home/home.component';
import {AboutComponent} from '@app/admin/about/about.component';
import {RolesComponent} from '@app/admin/roles/roles.component';
import {TenantSettingsComponent} from '@app/admin/settings/tenant-settings/tenant-settings.component';
import {UsersComponent} from '@app/admin/users/users.component';
import {MaintenanceComponent} from '@app/admin/maintenance/maintenance.component';
import {AuditLogsComponent} from '@app/admin/audit-logs/audit-logs.component';
import {AuditLogDetailModalComponent} from '@app/admin/audit-logs/audit-log-detail-modal.component';
import {AddRoleModalComponent} from '@app/admin/organization-units/add-role-modal.component';
import {AddMemberModalComponent} from '@app/admin/organization-units/add-member-modal.component';
import {CreateOrEditUnitModalComponent} from '@app/admin/organization-units/create-or-edit-unit-modal.component';
import {OrganizationTreeComponent} from '@app/admin/organization-units/organization-tree.component';
import {OrganizationUnitMembersComponent} from '@app/admin/organization-units/organization-unit-members.component';
import {OrganizationUnitRolesComponent} from '@app/admin/organization-units/organization-unit-roles.component';
import {OrganizationUnitsComponent} from '@app/admin/organization-units/organization-units.component';
import {AppSharedModule} from '@app/shared/app-shared.module';
import {PermissionTreeModalComponent} from '@app/admin/shared/permission-tree-modal.component';
import {PermissionTreeComponent} from '@app/admin/shared/permission-tree.component';
import {CreateOrEditUserModalComponent} from '@app/admin/users/create-or-edit-user-modal.component';
import {EditUserPermissionsModalComponent} from '@app/admin/users/edit-user-permissions-modal.component';
import {OrganizationUnitsTreeComponent} from '@app/admin/shared/organization-unit-tree.component';
import {CreateOrEditRoleModalComponent} from '@app/admin/roles/create-or-edit-role-modal.component';
import {RoleComboComponent} from '@app/admin/shared/role-combo.component';
import { NgChartsModule } from 'ng2-charts';
import {UtilsModule} from '@shared/utils/utils.module';
import {KendoModule} from '@shared/kendo/kendo.module';
import {MaterialModule} from '@shared/material/material.module';

@NgModule({
    imports: [
        AdminRoutingModule,
        ModalModule.forRoot(),
        TabsModule.forRoot(),
        TooltipModule.forRoot(),
        PopoverModule.forRoot(),
        BsDropdownModule.forRoot(),
        BsDatepickerModule.forRoot(),
        UtilsModule,
        SubheaderModule,
        AppSharedModule,
        NgChartsModule,
        KendoModule,
        MaterialModule
    ],
    declarations: [
        HomeComponent,
        AboutComponent,

        RolesComponent,
        //settings
        TenantSettingsComponent,
        // users
        UsersComponent,
        // admin
        MaintenanceComponent,
        AuditLogsComponent,
        AuditLogDetailModalComponent,
        // ou
        AddRoleModalComponent,
        AddMemberModalComponent,
        CreateOrEditUnitModalComponent,
        OrganizationTreeComponent,
        OrganizationUnitMembersComponent,
        OrganizationUnitRolesComponent,
        OrganizationUnitsComponent,
        PermissionTreeModalComponent,
        PermissionTreeComponent,
        CreateOrEditUserModalComponent,
        EditUserPermissionsModalComponent,
        OrganizationUnitsTreeComponent,
        CreateOrEditRoleModalComponent,
        RoleComboComponent

    ],
    exports: [],
    providers: [
        {provide: BsDatepickerConfig, useFactory: NgxBootstrapDatePickerConfigService.getDatepickerConfig},
        {provide: BsDaterangepickerConfig, useFactory: NgxBootstrapDatePickerConfigService.getDaterangepickerConfig},
        {provide: BsLocaleService, useFactory: NgxBootstrapDatePickerConfigService.getDatepickerLocale},
    ],
})
export class AdminModule {
}
