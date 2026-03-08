import { Component, Injector, TemplateRef, ViewChild } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { AuditLogListDto, IAuditLogListDto } from '@shared/service-proxies/service-proxies';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';

@Component({
    selector: 'auditLogDetailModal',
    templateUrl: './audit-log-detail-modal.component.html'
})
export class AuditLogDetailModalComponent extends AppComponentBase {

    @ViewChild('dialogLogDetailRef', { static: true }) dialogRef: TemplateRef<any>;

    active = false;
    auditLog: IAuditLogListDto = new AuditLogListDto();
    matDialogRef: MatDialogRef<any>;

    constructor(
        injector: Injector,
        private dialog: MatDialog
    ) {
        super(injector);
    }

    getExecutionTime(): string {
        let time = '';
        setTimeout(() => {
            time = this.auditLog.executionTime.toNow();
        }, 1000);
        return time;
    }

    getDurationAsMs(): string {
        const self = this;
        return self.l('Xms', self.auditLog.executionDuration);
    }

    getFormattedParameters(): string {
        const self = this;
        try {
            const json = JSON.parse(self.auditLog.parameters);
            return JSON.stringify(json, null, 4);
        } catch (e) {
            return self.auditLog.parameters;
        }
    }

    show(record: AuditLogListDto): void {
        const self = this;
        self.active = true;
        self.auditLog = record;

        self.matDialogRef = this.dialog.open(this.dialogRef, {
            width: '800px',
            disableClose: true
        });
    }

    close(): void {
        this.active = false;
        this.matDialogRef.close();
    }
}
