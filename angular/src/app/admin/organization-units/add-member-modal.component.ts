import {Component, Inject, Injector, OnInit} from '@angular/core';
import {
    FindOrganizationUnitUsersInput,
    NameValueDto,
    OrganizationUnitServiceProxy,
    UsersToOrganizationUnitInput
} from '@shared/service-proxies/service-proxies';
import * as _ from 'lodash';
import {map, finalize} from 'rxjs/operators';
import {MatDialogRef, MAT_DIALOG_DATA} from '@angular/material/dialog';
import {AppComponentBase} from '@shared/common/app-component-base';

@Component({
    selector: 'addMemberModal',
    templateUrl: './add-member-modal.component.html'
})
export class AddMemberModalComponent extends AppComponentBase implements OnInit {

    filterText = '';
    tenantId?: number;
    saving = false;
    selectedMembers: number[] = [];

    constructor(
        injector: Injector,
        public dialogRef: MatDialogRef<AddMemberModalComponent>,
        @Inject(MAT_DIALOG_DATA) public data: any,
        private _organizationUnitService: OrganizationUnitServiceProxy
    ) {
        super(injector);
    }

    refreshTable(): void {
        this.getRecords(this.gridHelper.state);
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

        const input = new FindOrganizationUnitUsersInput();
        input.organizationUnitId = this.data.organizationUnitId;
        input.filter = this.filterText;
        input.skipCount = this.gridHelper.state.skip;
        input.maxResultCount = this.gridHelper.state.take;

        this._organizationUnitService
            .findUsers(input)
            .pipe(
                map(result => ({data: result.items as NameValueDto[], total: result.totalCount})),
                finalize(() => this.gridHelper.hideLoadingIndicator())
            )
            .subscribe(result => {
                this.gridHelper.gridData = result;
                this.gridHelper.hideLoadingIndicator();
            });
    }

    addUsersToOrganizationUnit(): void {
        const input = new UsersToOrganizationUnitInput();
        input.organizationUnitId = this.data.organizationUnitId;
        input.userIds = _.map(this.selectedMembers, selectedMember => Number(selectedMember));
        this.saving = true;
        this._organizationUnitService
            .addUsersToOrganizationUnit(input)
            .subscribe(() => {
                this.notify.success(this.l('SuccessfullyAdded'));
                this.saving = false;
                this.dialogRef.close({
                    userIds: input.userIds,
                    ouId: input.organizationUnitId
                });
                this.selectedMembers = [];
            });
    }

    ngOnInit(): void {
        this.getRecords();
    }
}
