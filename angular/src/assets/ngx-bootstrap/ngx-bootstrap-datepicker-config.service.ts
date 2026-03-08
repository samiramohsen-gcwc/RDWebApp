import {BsDatepickerConfig, BsDaterangepickerConfig, BsLocaleService} from 'ngx-bootstrap/datepicker';
import {NgxBootstrapLocaleMappingService} from 'assets/ngx-bootstrap/ngx-bootstrap-locale-mapping.service';
import {defineLocale} from 'ngx-bootstrap/chronos';

export class NgxBootstrapDatePickerConfigService {

    static getDaterangepickerConfig(): BsDaterangepickerConfig {
        return Object.assign(new BsDaterangepickerConfig(), {
            containerClass: 'theme-blue'
        });
    }

    static getDatepickerConfig(): BsDatepickerConfig {
        return Object.assign(new BsDatepickerConfig(), {
            containerClass: 'theme-blue'
        });
    }

    static getDatepickerLocale(): BsLocaleService {
        const localeService = new BsLocaleService();
        localeService.use(app.localization.currentLanguage.name);
        return localeService;
    }

    static registerNgxBootstrapDatePickerLocales(): Promise<boolean> {
        if (app.localization.currentLanguage.name === 'en') {
            return Promise.resolve(true);
        }

        const supportedLocale = new NgxBootstrapLocaleMappingService().map(app.localization.currentLanguage.name).toLowerCase();
        const moduleLocaleName = new NgxBootstrapLocaleMappingService().getModuleName(app.localization.currentLanguage.name);

        return new Promise<boolean>((resolve, reject) => {
            import(`ngx-bootstrap/chronos/esm2015/i18n/${supportedLocale}.js`)
                .then(module => {
                    defineLocale(app.localization.currentLanguage.name.toLowerCase(), module[`${moduleLocaleName}Locale`]);
                    resolve(true);
                }, reject);
        });
    }
}
