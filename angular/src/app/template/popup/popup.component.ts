import { Component, Injector, OnInit, Output, TemplateRef, ViewChild, EventEmitter, Input, OnChanges, SimpleChanges } from '@angular/core';
import {MatDialog, MatDialogRef} from '@angular/material/dialog';
import { AppComponentBase } from '@shared/common/app-component-base';

@Component({
    selector: 'popup',
    templateUrl: './popup.component.html',
})
export class PopupComponent extends AppComponentBase implements OnInit,OnChanges {
    @ViewChild('popupRef', {static: true}) popupRef: TemplateRef<any>;
    @Output() commentEvent = new EventEmitter<string>();
    @Input() oldComment='';
    comment = '';
    matDialogRef: MatDialogRef<any>;
    @Input() title = '';
    saving = false;

    constructor(injector: Injector,
                private dialog: MatDialog){
        super(injector);
    }
    ngOnChanges(changes: SimpleChanges): void {
        if(this.oldComment!=''||this.oldComment!=undefined){
            this.comment=this.oldComment
        }
    }

    ngOnInit(): void {

    }

    show(): void {
        this.matDialogRef = this.dialog.open(this.popupRef, {
            width: '600px',
        });
    }

    close(): void {
        this.matDialogRef.close();
        if(this.oldComment!=''||this.oldComment!=undefined){
            this.comment=this.oldComment
        }
        else
        {
            this.comment='';
        }
    }

    save(): void {
        if(this.comment){
            this.commentEvent.emit(this.comment);
            this.close();
        }
    }
}
