/// <reference types="app-web-resources" />
import * as i0 from "@angular/core";
export declare class AppSessionService {
    get userId(): number | undefined;
    get tenantId(): number | undefined;
    get impersonatorUserId(): number | undefined;
    get impersonatorTenantId(): number | undefined;
    get multiTenancySide(): app.multiTenancy.sides;
    static ɵfac: i0.ɵɵFactoryDeclaration<AppSessionService, never>;
    static ɵprov: i0.ɵɵInjectableDeclaration<AppSessionService>;
}
