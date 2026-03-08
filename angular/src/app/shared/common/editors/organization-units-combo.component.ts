import {Component, forwardRef, Injector, OnInit, Output, EventEmitter, Input} from '@angular/core';
import {AppComponentBase} from '@shared/common/app-component-base';
import {CommonLookupServiceProxy} from '@shared/service-proxies/service-proxies';
import {ControlValueAccessor, NG_VALUE_ACCESSOR} from '@angular/forms';
import {TreeDataHelperService} from '@shared/utils/tree-data-helper.service';
import {ArrayToTreeConverterService} from '@shared/utils/array-to-tree-converter.service';
import {finalize} from '@node_modules/rxjs/operators';

class SelectItem {
    parentId?: number;
    displayName?: string;
    id: number;
    styleClass?: string;
    icon?: string;
    title?: string;
    disabled?: boolean;
    children?: SelectItem[];
}

@Component({
    selector: 'organization-units-combo',
    providers: [{
        provide: NG_VALUE_ACCESSOR,
        useExisting: forwardRef(() => OrganizationUnitsComboComponent),
        multi: true
    }],
    template:
        `
            <div class="d-flex flex-row-fluid">
                <kendo-dropdowntree
                        [class]="isRightToLeft ? '!k-rounded-left-0' : '!k-rounded-right-0'"
                        kendoDropDownTreeExpandable
                        [clearButton]="false"
                        [disabled]="isDisabled"
                        [placeholder]="l('SelectWithThreeDot')"
                        [kendoDropDownTreeFlatBinding]="dataSource"
                        [valueField]="'id'"
                        [textField]="'displayName'"
                        [popupSettings]="popupSettings"
                        [parentIdField]="'parentId'"
                        [valuePrimitive]="true"
                        [dataItem]="dataItem"
                        [(ngModel)]="selectValue"
                        (valueChange)="writeValue($event)">
                    <ng-template
                            kendoDropDownTreeNodeTemplate
                            let-dataItem
                            let-index="index">
                        <span style="display: inline-block; white-space: normal; word-wrap: break-word !important;">
                          {{ dataItem.displayName }}
                        </span>
                    </ng-template>
                </kendo-dropdowntree>
                <button type="button" kendoButton (click)="clearSelection()"
                    [disabled]="isDisabled"
                    [class]=" isRightToLeft ? '!k-rounded-right-0' : '!k-rounded-left-0'" aria-label="clear selection">
                    <i class="fa fa-times text-dark"></i>
                </button>
            </div>`,
})
export class OrganizationUnitsComboComponent extends AppComponentBase implements OnInit, ControlValueAccessor {
    dataSource: any[] = [];
    dataItem: any = {};
    private _selectValue: number;
    private _onTouchedCallback: () => {};
    private _onChangeCallback: (_: any) => {};
    isDisabled = false;
    hasValue: boolean;
    @Input() popupSettings: any = {};
    @Output() dataItemChange = new EventEmitter<any>();

    constructor(
        injector: Injector,
        private _commonLookupService: CommonLookupServiceProxy,
        private _treeDataHelperService: TreeDataHelperService,
        private _arrayToTreeConverterService: ArrayToTreeConverterService) {
        super(injector);
    }

    ngOnInit(): void {
        setTimeout(() => {
            this.getOrgnizationUnits();
        }, 50);
    }

    getOrgnizationUnits() {
        this._commonLookupService.getOrganizationUnitsForCombobox()
            .pipe(finalize(() => {
                this.dataItem = this.dataSource.find(item => item.id === this.selectValue);
            }))
            .subscribe(result => {
                if (this.isSystemAdmin) {
                    this.dataSource = result.items;
                } else if (this.getOrgnizationUnitsManagedByUser &&
                    this.getOrgnizationUnitsManagedByUser.length > 0) {
                    const units = this.getOrgnizationUnitsManagedByUser;
                    this.dataSource = result.items.filter(u => units.includes(u.id) || units.includes(u.parentId));
                    for (let unitId of units) {
                        let unit = this.dataSource.find(ou => ou.id === unitId);
                        let unitParent = this.dataSource.find(ou => ou.id === unit.parentId);
                        if (unit && unit.parentId && !unitParent) {
                            unit.parentId = null;
                        }
                    }
                } else {
                    this.dataSource=result.items;
                    // const units = this.getUserOrgnizationUnits;
                    // this.dataSource = result.items.filter(u => units.includes(u.id) || units.includes(u.parentId));
                    // for (let unitId of units) {
                    //     let unit = this.dataSource.find(ou => ou.id === unitId);
                    //     let unitParent = this.dataSource.find(ou => ou.id === unit.parentId);
                    //     if (unit && unit.parentId && !unitParent) {
                    //         unit.parentId = null;
                    //     }
                    // }
                }
                for (let item of this.dataSource) {
                    let parent = result.items.find(u => u.parentId === item.id);
                    if (parent && !this.dataSource.includes(parent)) {
                        this.dataSource.push(parent);
                    }
                }
            });
    }

    convertToSelectItemArray(array: any[]): SelectItem[] {
        return array.map((item, index) => {
            const node: SelectItem = {
                id: item.id,
                displayName: item.displayName,
                children: item.children.length > 0 ? this.convertToSelectItemArray(item.children) : null
            };
            return node;
        });
    }

    clearSelection() {
        this.selectValue = undefined;
    }

    get selectValue(): any {
        return this._selectValue;
    }

    set selectValue(value: any) {
        if (value !== this._selectValue) {
            this._selectValue = value;
            this._onChangeCallback(value);
        }
        this.hasValue = (value != null && value.length > 0);
        this._onTouchedCallback();
    }

    //From ControlValueAccessor interface
    writeValue(value: any) {
        const dataItem = this.dataSource.find(item => item.id === value);
        if (dataItem) {
            this.dataItem = dataItem;
            this.dataItemChange.emit(this.dataItem);
        }
        this._selectValue = value;
    }

    //From ControlValueAccessor interface
    registerOnChange(fn: any) {
        this._onChangeCallback = fn;
    }

    //From ControlValueAccessor interface
    registerOnTouched(fn: any) {
        this._onTouchedCallback = fn;
    }

    //From ControlValueAccessor interface
    setDisabledState(isDisabled: boolean) {
        this.isDisabled = isDisabled;
    }
}
