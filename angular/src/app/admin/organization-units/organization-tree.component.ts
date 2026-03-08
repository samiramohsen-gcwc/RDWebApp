import {MatMenuTrigger} from '@angular/material/menu';
import {OnInit, Component, EventEmitter, Injector, Output, ViewChild} from '@angular/core';
import {AppComponentBase} from '@shared/common/app-component-base';
import {
    // ListResultDtoOfOrganizationUnitDto,
    MoveOrganizationUnitInput,
    OrganizationUnitDto,
    OrganizationUnitServiceProxy, RoleListDto
} from '@shared/service-proxies/service-proxies';
import * as _ from 'lodash';
import {Observable, throwError} from 'rxjs';
import {catchError} from 'rxjs/operators';
import {IBasicOrganizationUnitInfo} from './basic-organization-unit-info';
import {CreateOrEditUnitModalComponent} from './create-or-edit-unit-modal.component';
import {IUserWithOrganizationUnit} from './user-with-organization-unit';
import {IUsersWithOrganizationUnit} from './users-with-organization-unit';
import {IRoleWithOrganizationUnit} from './role-with-organization-unit';
import {IRolesWithOrganizationUnit} from './roles-with-organization-unit';


import {ArrayToTreeConverterService} from '@shared/utils/array-to-tree-converter.service';
import {TreeDataHelperService} from '@shared/utils/tree-data-helper.service';

export interface IOrganizationUnitOnTree extends IBasicOrganizationUnitInfo {
    id: number;
    parent: string | number;
    code: string;
    displayName: string;
    managerId: number;
    memberCount: number;
    roleCount: number;
    text: string;
    state: any;
}

@Component({
    selector: 'organization-tree',
    templateUrl: './organization-tree.component.html'
})
export class OrganizationTreeComponent extends AppComponentBase implements OnInit {

    @Output() ouSelected = new EventEmitter<IBasicOrganizationUnitInfo>();

    @ViewChild('createOrEditOrganizationUnitModal', {static: true}) createOrEditOrganizationUnitModal: CreateOrEditUnitModalComponent;
    // @ViewChild('entityTypeHistoryModal', {static: true}) entityTypeHistoryModal: EntityTypeHistoryModalComponent;

    treeData: any;
    selectedOu: any[] = [];
    canManageOrganizationUnits = false;

    @ViewChild(MatMenuTrigger) contextMenu: MatMenuTrigger;
    contextMenuPosition = {x: '0px', y: '0px'};

    _entityTypeFullName = 'App.Organizations.OrganizationUnit';

    totalUnitCount = 0;

    constructor(
        injector: Injector,
        private _organizationUnitService: OrganizationUnitServiceProxy,
        private _arrayToTreeConverterService: ArrayToTreeConverterService,
        private _treeDataHelperService: TreeDataHelperService
    ) {
        super(injector);
    }

    get isEntityHistoryEnabled(): boolean {
        const customSettings = (app as any).custom;
        return customSettings.EntityHistory &&
            customSettings.EntityHistory.isEnabled &&
            _.filter(customSettings.EntityHistory.enabledEntities, entityType => entityType === this._entityTypeFullName).length === 1;
    }

    ngOnInit(): void {
        this.canManageOrganizationUnits = this.isGranted('Pages.Administration.OrganizationUnits.ManageOrganizationTree');
        this.getTreeDataFromServer();
    }

    public handleCollapse(node) {
        node.dataItem.isExpanded = false;
    }

    public handleExpand(node) {
        node.dataItem.isExpanded = true;
    }

    nodeSelect({index, dataItem}: any) {
        this.ouSelected.emit(<IBasicOrganizationUnitInfo>{
            id: dataItem.data.id,
            displayName: dataItem.data.displayName,
            managerId: dataItem.data.managerId
        });
    }

    isDroppingBetweenTwoNodes(event: any): boolean {
        return event.originalEvent.target.nodeName === 'LI';
    }

    nodeDrop(event) {
        const sourceItem = event.sourceItem.item.dataItem.data;
        const destinationItem = event.destinationItem.item.dataItem.data;
        if (sourceItem.id === destinationItem.id) {
            return;
        }
        if (sourceItem.id === destinationItem.parentId) {
            return;
        }
        this.message.confirm(
            this.l('OrganizationUnitMoveConfirmMessage', sourceItem.displayName, destinationItem.displayName),
            this.l('AreYouSure'),
            isConfirmed => {
                if (isConfirmed) {
                    const input = new MoveOrganizationUnitInput();
                    input.id = sourceItem.id;
                    input.newParentId = destinationItem.id;

                    this._organizationUnitService.moveOrganizationUnit(input)
                        .pipe(catchError(error => {
                            this.revertDragDrop();
                            return throwError(error);
                        }))
                        .subscribe(() => {
                            this.notify.success(this.l('SuccessfullyMoved'));
                            this.reload();
                        });
                } else {
                    this.revertDragDrop();
                }
            }
        );
    }

