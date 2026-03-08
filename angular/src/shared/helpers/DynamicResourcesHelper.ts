import {AppConsts} from '@shared/AppConsts';
import * as rtlDetect from 'rtl-detect';
import {StyleLoaderService} from '@shared/utils/style-loader.service';

export class DynamicResourcesHelper {

    static loadResources(callback: () => void): void {
        Promise.all([DynamicResourcesHelper.loadStyles()])
            .then(() => {
                callback();
            });
    }

    static loadStyles(): Promise<any> {
        const currentTheme = app.setting.get('App.UiTheme');
        const isRtl = rtlDetect.isRtlLang(app.localization.currentLanguage.name);

        if (isRtl) {
            document.documentElement.setAttribute('dir', 'rtl');
        }

        const cssPostfix = isRtl ? '-rtl' : '';
        const darkPrefix = currentTheme === 'dark' ? '.dark' : '';

        const styleLoaderService = new StyleLoaderService();

        const styleLightUrls = [
            AppConsts.appBaseUrl + '/assets/metronic/css/style.bundle' + cssPostfix.replace('-', '.') + '.css',
            AppConsts.appBaseUrl + '/assets/metronic/plugins/global/plugins.bundle' + cssPostfix.replace('-', '.') + '.css',
            AppConsts.appBaseUrl + '/assets/kendo/light/default.light.css',
        ];
        const styleDarkUrls = [
            AppConsts.appBaseUrl + '/assets/metronic/css/style.dark.bundle' + cssPostfix.replace('-', '.') + '.css',
            AppConsts.appBaseUrl + '/assets/metronic/plugins/global/plugins.dark.bundle' + cssPostfix.replace('-', '.') + '.css',
            AppConsts.appBaseUrl + '/assets/kendo/dark/default.dark.css'
        ];
        if (currentTheme === 'light') {
            styleLoaderService.loadArray(styleLightUrls);
        } else {
            styleLoaderService.loadArray(styleDarkUrls);
            window.document.body.classList.add('dark-theme');
        }

        if (isRtl) {
            styleLoaderService.load(
                // AppConsts.appBaseUrl + '/assets/common/styles/app-zero-template-rtl.min.css'
            );
        }

        return Promise.resolve(true);
    }
}
