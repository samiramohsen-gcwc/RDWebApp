import {Component, Injector, ViewChild, EventEmitter, Output, OnInit, Input, TemplateRef} from '@angular/core';
import {AppComponentBase} from '@shared/common/app-component-base';
import {PermissionTreeComponent} from './permission-tree.component';
import {PermissionServiceProxy, FlatPermissionDto} from '@shared/service-proxies/service-proxies';
import {MatDialog, MatDialogRef} from '@angular/material/dialog';

@Component({
    selector: 'permission-tree-modal',
    templateUrl: './permission-tree-modal.component.html',
})
export class PermissionTreeModalComponent extends AppComponentBase implements OnInit {
    matDialogRef: MatDialogRef<any>;
    @Input() dontAddOpenerButton: boolean;
    @Input() singleSelect: boolean;
    @Input() disableCascade: boolean;
    @Output() onModalclose = new EventEmitter<string[]>();

    @ViewChild('permissionTreeModal', {static: true}) permissionTreeModal: TemplateRef<any>;
    @ViewChild('permissionTree') permissionTree: PermissionTreeComponent;

    selectedPermissions: any[] = [];
    NumberOfFilteredPermission = 0;

    constructor(
        injector: Injector,
        private _permissionService: PermissionServiceProxy,
        private dialog: MatDialog,
    ) {
        super(injector);
    }

    ngOnInit(): void {
    }

    private loadAllPermissionsToFilterTree() {
        let treeModel: FlatPermissionDto[] = [];
        this._permissionService.getAllPermissions().subscribe(result => {
            if (result.items) {
                result.items.forEach(item => {
                    treeModel.push(new FlatPermissionDto({
                        name: item.name,
                        description: item.description,
                        displayName: item.displayName,
                        isGrantedByDefault: item.isGrantedByDefault,
                        parentName: item.parentName
                    }));
                });
            }

            this.permissionTree.editData = {permissions: treeModel, grantedPermissionNames: []};
        });
    }

    openPermissionTreeModal(): void {
        this.matDialogRef = this.dialog.open(this.permissionTreeModal, {
            width: '650px',
            disableClose: true,
        });
        this.loadAllPermissionsToFilterTree();
    }

    closePermissionTreeModal(): void {
        let selections = this.getSelectedPermissions();
        this.NumberOfFilteredPermission = selections.length;

        this.onModalclose.emit(selections);
        this.matDialogRef.close();

        app.notify.success(this.l('XCountPermissionFiltered', this.NumberOfFilteredPermission));
    }

    getSelectedPermissions(): string[] {
        if (!this.permissionTree) {
            return [];
        }

        let permissions = this.permissionTree.getGrantedPermissionNames()
            .filter((test, index, array) =>
                    index === array.findIndex((findTest) =>
                        findTest === test
                    )
            );

        return permissions;
    }
}
