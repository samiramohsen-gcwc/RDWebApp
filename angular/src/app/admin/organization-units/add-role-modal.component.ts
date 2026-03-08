import {Component, Inject, Injector, OnInit} from '@angular/core';
import {
    FindOrganizationUnitRolesInput,
    NameValueDto,
    OrganizationUnitServiceProxy,
    RolesToOrganizationUnitInput
} from '@shared/service-proxies/service-proxies';
import * as _ from 'lodash';
import {map, finalize} from 'rxjs/operators';
// import {MatDialogRef, MAT_DIALOG_DATA} from '@angular/material/dialog';
import {AppComponentBase} from '@shared/common/app-component-base';
import {MAT_DIALOG_DATA, MatDialogRef} from '@angular/material/dialog';

@Component({
    selector: 'addRoleModal',
    templateUrl: './add-role-modal.component.html'
})
export class AddRoleModalComponent extends AppComponentBase implements OnInit {
    filterText = '';
    tenantId?: number;
    saving = false;
    selectedRoles: number[] = [];

    constructor(
        injector: Injector,
         public dialogRef: MatDialogRef<AddRoleModalComponent>,
         @Inject(MAT_DIALOG_DATA) public data: any,
        private _organizationUnitService: OrganizationUnitServiceProxy
    ) {
        super(injector);
    }


    refreshTable(): void {
        this.getRecords(this.gridHelper.state);
    }


    shown(): void {
        this.data.isShown = true;
        this.getRecordsIfNeeds(null);
    }

    getRecordsIfNeeds(event: any): void {
        if (!this.data.isShown) {
            return;
        }

        this.getRecords(event);
    }

    getRecords(event?: any): void {
        this.gridHelper.state = event;
        if (this.gridHelper.shouldResetPaging(event)) {
            this.gridHelper.state = this.gridHelper.defaultState;
        }

        this.gridHelper.showLoadingIndicator();

        const input = new FindOrganizationUnitRolesInput();
        input.organizationUnitId = this.data.organizationUnitId;
        input.filter = this.filterText;
        input.skipCount = this.gridHelper.state.skip;
        input.maxResultCount = this.gridHelper.state.take;

        this._organizationUnitService
            .findRoles(input)
            .pipe(
                map(result => ({data: result.items as NameValueDto[], total: result.totalCount})),
                finalize(() => this.gridHelper.hideLoadingIndicator())
            )
            .subscribe(result => {
                this.gridHelper.gridData = result;
                this.gridHelper.hideLoadingIndicator();
            });
    }

    selectBy(args): void {

    }

    addRolesToOrganizationUnit(): void {
        const input = new RolesToOrganizationUnitInput();
        input.organizationUnitId = this.data.organizationUnitId;
        input.roleIds = _.map(this.selectedRoles, selectedRole => Number(selectedRole));
        this.saving = true;
        this._organizationUnitService
            .addRolesToOrganizationUnit(input)
            .subscribe(() => {
                this.notify.success(this.l('SuccessfullyAdded'));
                this.saving = false;
                this.dialogRef.close({
                    roleIds: input.roleIds,
                    ouId: input.organizationUnitId
                });
                this.selectedRoles = [];
            });
    }

    ngOnInit(): void {
        this.getRecords();
    }
}
