/// <reference types="app-web-resources" />
import * as i0 from "@angular/core";
export declare class UtilsService {
    getCookieValue(key: string): string;
    setCookieValue(key: string, value: string, expireDate?: Date, path?: string, domain?: string, attributes?: any): void;
    deleteCookie(key: string, path?: string): void;
    static ɵfac: i0.ɵɵFactoryDeclaration<UtilsService, never>;
    static ɵprov: i0.ɵɵInjectableDeclaration<UtilsService>;
}
