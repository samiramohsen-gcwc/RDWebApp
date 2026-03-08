import {Component, ElementRef, EventEmitter, Injector, Output, TemplateRef, ViewChild} from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { CreateOrUpdateRoleInput, RoleEditDto, RoleServiceProxy } from '@shared/service-proxies/service-proxies';
import { ModalDirective } from 'ngx-bootstrap/modal';
import { PermissionTreeComponent } from '../shared/permission-tree.component';
import { finalize } from 'rxjs/operators';
import {MatDialog, MatDialogRef} from '@angular/material/dialog';

@Component({
    selector: 'createOrEditRoleModal',
    templateUrl: './create-or-edit-role-modal.component.html'
})
export class CreateOrEditRoleModalComponent extends AppComponentBase {
    matDialogRef: MatDialogRef<any>;
    @ViewChild('createOrEditModal', {static: true}) dialogRef: TemplateRef<any>;
    @ViewChild('permissionTree') permissionTree: PermissionTreeComponent;

    @Output() modalSave: EventEmitter<any> = new EventEmitter<any>();

    active = false;
    saving = false;

    role: RoleEditDto = new RoleEditDto();
    constructor(
        injector: Injector,
        private _roleService: RoleServiceProxy,
        private dialog: MatDialog,
    ) {
        super(injector);
    }

    show(roleId?: number): void {
        const self = this;
        self.active = true;
        self.matDialogRef = this.dialog.open(this.dialogRef, {
            width: '650px',
            disableClose: true,
        });
        self._roleService.getRoleForEdit(roleId).subscribe(result => {
            self.role = result.role;
            self.permissionTree.editData = result;
        });
        self.matDialogRef.afterOpened().subscribe(() => {
            this.onShown();
        });

    }

    onShown(): void {
        document.getElementById('RoleDisplayName').focus();
    }

    save(): void {
        const self = this;

        const input = new CreateOrUpdateRoleInput();
        input.role = self.role;
        input.grantedPermissionNames = self.permissionTree.getGrantedPermissionNames();

        this.saving = true;
        this._roleService.createOrUpdateRole(input)
            .pipe(finalize(() => this.saving = false))
            .subscribe(() => {
                this.notify.info(this.l('SavedSuccessfully'));
                this.close();
                this.modalSave.emit(null);
            });
    }

    close(): void {
        this.active = false;
        this.matDialogRef.close();
    }
}
