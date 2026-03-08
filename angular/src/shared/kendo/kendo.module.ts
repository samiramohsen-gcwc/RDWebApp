import {LOCALE_ID, NgModule} from '@angular/core';
import {load, IntlModule} from '@progress/kendo-angular-intl';
import {RTL, MessageService} from '@progress/kendo-angular-l10n';
import {GridModule} from '@progress/kendo-angular-grid';
import {UploadsModule} from '@progress/kendo-angular-upload';
import {DropDownsModule} from '@progress/kendo-angular-dropdowns';
import {DateInputsModule} from '@progress/kendo-angular-dateinputs';
import {TreeViewModule} from '@progress/kendo-angular-treeview';
import {ContextMenuModule} from '@progress/kendo-angular-menu';
import {TreeListModule} from '@progress/kendo-angular-treelist';
import {ButtonsModule} from '@progress/kendo-angular-buttons';
import {EditorModule} from '@progress/kendo-angular-editor';
import {IconsModule} from '@progress/kendo-angular-icons';
import {LabelModule} from '@progress/kendo-angular-label';
import {CheckBoxModule, InputsModule} from '@progress/kendo-angular-inputs';
import {LayoutModule} from '@progress/kendo-angular-layout';
import {TelerikReportingModule} from '@progress/telerik-angular-report-viewer';

import * as rtlDetect from 'rtl-detect';
import {KendoLocalizationService} from './localization/kedno-localization.service';
import {LocaleMappingService} from '@shared/locale-mapping.service';


export function convertAppLocaleToAngularLocale(locale: string): string {
    return new LocaleMappingService().map('angular', locale);
}

export function getCurrentLanguage(): string {
    return convertAppLocaleToAngularLocale(app.localization.currentLanguage.name);
}

export function isCurrentLanguageRtl(): boolean {
    return rtlDetect.isRtlLang(app.localization.currentLanguage.name);
}

export function initLocalizationService(): MessageService {
    let messageService = new KendoLocalizationService();
    messageService.language = getCurrentLanguage();
    registerLoadCLDRData();
    return messageService;
}

export function registerLoadCLDRData() {
    const culture = getCurrentLanguage();
    import('@cldr-data/supplemental/likelySubtags.json').then((likelySubtags) => load(likelySubtags));
    import('@cldr-data/supplemental/numberingSystems.json').then((numberingSystems) => load(numberingSystems));
    import('@cldr-data/supplemental/calendarPreferenceData.json').then((calendarPreferenceData) => load(calendarPreferenceData));
    import('@cldr-data/supplemental/calendarData.json').then((calendarData) => load(calendarData));
    import('@cldr-data/supplemental/aliases.json').then((aliases) => load(aliases));
    import('@cldr-data/supplemental/dayPeriods.json').then((dayPeriods) => load(dayPeriods));
    import('@cldr-data/supplemental/languageData.json').then((languageData) => load(languageData));
    import('@cldr-data/supplemental/weekData.json').then((weekData) => load(weekData));
    import('@cldr-data/supplemental/timeData.json').then((timeData) => load(timeData));
    import('@cldr-data/supplemental/plurals.json').then((plurals) => load(plurals));

    load(loadLocaleFiles('numbers', culture));
    load(loadLocaleFiles('characters', culture));
    load(loadLocaleFiles('ca-gregorian', culture));
    load(loadLocaleFiles('ca-islamic', culture));
    load(loadLocaleFiles('currencies', culture));
    load(loadLocaleFiles('dateFields', culture));
}

export function loadLocaleFiles(name: string, locale: string) {
    let xmlHttpRequest = new XMLHttpRequest();
    xmlHttpRequest.open('GET', `./assets/cldr-json/main/${locale}/${name}.json`, false);
    xmlHttpRequest.send();
    let response = xmlHttpRequest.responseText;
    return (JSON.parse(response));
}

@NgModule({
    exports: [
        IntlModule,
        GridModule,
        DropDownsModule,
        DateInputsModule,
        CheckBoxModule,
        TreeViewModule,
        ContextMenuModule,
        UploadsModule,
        TreeListModule,
        ButtonsModule,
        EditorModule,
        LabelModule,
        IconsModule,
        InputsModule,
        LayoutModule,
        TelerikReportingModule
    ], providers: [
        {provide: LOCALE_ID, useFactory: getCurrentLanguage},
        {provide: RTL, useFactory: isCurrentLanguageRtl},
        {provide: MessageService, useFactory: initLocalizationService},
    ]
})
export class KendoModule {

}
