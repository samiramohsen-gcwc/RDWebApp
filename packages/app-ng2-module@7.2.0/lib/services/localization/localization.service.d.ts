/// <reference types="app-web-resources" />
import * as i0 from "@angular/core";
export declare class LocalizationService {
    get languages(): app.localization.ILanguageInfo[];
    get currentLanguage(): app.localization.ILanguageInfo;
    localize(key: string, sourceName: string): string;
    getSource(sourceName: string): (...key: string[]) => string;
    static ɵfac: i0.ɵɵFactoryDeclaration<LocalizationService, never>;
    static ɵprov: i0.ɵɵInjectableDeclaration<LocalizationService>;
}
