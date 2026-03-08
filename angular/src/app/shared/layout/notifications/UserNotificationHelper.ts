import {Injectable, Injector} from '@angular/core';
import {AppComponentBase} from '@shared/common/app-component-base';
import {
    EntityDtoOfGuid,
    NotificationServiceProxy,
    SetNotificationAsReadOutput
} from '@shared/service-proxies/service-proxies';
import * as Push from 'push.js'; // if using ES6
import {NotificationSettingsModalComponent} from './notification-settings-modal.component';
import {AppConsts} from '@shared/AppConsts';
import {DateTimeService} from '@app/shared/common/timing/date-time.service';

export interface IFormattedUserNotification {
    userNotificationId: string;
    text: string;
    time: string;
    creationTime: moment.Moment;
    icon: string;
    state: String;
    data: any;
    url: string;
    isUnread: boolean;
    severity: app.notifications.severity;
    iconFontClass: string;
}

@Injectable()
export class UserNotificationHelper extends AppComponentBase {
    settingsModal: NotificationSettingsModalComponent;

    constructor(
        injector: Injector,
        private _notificationService: NotificationServiceProxy,
        private _dateTimeService: DateTimeService
    ) {
        super(injector);
    }

    getUrl(userNotification: app.notifications.IUserNotification): string {
        switch (userNotification.notification.notificationName) {
            case 'App.NewUserRegistered':
                return '/app/admin/users?filterText=' + userNotification.notification.data.properties.emailAddress;
            case 'App.NewTenantRegistered':
                return '/app/admin/tenants?filterText=' + userNotification.notification.data.properties.tenancyName;
            case 'App.GdprDataPrepared':
                return (
                    AppConsts.remoteServiceBaseUrl +
                    '/File/DownloadBinaryFile?id=' +
                    userNotification.notification.data.properties.binaryObjectId +
                    '&contentType=application/zip&fileName=collectedData.zip'
                );
            case 'App.DownloadInvalidImportUsers':
                return (
                    AppConsts.remoteServiceBaseUrl +
                    '/File/DownloadTempFile?fileToken=' +
                    userNotification.notification.data.properties.fileToken +
                    '&fileType=' +
                    userNotification.notification.data.properties.fileType +
                    '&fileName=' +
                    userNotification.notification.data.properties.fileName
                );
            //Add your custom notification names to navigate to a URL when user clicks to a notification.
            //Add your custom notification names to navigate to a URL when user clicks to a notification.
            case 'App.NewCorrespondenceForwarded':
                let correspondenceId = userNotification.notification.data.properties.correspondenceId;
                let correspondenceType=userNotification.notification.data.properties.correspondenceType;
                return AppConsts.appBaseUrl+'/app/correspondences/' +correspondenceType+'/'+ correspondenceId + '/view';
        }

        //No url for this notification
        return '';
    }

    /* PUBLIC functions ******************************************/

    getUiIconBySeverity(severity: app.notifications.severity): string {
        switch (severity) {
            case app.notifications.severity.SUCCESS:
                return 'fa-duotone fa-check-circle';
            case app.notifications.severity.WARN:
                return 'fa-duotone fa-exclamation-triangle';
            case app.notifications.severity.ERROR:
                return 'fa-duotone fa-exclamation-circle';
            case app.notifications.severity.FATAL:
                return 'fa-duotone fa-bomb';
            case app.notifications.severity.INFO:
            default:
                return 'fa-duotone fa-info-circle';
        }
    }

    getIconFontClassBySeverity(severity: app.notifications.severity): string {
        switch (severity) {
            case app.notifications.severity.SUCCESS:
                return ' text-success';
            case app.notifications.severity.WARN:
                return ' text-warning';
            case app.notifications.severity.ERROR:
                return ' text-danger';
            case app.notifications.severity.FATAL:
                return ' text-danger';
            case app.notifications.severity.INFO:
            default:
                return ' text-info';
        }
    }

    format(userNotification: app.notifications.IUserNotification, truncateText?: boolean): IFormattedUserNotification {
        let formatted: IFormattedUserNotification = {
            userNotificationId: userNotification.id,
            text: app.notifications.getFormattedMessageFromUserNotification(userNotification),
            time: this._dateTimeService.fromNow(userNotification.notification.creationTime),
            creationTime: userNotification.notification.creationTime as any,
            icon: this.getUiIconBySeverity(userNotification.notification.severity),
            state: app.notifications.getUserNotificationStateAsString(userNotification.state),
            data: userNotification.notification.data,
            url: this.getUrl(userNotification),
            isUnread: userNotification.state === app.notifications.userNotificationState.UNREAD,
            severity: userNotification.notification.severity,
            iconFontClass: this.getIconFontClassBySeverity(userNotification.notification.severity),
        };

        if (truncateText || truncateText === undefined) {
            formatted.text = app.utils.truncateStringWithPostfix(formatted.text, 100);
        }

        return formatted;
    }

    show(userNotification: app.notifications.IUserNotification): void {
        let url = this.getUrl(userNotification);
        //Application notification
        app.notifications.showUiNotifyForUserNotification(userNotification, {
            didOpen: (toast) => {
                toast.addEventListener('click', () => {
                    //Take action when user clicks to live toastr notification
                    if (url) {
                        location.href = url;
                    }
                });
            },
        });
        if (Push.default.Permission.has()) {
            //Desktop notification
            Push.default.create('Leader Template', {
                body: this.format(userNotification).text,
                icon: app.appPath + 'assets/img/logo.png',
                timeout: 6000,
                onClick: function () {
                    window.focus();
                    this.close();
                },
            });
        }
        if (userNotification.notification.notificationName === 'App.NewRequest.Received') {
            app.event.trigger('app.badges.refresh');
        }
    }

    setAllAsRead(callback?: () => void): void {
        this._notificationService.setAllNotificationsAsRead().subscribe(() => {
            app.event.trigger('app.notifications.refresh');
            if (callback) {
                callback();
            }
        });
    }

    setAsRead(userNotificationId: string, callback?: (userNotificationId: string) => void): void {
        const input = new EntityDtoOfGuid();
        input.id = userNotificationId;
        this._notificationService.setNotificationAsRead(input).subscribe((result: SetNotificationAsReadOutput) => {
            app.event.trigger('app.notifications.read', userNotificationId, result.success);
            if (callback) {
                callback(userNotificationId);
            }
        });
    }

    openSettingsModal(): void {
        this.settingsModal.show();
    }
}