    revertDragDrop() {
        this.reload();
    }

    reload(): void {
        this.getTreeDataFromServer();
    }

    addUnit(parentId?: number): void {
        this.createOrEditOrganizationUnitModal.show({
            parentId: parentId
        });
    }

    unitCreated(ou: OrganizationUnitDto): void {
        if (ou.parentId) {
            const unit = this._treeDataHelperService.findNode(this.treeData, {data: {id: ou.parentId}});
            if (!unit) {
                return;
            }
            unit.children.push({data: ou, children: []});
        } else {
            this.treeData.push({data: ou, children: []});
        }

        this.totalUnitCount += 1;
    }

    deleteUnit(item: OrganizationUnitDto) {
        this.message.confirm(
            this.l('OrganizationUnitDeleteWarningMessage', item.displayName),
            this.l('AreYouSure'),
            isConfirmed => {
                if (isConfirmed) {
                    this._organizationUnitService.deleteOrganizationUnit(item.id).subscribe(() => {
                        const node = this._treeDataHelperService.findNode(this.treeData, {data: {id: item.id}});
                        if (!node) {
                            return;
                        }
                        if (!node.data.parentId) {
                            _.remove(this.treeData, {data: {id: item.id}});
                        }
                        const parentNode = this._treeDataHelperService.findNode(this.treeData, {data: {id: node.data.parentId}});
                        if (!parentNode) {
                            return;
                        }
                        _.remove(parentNode.children, {data: {id: item.id}});
                        this.notify.success(this.l('SuccessfullyDeleted'));
                        this.selectedOu = [];
                        this.reload();
                        this.ouSelected.emit(null);
                    });
                }
            }
        );
    }

    /*showHistory(ou: OrganizationUnitDto): void {
        this.entityTypeHistoryModal.show({
            entityId: ou.id.toString(),
            entityTypeFullName: this._entityTypeFullName,
            entityTypeDescription: ou.displayName
        });
    }*/

    unitUpdated(ou: OrganizationUnitDto): void {
        const item = this._treeDataHelperService.findNode(this.treeData, {data: {id: ou.id}});
        if (!item) {
            return;
        }

        item.data.displayName = ou.displayName;
        item.label = ou.displayName;
        item.memberCount = ou.memberCount;
        item.roleCount = ou.roleCount;
    }

    membersAdded(data: IUsersWithOrganizationUnit): void {
        this.incrementMemberCount(data.ouId, data.userIds.length);
    }

    memberRemoved(data: IUserWithOrganizationUnit): void {
        this.incrementMemberCount(data.ouId, -1);
    }

    incrementMemberCount(ouId: number, incrementAmount: number): void {
        const item = this._treeDataHelperService.findNode(this.treeData, {data: {id: ouId}});
        item.data.memberCount += incrementAmount;
        item.memberCount = item.data.memberCount;
    }

    rolesAdded(data: IRolesWithOrganizationUnit): void {
        this.incrementRoleCount(data.ouId, data.roleIds.length);
    }

    roleRemoved(data: IRoleWithOrganizationUnit): void {
        this.incrementRoleCount(data.ouId, -1);
    }

    incrementRoleCount(ouId: number, incrementAmount: number): void {
        const item = this._treeDataHelperService.findNode(this.treeData, {data: {id: ouId}});
        item.data.roleCount += incrementAmount;
        item.roleCount = item.data.roleCount;
    }

    onContextMenu(event: MouseEvent, item) {
        event.preventDefault();
        this.selectedOu = [];
        this.selectedOu[0] = item.data;
        this.contextMenuPosition.x = event.clientX + 'px';
        this.contextMenuPosition.y = event.clientY + 'px';
        this.contextMenu.menuData = {'item': item.data};
        this.contextMenu.menu.focusFirstItem('mouse');
        this.contextMenu.openMenu();
    }

    private getTreeDataFromServer(): void {
        const self = this;
        this._organizationUnitService.getOrganizationUnits().subscribe((result: any) => {
            this.totalUnitCount = result.items.length;
            this.treeData = this._arrayToTreeConverterService.createTree(result.items,
                'parentId',
                'id',
                null,
                'children',
                []);
        });
    }
}
