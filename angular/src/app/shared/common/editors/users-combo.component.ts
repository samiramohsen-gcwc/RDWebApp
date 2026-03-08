import {
  AfterViewChecked,
  ChangeDetectorRef,
  Component, EventEmitter,
  forwardRef,
  Injector,
  Input, OnChanges,
  OnInit, Output, SimpleChanges
} from '@angular/core';
import {AppComponentBase} from '@shared/common/app-component-base';
import {CommonLookupServiceProxy} from '@shared/service-proxies/service-proxies';
import * as _ from 'lodash';
import {ControlValueAccessor, NG_VALUE_ACCESSOR} from '@angular/forms';

export interface SelectItem {
  label?: string;
  value: number;
  styleClass?: string;
  icon?: string;
  title?: string;
  disabled?: boolean;
  organizationUnitId?: number;
  jobTitleId?: number;
}

@Component({
  selector: 'users-combo',
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => UsersComboComponent),
    multi: true
  }],
  template:
    `
        <kendo-combobox
                class="w-100"
                name="UsersCombobox"
                [disabled]="isDisabled"
                [data]="users"
                [textField]="'label'"
                [valueField]="'value'"
                [valuePrimitive]="true"
                [virtual]="{itemHeight: 28, pageSize: 10, skip: 10}"
                (valueChange)="writeValue($event)"
                [(ngModel)]="selectValue">
        </kendo-combobox>`
})
export class UsersComboComponent extends AppComponentBase implements OnInit, ControlValueAccessor, OnChanges, AfterViewChecked {
  users: SelectItem[] = [];

  @Input() organizationUnitId: number = undefined;
  private _selectValue: number;
  private _onTouchedCallback: () => {};
  private _onChangeCallback: (_: any) => {};
  isDisabled: Boolean;
  hasValue: boolean;
  @Output() dataItemChange = new EventEmitter<any>();

  constructor(
    injector: Injector,
    private _commonLookupService: CommonLookupServiceProxy,
    private cdRef: ChangeDetectorRef) {
    super(injector);
  }

  ngOnInit(): void {
    this.getUsers();
  }

  getUsers() {
    this._commonLookupService.getUsersForCombobox(this.organizationUnitId)
      .subscribe(result => {
        const users = _.map(result.items, function (user) {
          return {
            emailAddress: user.emailAddress,
            label: user.displayText,
            value: parseInt(user.value),
            organizationUnitId: user.organizationUnitId
          } as SelectItem;
        });
        this.users = users;
        const orgnizationUnits = this.getUserOrgnizationUnits;
        const orgnizationUnitsManagedByUser = this.getOrgnizationUnitsManagedByUser;

        this.users = users;
        if (this.isSystemAdmin) {
          this.users = users;
        } else if (orgnizationUnitsManagedByUser && orgnizationUnitsManagedByUser.length > 0) {
          this.users = users.filter(u =>
            orgnizationUnitsManagedByUser.includes(u.organizationUnitId) ||
            orgnizationUnits.includes(u.organizationUnitId));
            console.log("this.users",this.users)
        } else {
          this.users = users.filter(u => u.value === app.session.userId);
        }
      });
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
    const dataItem = this.users.find(item => item.value === value);
    if (dataItem) {
      this.dataItemChange.emit(dataItem);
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

  setDisabledState(isDisabled: boolean) {
    this.isDisabled = isDisabled;
  }

  ngAfterViewChecked() {
    this.cdRef.detectChanges();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes.organizationUnitId) {
      this.getUsers();
    }
  }
}
