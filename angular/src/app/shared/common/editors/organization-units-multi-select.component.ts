import { Component, forwardRef, Injector, OnInit, Output, EventEmitter, Input, OnChanges, SimpleChanges } from '@angular/core';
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
  selector: 'organization-units-multi-select',
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => OrganizationUnitsMultiSelectComponent),
    multi: true
  }],
  template:
    `
        <kendo-multiselecttree
                [clearButton]="false"
                [disabled]="isDisabled"
                [placeholder]="l('SelectWithThreeDot')"
                [kendoMultiSelectTreeFlatBinding]="dataSource"
                [valueField]="'id'"
                [textField]="'displayName'"
                [parentIdField]="'parentId'"
                [dataItems]="dataItems"
                [valuePrimitive]="true"
                [(ngModel)]="selectValue"
                (valueChange)="writeValue($event)">
        </kendo-multiselecttree>`,
})
export class OrganizationUnitsMultiSelectComponent extends AppComponentBase implements OnInit, ControlValueAccessor{
  dataSource: any[] = [];
  dataItems: any[] = [{id: undefined, displayName: 'loading'}];
  private _selectValue: number[];
  private _onTouchedCallback: () => {};
  private _onChangeCallback: (_: any) => {};
  @Input() isDisabled = false;
  hasValue: boolean;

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
    }, 1000);
  }

  getOrgnizationUnits() {

    this._commonLookupService.getOrganizationUnitsForCombobox()
      .pipe(finalize(() => {
        this.dataItems = [];
        if (this.selectValue) {
          this.dataItems = this.dataSource.filter(item => this.selectValue.includes(item.id));
        }
      }))
      .subscribe(result => {
        this.dataSource = result.items;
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

    this._selectValue = value;
    if(value){
      this.getOrgnizationUnits();
    }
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
