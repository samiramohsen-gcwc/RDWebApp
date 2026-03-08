/// <reference types="app-web-resources" />
import * as i0 from "@angular/core";
export declare class TokenService {
    getToken(): string;
    getTokenCookieName(): string;
    clearToken(): void;
    setToken(authToken: string, expireDate?: Date): void;
    getRefreshToken(): string;
    getRefreshTokenCookieName(): string;
    clearRefreshToken(): void;
    setRefreshToken(refreshToken: string, expireDate?: Date): void;
    static ɵfac: i0.ɵɵFactoryDeclaration<TokenService, never>;
    static ɵprov: i0.ɵɵInjectableDeclaration<TokenService>;
}
