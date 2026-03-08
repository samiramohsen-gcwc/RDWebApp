import {Component, Injector, ViewChild, ViewEncapsulation, AfterViewInit, OnInit} from '@angular/core';
import {AuditLogDetailModalComponent} from '@app/admin/audit-logs/audit-log-detail-modal.component';
import {EntityChangeDetailModalComponent} from '@app/shared/common/entityHistory/entity-change-detail-modal.component';
import {appModuleAnimation} from '@shared/animations/routerTransition';
import {AppComponentBase} from '@shared/common/app-component-base';
import {
    AuditLogListDto,
    AuditLogServiceProxy,
    EntityChangeListDto,
    NameValueDto
} from '@shared/service-proxies/service-proxies';
import {FileDownloadService} from '@shared/utils/file-download.service';
import {GridHelper} from '@shared/helpers/GridHelper';
import {finalize, map} from 'rxjs/operators';
import {GridDataResult} from '@node_modules/@progress/kendo-angular-grid';
import * as moment from '@node_modules/moment';

@Component({
    templateUrl: './audit-logs.component.html',
    styleUrls: ['./audit-logs.component.less'],
    encapsulation: ViewEncapsulation.None,
    animations: [appModuleAnimation()]
})
export class AuditLogsComponent extends AppComponentBase implements OnInit {

    @ViewChild('auditLogDetailModal', {static: true}) auditLogDetailModal: AuditLogDetailModalComponent;
    @ViewChild('entityChangeDetailModal', {static: true}) entityChangeDetailModal: EntityChangeDetailModalComponent;

    //Filters
    public dateRange: Date[] = [
        moment(moment.now()).startOf('day').toDate(),
        moment(moment.now()).endOf('day').toDate()
    ];

    public usernameAuditLog: string;
    public usernameEntityChange: string;
    public serviceName: string;
    public methodName: string;
    public browserInfo: string;
    public hasException: boolean = undefined;
    public HasExceptionData = [
        {value: 'false', label: this.l('Success'), icon: 'fas fa-check-circle text-success'},
        {value: 'true', label: this.l('HasError'), icon: 'fas fa-exclamation-triangle text-warning'}];
    public minExecutionDuration: number;
    public maxExecutionDuration: number;
    public entityTypeFullName: string;
    public objectTypes: NameValueDto[];

    operationLogsGridHelper = new GridHelper();
    entityChangesGridHelper = new GridHelper();
    advancedFiltersAreShown = false;

    constructor(
        injector: Injector,
        private _auditLogService: AuditLogServiceProxy,
        private _fileDownloadService: FileDownloadService,
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.getAuditLogs();
        this.getEntityChanges();
    }

    showAuditLogDetails(record: AuditLogListDto): void {
        this.auditLogDetailModal.show(record);
    }

    showEntityChangeDetails(record: EntityChangeListDto): void {
        this.entityChangeDetailModal.show(record);
    }

    getAuditLogs(event?: any) {
        this.operationLogsGridHelper.state = event;
        if (this.operationLogsGridHelper.shouldResetPaging(event)) {
            this.operationLogsGridHelper.state = this.operationLogsGridHelper.defaultState;
        }

        this.operationLogsGridHelper.showLoadingIndicator();

        this._auditLogService.getAuditLogs(
            moment(this.dateRange[0]).startOf('day'),
            moment(this.dateRange[1]).endOf('day'),
            this.usernameAuditLog,
            this.serviceName,
            this.methodName,
            this.browserInfo,
            this.hasException,
            this.minExecutionDuration,
            this.maxExecutionDuration,
            this.operationLogsGridHelper.getSorting(this.operationLogsGridHelper.state.sort),
            this.operationLogsGridHelper.state.take,
            this.operationLogsGridHelper.state.skip
        ).pipe(
            map(result => ({data: result.items, total: result.totalCount} as GridDataResult)),
            finalize(() => this.operationLogsGridHelper.hideLoadingIndicator())
        ).subscribe((result) => {
            this.operationLogsGridHelper.gridData = result;
            this.operationLogsGridHelper.hideLoadingIndicator();
        });
    }

    getEntityChanges(event?: any) {
        this._auditLogService.getEntityHistoryObjectTypes()
            .subscribe((result) => {
                this.objectTypes = result;
            });
        this.entityChangesGridHelper.state = event;
        if (this.entityChangesGridHelper.shouldResetPaging(event)) {
            this.entityChangesGridHelper.state = this.entityChangesGridHelper.defaultState;
        }

        this.entityChangesGridHelper.showLoadingIndicator();

        this._auditLogService.getEntityChanges(
            moment(this.dateRange[0]).startOf('day'),
            moment(this.dateRange[1]).endOf('day'),
            this.usernameEntityChange,
            this.entityTypeFullName,
            this.entityChangesGridHelper.getSorting(this.entityChangesGridHelper.state.sort),
            this.entityChangesGridHelper.state.take,
            this.entityChangesGridHelper.state.skip
        ).pipe(
            map(result => ({data: result.items, total: result.totalCount} as GridDataResult)),
            finalize(() => this.entityChangesGridHelper.hideLoadingIndicator())
        ).subscribe((result) => {
            this.entityChangesGridHelper.gridData = result;
            this.entityChangesGridHelper.hideLoadingIndicator();
        });
    }

    truncateStringWithPostfix(text: string, length: number): string {
        return app.utils.truncateStringWithPostfix(text, length);
    }


}
