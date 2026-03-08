import {Component, Injector, TemplateRef, ViewChild} from '@angular/core';
import {
    GetNotificationSettingsOutput,
    NotificationServiceProxy,
    NotificationSubscriptionDto,
    NotificationSubscriptionWithDisplayNameDto,
    UpdateNotificationSettingsInput
} from '@shared/service-proxies/service-proxies';
import * as _ from 'lodash';
import {finalize} from 'rxjs/operators';
import {AppComponentBase} from '@shared/common/app-component-base';
import {MatDialog, MatDialogRef} from '@angular/material/dialog';

@Component({
    selector: 'notificationSettingsModal',
    templateUrl: './notification-settings-modal.component.html',
})
export class NotificationSettingsModalComponent extends AppComponentBase {
    matDialogRef: MatDialogRef<any>;
    @ViewChild('modal', {static: true}) dialogRef: TemplateRef<any>;

    saving = false;
    settings: GetNotificationSettingsOutput;
    oldStates: NotificationSubscriptionWithDisplayNameDto[];


    constructor(
        injector: Injector,
        private _notificationService: NotificationServiceProxy,
        private dialog: MatDialog,
    ) {
        super(injector);
    }

    show() {
        this.getSettings(() => {
            this.matDialogRef = this.dialog.open(this.dialogRef, {
                width: '650px',
                disableClose: true,
            });
        });
    }

    save(): void {
        const input = new UpdateNotificationSettingsInput();
        input.receiveNotifications = this.settings.receiveNotifications;
        if (this.settings.receiveNotifications === false) {
            input.notifications = _.map(this.settings.notifications, (n) => {
                let subscription = new NotificationSubscriptionDto();
                subscription.name = n.name;
                subscription.isSubscribed = false;
                return subscription;
            });
        } else {
            input.notifications = _.map(this.settings.notifications, (n) => {
                let subscription = new NotificationSubscriptionDto();
                subscription.name = n.name;
                subscription.isSubscribed = n.isSubscribed;
                return subscription;
            });
        }

        this.saving = true;
        this._notificationService
            .updateNotificationSettings(input)
            .pipe(finalize(() => (this.saving = false)))
            .subscribe(() => {
                this.notify.info(this.l('SavedSuccessfully'));
                this.close();
            });
    }

    close(): void {
        this.matDialogRef.close();
    }

    private getSettings(callback: () => void) {
        this._notificationService
            .getNotificationSettings()
            .subscribe((result: GetNotificationSettingsOutput) => {
                this.settings = result;
                this.oldStates = result.notifications;
                console.log(' this.settings ', this.setting);
                callback();
            });
    }

    changestatues(status) {
        if (status === false) {
            this.settings.notifications.forEach((item) => {
                item.isSubscribed = false;
            });
        }
    }
}
