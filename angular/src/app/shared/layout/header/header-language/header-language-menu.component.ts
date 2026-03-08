import {Component, ChangeDetectionStrategy, OnInit, Injector, Input} from '@angular/core';
import {AppComponentBase} from '@shared/common/app-component-base';
import {
    UserServiceProxy,
    ChangeUserLanguageDto, ProfileServiceProxy
} from '@shared/service-proxies/service-proxies';
import {filter as _filter} from 'lodash-es';

@Component({
    selector: 'header-language-menu',
    templateUrl: './header-language-menu.component.html',
})
export class HeaderLanguageMenuComponent extends AppComponentBase implements OnInit {
    languages: app.localization.ILanguageInfo[];
    currentLanguage: app.localization.ILanguageInfo;
    @Input() customStyle = 'btn btn-icon btn-active-light-primary position-relative w-30px h-30px w-md-40px h-md-40px me-2';

    constructor(injector: Injector,
                private _userService: UserServiceProxy,
                private _profileService: ProfileServiceProxy) {
        super(injector);
    }

    ngOnInit() {
        this.languages = _filter(
            this.localization.languages,
            (l) => !l.isDisabled
        );
        this.currentLanguage = this.localization.currentLanguage;
    }

    changeLanguage(languageName: string): void {
        const input = new ChangeUserLanguageDto();
        input.languageName = languageName;

        this._profileService.changeLanguage(input).subscribe(() => {
            app.utils.setCookieValue(
                'App.Localization.CultureName',
                languageName,
                new Date(new Date().getTime() + 5 * 365 * 86400000), // 5 year
                app.appPath
            );

            window.location.reload();
        });
    }
}
