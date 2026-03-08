import {Component, Injector, TemplateRef, ViewChild} from '@angular/core';
import {EntityChangeDetailModalComponent} from './entity-change-detail-modal.component';
import {AppComponentBase} from '@shared/common/app-component-base';
import {AuditLogServiceProxy, EntityChangeListDto} from '@shared/service-proxies/service-proxies';
import {map, finalize} from 'rxjs/operators';
import {MatDialog, MatDialogRef} from '@angular/material/dialog';

export interface IEntityTypeHistoryModalOptions {
    entityTypeFullName: string;
    entityTypeDescription: string;
    entityId: string;
}

@Component({
    selector: 'entityTypeHistoryModal',
    templateUrl: './entity-type-history-modal.component.html'
})
export class EntityTypeHistoryModalComponent extends AppComponentBase {
    matDialogRef: MatDialogRef<any>;
    @ViewChild('entityChangeDetailModal', {static: true}) entityChangeDetailModal: EntityChangeDetailModalComponent;
    @ViewChild('modal', {static: true}) dialogRef: TemplateRef<any>;

    options: IEntityTypeHistoryModalOptions;
    isShown = false;
    isInitialized = false;
    filterText = '';
    tenantId?: number;
    entityHistoryEnabled: false;

    constructor(
        injector: Injector,
        private _auditLogService: AuditLogServiceProxy,
        private dialog: MatDialog,
    ) {
        super(injector);
    }

    show(options: IEntityTypeHistoryModalOptions): void {
        this.options = options;

        this.matDialogRef = this.dialog.open(this.dialogRef, {
            width: '650px',
            disableClose: true,
        });
    }

    refreshTable(): void {
        this.getRecords(this.gridHelper.state);
    }

    close(): void {
        this.matDialogRef.close();
    }

    shown(): void {
        this.isShown = true;
        this.getRecordsIfNeeds(null);
    }

    getRecordsIfNeeds(event?: any): void {
        if (!this.isShown) {
            return;
        }

        this.getRecords(event);
        this.isInitialized = true;
    }

    getRecords(event?: any): void {
        this.gridHelper.showLoadingIndicator();
        this.gridHelper.state = event;
        if (this.gridHelper.shouldResetPaging(event)) {
            this.gridHelper.state = this.gridHelper.defaultState;
        }

        this._auditLogService.getEntityTypeChanges(
            this.options.entityTypeFullName,
            this.options.entityId,
            this.gridHelper.getSorting(this.gridHelper.state.sort),
            this.gridHelper.state.take,
            this.gridHelper.state.skip
        ).pipe(
            map(result => ({data: result.items, total: result.totalCount})),
            finalize(() => this.gridHelper.hideLoadingIndicator())
        ).subscribe(result => {
            this.gridHelper.gridData = result;
            this.gridHelper.hideLoadingIndicator();
        });
    }

    showEntityChangeDetails(record: EntityChangeListDto): void {
        this.entityChangeDetailModal.show(record);
    }
}
