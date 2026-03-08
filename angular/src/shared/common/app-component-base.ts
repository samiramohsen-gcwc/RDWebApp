import {
    PermissionCheckerService,
    FeatureCheckerService,
    LocalizationService,
    MessageService,
    AppMultiTenancyService,
    NotifyService,
    SettingService,
} from 'app-ng2-module';
import {Component, Injector, OnDestroy} from '@angular/core';
import {AppConsts} from '@shared/AppConsts';
import {AppUrlService} from '@shared/common/nav/app-url.service';
import {AppSessionService} from '@shared/common/session/app-session.service';
import {NgxSpinnerService} from 'ngx-spinner';
import {NgxSpinnerTextService} from '@app/shared/ngx-spinner-text.service';
import {GridHelper} from '@shared/helpers/GridHelper';

interface AppEventSubscription {
    eventName: string;
    callback: (...args: any[]) => void;
}

@Component({
    template: '',
})
export abstract class AppComponentBase implements OnDestroy {
    localizationSourceName = AppConsts.localization.defaultLocalizationSourceName;

    localization: LocalizationService;
    permission: PermissionCheckerService;
    feature: FeatureCheckerService;
    notify: NotifyService;
    setting: SettingService;
    message: MessageService;
    multiTenancy: AppMultiTenancyService;
    appSession: AppSessionService;
    appUrlService: AppUrlService;
    spinnerService: NgxSpinnerService;
    private ngxSpinnerTextService: NgxSpinnerTextService;

    eventSubscriptions: AppEventSubscription[] = [];
    gridHelper: GridHelper;

    constructor(injector: Injector) {
        this.localization = injector.get(LocalizationService);
        this.permission = injector.get(PermissionCheckerService);
        this.feature = injector.get(FeatureCheckerService);
        this.notify = injector.get(NotifyService);
        this.setting = injector.get(SettingService);
        this.message = injector.get(MessageService);
        this.multiTenancy = injector.get(AppMultiTenancyService);
        this.appSession = injector.get(AppSessionService);
        this.appUrlService = injector.get(AppUrlService);
        this.spinnerService = injector.get(NgxSpinnerService);
        this.ngxSpinnerTextService = injector.get(NgxSpinnerTextService);
        this.gridHelper = new GridHelper();
    }

    flattenDeep(array) {
        return array.reduce(
            (acc, val) => (Array.isArray(val) ? acc.concat(this.flattenDeep(val)) : acc.concat(val)),
            []
        );
    }

    l(key: string, ...args: any[]): string {
        args.unshift(key);
        args.unshift(this.localizationSourceName);
        return this.ls.apply(this, args);
    }

    ls(sourcename: string, key: string, ...args: any[]): string {
        let localizedText = this.localization.localize(key, sourcename);

        if (!localizedText) {
            localizedText = key;
        }

        if (!args || !args.length) {
            return localizedText;
        }

        args.unshift(localizedText);
        return app.utils.formatString.apply(this, this.flattenDeep(args));
    }

    isGranted(permissionName: string): boolean {
        return this.permission.isGranted(permissionName);
    }

    isGrantedAny(...permissions: string[]): boolean {
        if (!permissions) {
            return false;
        }

        for (const permission of permissions) {
            if (this.isGranted(permission)) {
                return true;
            }
        }

        return false;
    }

    s(key: string): string {
        return app.setting.get(key);
    }

    appRootUrl(): string {
        return this.appUrlService.appRootUrl;
    }

    get currentTheme(): string {
        return this.appSession.theme;
    }

    get containerClass(): string {
        return 'container-fluid';
    }

    get isRightToLeft() {
        return app.localization.currentLanguage.isRightToLeft;
    }
    get getUserOrgnizationUnits(): number[] {
        return app.session['userOrgnizationUnits'] || [];
    }
    get isSystemAdmin(): Boolean {
        return app.session['isSystemAdmin'] || false;
    }
    get getOrgnizationUnitsManagedByUser(): number[] {
        return app.session['orgnizationUnitsManagedByUser'] || [];
    }
    showMainSpinner(text?: string): void {
        this.ngxSpinnerTextService.setText(text);
        this.spinnerService.show();
    }

    hideMainSpinner(text?: string): void {
        this.spinnerService.hide();
    }

    protected subscribeToEvent(eventName: string, callback: (...args: any[]) => void): void {
        app.event.on(eventName, callback);
        this.eventSubscriptions.push({
            eventName,
            callback,
        });
    }

    private unSubscribeAllEvents() {
        this.eventSubscriptions.forEach((s) => app.event.off(s.eventName, s.callback));
        this.eventSubscriptions = [];
    }

    ngOnDestroy(): void {
        this.unSubscribeAllEvents();
    }
}
