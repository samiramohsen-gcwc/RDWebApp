import {Component, OnInit, Input, Injector} from '@angular/core';
import {NgForm} from '@angular/forms';
import {AppComponentBase} from '@shared/common/app-component-base';

@Component({
    selector: 'document-actions',
    template: `
        <a (click)="back()" class="btn btn-sm btn-light-warning me-1">
            <i [class]="backArrowClass"></i> {{l("Back")}}
        </a>
        <div class="btn-group mr-2 ml-2" *ngIf="navigation">
            <a [class]="navClasses.btnClass"><i [class]="navClasses.first"></i></a>
            <a [class]="navClasses.btnClass"><i [class]="navClasses.previous"></i></a>
            <a [class]="navClasses.btnClass"><i [class]="navClasses.next"></i></a>
            <a [class]="navClasses.btnClass"><i [class]="navClasses.last"></i></a>
        </div>
        <a *ngIf="allowNew" class="btn btn-icon btn-sm btn-light-primary"><i class="fas fa-file"></i></a>
        <a *ngIf="printable" class="btn btn-icon btn-sm btn-light-primary"><i class="fas fa-print"></i></a>
        <button *ngIf="form && isSavingEnabled" class="btn btn-sm btn-light-success me-1" type="submit"
                [buttonBusy]="saving" [busyText]=" l('SavingWithThreeDot')"
                (submit)="form.ngSubmit.emit()" (click)="save()">
            <i class="fas fa-save"></i> {{l("Save")}}
        </button>
    `
})
export class DocumentActionsComponent extends AppComponentBase implements OnInit {

    @Input() backRouterLink: string | any = undefined;
    @Input() form: NgForm = undefined;
    @Input() saving: Boolean = undefined;
    @Input() navigation?: Boolean = false;
    @Input() printable?: Boolean = false;
    @Input() allowNew?: Boolean = false;
    @Input() isSavingEnabled: Boolean = false;

    constructor(injector: Injector) {
        super(injector);
    }

    ngOnInit(): void {
    }

    back(): void {
        window.history.back();
    }

    save(): void {
        if (this.form.valid) {
            this.form.ngSubmit.emit();
        } else {
            Object.keys(this.form.controls).forEach(field => {
                const control = this.form.controls[field];
                control.markAsTouched({onlySelf: true});
            });
        }
    }

    get backArrowClass(): string {
        if (document.dir === 'rtl') {
            return 'fas fa-arrow-right';
        }
        return 'fas fa-arrow-left';
    }

    get navClasses(): any {
        if (document.dir === 'rtl') {
            return {
                btnClass: 'btn btn-icon btn-sm btn-light-info',
                first: 'fas fa-forward',
                previous: 'fas fa-step-forward',
                last: 'fas fa-backward',
                next: 'fas fa-step-backward'
            };
        }
        return {
            btnClass: 'btn btn-icon btn-sm btn-light-info',
            first: 'fas fa-backward',
            previous: 'fas fa-step-backward',
            last: 'fas fa-forward',
            next: 'fas fa-step-forward'
        };
    }
}
