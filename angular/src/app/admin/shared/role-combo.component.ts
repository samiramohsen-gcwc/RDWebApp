import { Component, Injector, OnInit, forwardRef } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { GetRolesInput, RoleListDto, RoleServiceProxy } from '@shared/service-proxies/service-proxies';
import { ControlValueAccessor, UntypedFormControl, NG_VALUE_ACCESSOR } from '@angular/forms';

@Component({
    selector: 'role-combo',
    template:
        `
            <kendo-combobox
                #roleCombobox
                style="width: 100%"
                [data]="roles"
                [placeholder]="l('FilterByRole')"
                [textField]="'displayName'"
                [valueField]="'id'"
                [valuePrimitive]="true"
                [formControl]="selectedRole"
                (valueChange)="valueChange($event)">
            </kendo-combobox>`,
    providers: [{
        provide: NG_VALUE_ACCESSOR,
        useExisting: forwardRef(() => RoleComboComponent),
        multi: true
    }]
})
export class RoleComboComponent extends AppComponentBase implements OnInit, ControlValueAccessor {

    roles: RoleListDto[] = [];
    selectedRole = new UntypedFormControl('');

    onTouched: any = () => {
    }

    constructor(
        private _roleService: RoleServiceProxy,
        injector: Injector) {
        super(injector);
    }

    ngOnInit(): void {
        this._roleService.getRoles(new GetRolesInput()).subscribe(result => {
            this.roles = result.items;
        });
    }

    writeValue(obj: any): void {
        if (this.selectedRole) {
            this.selectedRole.setValue(obj);
        }
    }

    registerOnChange(fn: any): void {
        this.selectedRole.valueChanges.subscribe(fn);
    }

    registerOnTouched(fn: any): void {
        this.onTouched = fn;
    }

    setDisabledState?(isDisabled: boolean): void {
        if (isDisabled) {
            this.selectedRole.disable();
        } else {
            this.selectedRole.enable();
        }
    }

    valueChange(value: any): void {
        if (isNaN(value)) {
            this.selectedRole.setValue('');
        }
    }
}
