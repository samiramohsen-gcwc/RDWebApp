import {Component, Injector, Input, ViewChild, ViewEncapsulation} from '@angular/core';
import {PermissionTreeEditModel} from '@app/admin/shared/permission-tree-edit.model';
import {AppComponentBase} from '@shared/common/app-component-base';
import {ArrayToTreeConverterService} from '@shared/utils/array-to-tree-converter.service';
import {TreeDataHelperService} from '@shared/utils/tree-data-helper.service';
import {FlatPermissionDto} from '@shared/service-proxies/service-proxies';
import * as _ from 'lodash';
import {TreeListComponent} from '@node_modules/@progress/kendo-angular-treelist';
import {CompositeFilterDescriptor} from '@node_modules/@progress/kendo-data-query';

@Component({
    selector: 'permission-tree',
    encapsulation: ViewEncapsulation.None,
    templateUrl: './permission-tree.component.html'
})
export class PermissionTreeComponent extends AppComponentBase {
    @Input() singleSelect: boolean;

    @Input()
    set editData(val: PermissionTreeEditModel) {
        this.setTreeData(val.permissions);
        this.setSelectedNodes(val.grantedPermissionNames);
    }

    treeData: any;
    selectedPermissions: any[] = [];
    expandedKeys: string[] = ['Pages'];
    // TODO: Show and hide permissions on filtering

    cache: any = new Map();
    filter: CompositeFilterDescriptor = {
        logic: 'and',
        filters: [{field: 'type', operator: 'eq', value: 'directory'}],
    };
    @ViewChild('treeList', {static: true}) treeList: TreeListComponent;

    constructor(
        private _arrayToTreeConverterService: ArrayToTreeConverterService,
        private _treeDataHelperService: TreeDataHelperService,
        injector: Injector
    ) {
        super(injector);
    }

    setTreeData(permissions: FlatPermissionDto[]) {
        this.treeData = this._arrayToTreeConverterService.createTree(permissions,
            'parentName',
            'name', null,
            'children',
            [{
                target: 'displayName',
                source: 'displayName'
            }, {
                target: 'parentName',
                source: 'parentName'
            }, {
                target: 'name',
                source: 'name'
            }, {
                target: 'expandedIcon',
                value: 'fa-duotone fa-folder-open text-warning'
            }, {
                target: 'collapsedIcon',
                value: 'fa-duotone fa-folder text-warning'
            }, {
                target: 'singleIcon',
                value: 'fa-duotone fa-circle-small text-warning'
            }]);
    }

    setSelectedNodes(grantedPermissionNames: string[]) {
        this.selectedPermissions = [];
        _.forEach(grantedPermissionNames, permission => {
            let item = this._treeDataHelperService.findNode(this.treeData, {data: {name: permission}});
            if (item) {
                this.selectedPermissions.push({itemKey: item.name});
            }
        });
    }

    getGrantedPermissionNames(): string[] {
        if (!this.selectedPermissions || !this.selectedPermissions.length) {
            return [];
        }

        let permissionNames = [];

        for (let i = 0; i < this.selectedPermissions.length; i++) {
            permissionNames.push(this.selectedPermissions[i].itemKey);
        }

        return permissionNames;
    }

    public contains(text: string, term: string): boolean {
        return text.toLowerCase().indexOf(term.toLowerCase()) >= 0;
    }

    isExpanded = (dataItem: any): boolean => {
        return this.expandedKeys.indexOf(dataItem.name) > -1;
    };
    hasChildren = (dataItem: any): boolean => {
        return (dataItem.children as []).length > 0;
    };
}
