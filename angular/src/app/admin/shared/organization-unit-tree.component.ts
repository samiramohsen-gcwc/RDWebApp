import { Component, Injector, Input } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { OrganizationUnitDto } from '@shared/service-proxies/service-proxies';
import { ArrayToTreeConverterService } from '@shared/utils/array-to-tree-converter.service';
import { TreeDataHelperService } from '@shared/utils/tree-data-helper.service';
import * as _ from 'lodash';

export interface IOrganizationUnitsTreeComponentData {
    allOrganizationUnits: OrganizationUnitDto[];
    selectedOrganizationUnits: string[];
}

@Component({
    selector: 'organization-unit-tree',
    template:
        `
            <div class="form-group mb-5">
                <input id="OrganizationUnitsTreeFilter" type="text" (input)="filterOrganizationUnits($event)"
                       [(ngModel)]="filter" class="form-control form-control-sm" placeholder='{{"SearchWithThreeDot" | localize}}'>
            </div>

            <kendo-treelist #treeList [kendoTreeListHierarchyBinding]="treeData" idField="id" itemKey="id"
                            childrenField="children" kendoTreeListSelectable
                            kendoTreeListExpandable
                            [selectable]="{ mode: 'row', multiple: true, checkboxOnly: true }" [(expandedKeys)]="expandedKeys"
                            [(selectedItems)]="selectedOus" height="300">
                <kendo-treelist-checkbox-column [width]="40" [checkChildren]="true">
                </kendo-treelist-checkbox-column>
                <kendo-treelist-column [autoSize]="true" field="displayName" title="{{ 'Permissions' | localize }}"
                                       [expandable]="true">
                    <ng-template kendoTreeListCellTemplate let-dataItem let-rowIndex="rowIndex">
                        <i [class]="(hasChildren(dataItem) ? (isExpanded(dataItem) ? dataItem.expandedIcon: dataItem.collapsedIcon): dataItem.singleIcon)"
                           style="margin: 0 5px 0 5px; font-size: initial;"></i>
                        <span [class]="">
                {{dataItem.displayName}}
            </span>
                    </ng-template>
                </kendo-treelist-column>
            </kendo-treelist>
        `
})
export class OrganizationUnitsTreeComponent extends AppComponentBase {

    @Input() cascadeSelectEnabled = true;

    set data(data: IOrganizationUnitsTreeComponentData) {
        this.setTreeData(data.allOrganizationUnits);
        this.setSelectedNodes(data.selectedOrganizationUnits);

        this._allOrganizationUnits = data.allOrganizationUnits;
        this._selectedOrganizationUnits = data.selectedOrganizationUnits;
    }

    treeData: any;
    selectedOus: any[] = [];
    expandedKeys: string[] = [];

    private _allOrganizationUnits: OrganizationUnitDto[];
    private _selectedOrganizationUnits: string[];
    // TODO: Show and hide Ou on filtering
    filter = '';

    constructor(
        private _arrayToTreeConverterService: ArrayToTreeConverterService,
        private _treeDataHelperService: TreeDataHelperService,
        injector: Injector
    ) {
        super(injector);
    }

    setTreeData(organizationUnits: OrganizationUnitDto[]) {
        this.treeData = this._arrayToTreeConverterService.createTree(organizationUnits, 'parentId', 'id', null, 'children',
            [{
                target: 'displayName',
                source: 'displayName'
            }, {
                target: 'parentId',
                source: 'parentId'
            }, {
                target: 'id',
                source: 'id'
            }, {
                target: 'expandedIcon',
                value: 'fas fa-folder-open text-warning'
            }, {
                target: 'collapsedIcon',
                value: 'fas fa-folder text-warning'
            }, {
                target: 'singleIcon',
                value: 'label label-xl label-dot label-warning'
            }]);
    }

    setSelectedNodes(selectedOrganizationUnits: string[]) {
        this.selectedOus = [];
        _.forEach(selectedOrganizationUnits, ou => {
            let item = this._treeDataHelperService.findNode(this.treeData, { data: { code: ou } });
            if (item) {
                this.selectedOus.push({ itemKey: item.id });
            }
        });
    }

    getSelectedOrganizations(): number[] {
        if (!this.selectedOus) {
            return [];
        }

        let organizationIds = [];

        _.forEach(this.selectedOus, ou => {
            organizationIds.push(ou.itemKey);
        });

        return organizationIds;
    }

    filterOrganizationUnit(nodes, filterText): any {
        _.forEach(nodes, node => {
            if (node.data.displayName.toLowerCase().indexOf(filterText.toLowerCase()) >= 0) {
                node.styleClass =
                    this.showParentNodes(node);
            } else {
                node.styleClass = 'hidden-tree-node';
            }

            if (node.children) {
                this.filterOrganizationUnit(node.children, filterText);
            }
        });
    }

    showParentNodes(node): void {
        if (!node.parent) {
            return;
        }

        node.parent.styleClass = '';
        this.showParentNodes(node.parent);
    }

    filterOrganizationUnits(event): void {
        this.filterOrganizationUnit(this.treeData, this.filter);
    }

    isExpanded = (dataItem: any): boolean => {
        return this.expandedKeys.indexOf(dataItem.id) > -1;
    }
    hasChildren = (dataItem: any): boolean => {
        return (dataItem.children as []).length > 0;
    }
}
