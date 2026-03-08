import { ChangeDetectorRef, Component, EventEmitter, Injector, OnInit, Output, ViewChild } from '@angular/core';
import { AddRoleModalComponent } from '@app/admin/organization-units/add-role-modal.component';
import { AppComponentBase } from '@shared/common/app-component-base';
import { OrganizationUnitServiceProxy, OrganizationUnitRoleListDto } from '@shared/service-proxies/service-proxies';
import { IBasicOrganizationUnitInfo } from './basic-organization-unit-info';
import { IRoleWithOrganizationUnit } from './role-with-organization-unit';
import { IRolesWithOrganizationUnit } from './roles-with-organization-unit';
import { finalize, map } from 'rxjs/operators';
import { MatDialog } from '@angular/material/dialog';

@Component({
    selector: 'organization-unit-roles',
    templateUrl: './organization-unit-roles.component.html'
})
export class OrganizationUnitRolesComponent extends AppComponentBase implements OnInit {

    @Output() roleRemoved = new EventEmitter<IRoleWithOrganizationUnit>();
    @Output() rolesAdded = new EventEmitter<IRolesWithOrganizationUnit>();


    private _organizationUnit: IBasicOrganizationUnitInfo = null;

    constructor(
        injector: Injector,
        private _changeDetector: ChangeDetectorRef,
        private dialog: MatDialog,
        private _organizationUnitService: OrganizationUnitServiceProxy
    ) {
        super(injector);
    }

    get organizationUnit(): IBasicOrganizationUnitInfo {
        return this._organizationUnit;
    }

    set organizationUnit(ou: IBasicOrganizationUnitInfo) {
        if (!ou) {
            this._organizationUnit = null;
            return;
        }

        if (this._organizationUnit === ou) {
            return;
        }

        this._organizationUnit = ou;
        // this.addRoleModal.organizationUnitId = ou.id;
        if (ou) {
            this.refreshRoles();
        }
    }

    ngOnInit(): void {

    }

    getOrganizationUnitRoles(event?: any) {
        if (!this._organizationUnit) {
            return;
        }
        this.gridHelper.state = event;
        if (this.gridHelper.shouldResetPaging(event)) {
            this.gridHelper.state = this.gridHelper.defaultState;
        }


        this.gridHelper.showLoadingIndicator();
        this._organizationUnitService.getOrganizationUnitRoles(
            this._organizationUnit.id,
            this.gridHelper.getSorting(this.gridHelper.state.sort),
            this.gridHelper.state.take,
            this.gridHelper.state.skip
        ).pipe(
            map(result => ({data: result.items, total: result.totalCount})),
            finalize(() => this.gridHelper.hideLoadingIndicator())
            ).subscribe(result => {
                this.gridHelper.gridData = result;
                this.gridHelper.hideLoadingIndicator();
        });
    }

    reloadPage(): void {
        this.getOrganizationUnitRoles();
    }

    refreshRoles(): void {
        this.reloadPage();
    }

    openAddRoleModal(): void {
        const dialogRef = this.dialog.open(AddRoleModalComponent, {
            width: '650px',
            data: {
                organizationUnitId: this._organizationUnit.id,
                isShown: true,
            }
        });

        dialogRef.afterClosed().subscribe(result => {
            if (result) {
                this.addRoles(result);
            }
        });
    }

    removeRole(role: OrganizationUnitRoleListDto): void {
        this.message.confirm(
            this.l('RemoveRoleFromOuWarningMessage', role.displayName, this.organizationUnit.displayName),
            this.l('AreYouSure'),
            isConfirmed => {
                if (isConfirmed) {
                    this._organizationUnitService
                        .removeRoleFromOrganizationUnit(role.id, this.organizationUnit.id)
                        .subscribe(() => {
                            this.notify.success(this.l('SuccessfullyRemoved'));
                            this.roleRemoved.emit({
                                roleId: role.id,
                                ouId: this.organizationUnit.id
                            });

                            this.refreshRoles();
                        });
                }
            }
        );
    }

    addRoles(data: any): void {
        this.rolesAdded.emit({
            roleIds: data.roleIds,
            ouId: data.ouId
        });

        this.refreshRoles();
    }
}
