///<reference path="../../../../../../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
///<reference path="../../../../../../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
export class TokenService {
    getToken() {
        return app.auth.getToken();
    }
    getTokenCookieName() {
        return app.auth.tokenCookieName;
    }
    clearToken() {
        app.auth.clearToken();
    }
    setToken(authToken, expireDate) {
        app.auth.setToken(authToken, expireDate);
    }
    //refresh token
    getRefreshToken() {
        return app.auth.getRefreshToken();
    }
    getRefreshTokenCookieName() {
        return app.auth.refreshTokenCookieName;
    }
    clearRefreshToken() {
        app.auth.clearRefreshToken();
    }
    setRefreshToken(refreshToken, expireDate) {
        app.auth.setRefreshToken(refreshToken, expireDate);
    }
}
TokenService.ɵfac = i0.ɵɵngDeclareFactory({ minVersion: "12.0.0", version: "13.1.2", ngImport: i0, type: TokenService, deps: [], target: i0.ɵɵFactoryTarget.Injectable });
TokenService.ɵprov = i0.ɵɵngDeclareInjectable({ minVersion: "12.0.0", version: "13.1.2", ngImport: i0, type: TokenService, providedIn: 'root' });
i0.ɵɵngDeclareClassMetadata({ minVersion: "12.0.0", version: "13.1.2", ngImport: i0, type: TokenService, decorators: [{
            type: Injectable,
            args: [{
                    providedIn: 'root'
                }]
        }] });
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidG9rZW4uc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiIiLCJzb3VyY2VzIjpbIi4uLy4uLy4uLy4uLy4uLy4uL3Byb2plY3RzL2FwcC1uZzItbW9kdWxlL3NyYy9saWIvc2VydmljZXMvYXV0aC90b2tlbi5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLHNHQUFzRztBQUF0RyxzR0FBc0c7QUFFdEcsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7QUFLM0MsTUFBTSxPQUFPLFlBQVk7SUFFckIsUUFBUTtRQUNKLE9BQU8sR0FBRyxDQUFDLElBQUksQ0FBQyxRQUFRLEVBQUUsQ0FBQztJQUMvQixDQUFDO0lBRUQsa0JBQWtCO1FBQ2QsT0FBTyxHQUFHLENBQUMsSUFBSSxDQUFDLGVBQWUsQ0FBQztJQUNwQyxDQUFDO0lBRUQsVUFBVTtRQUNOLEdBQUcsQ0FBQyxJQUFJLENBQUMsVUFBVSxFQUFFLENBQUM7SUFDMUIsQ0FBQztJQUVELFFBQVEsQ0FBQyxTQUFpQixFQUFFLFVBQWlCO1FBQ3pDLEdBQUcsQ0FBQyxJQUFJLENBQUMsUUFBUSxDQUFDLFNBQVMsRUFBRSxVQUFVLENBQUMsQ0FBQztJQUM3QyxDQUFDO0lBRUQsZUFBZTtJQUNmLGVBQWU7UUFDWCxPQUFPLEdBQUcsQ0FBQyxJQUFJLENBQUMsZUFBZSxFQUFFLENBQUM7SUFDdEMsQ0FBQztJQUVELHlCQUF5QjtRQUNyQixPQUFPLEdBQUcsQ0FBQyxJQUFJLENBQUMsc0JBQXNCLENBQUM7SUFDM0MsQ0FBQztJQUVELGlCQUFpQjtRQUNiLEdBQUcsQ0FBQyxJQUFJLENBQUMsaUJBQWlCLEVBQUUsQ0FBQztJQUNqQyxDQUFDO0lBRUQsZUFBZSxDQUFDLFlBQW9CLEVBQUUsVUFBaUI7UUFDbkQsR0FBRyxDQUFDLElBQUksQ0FBQyxlQUFlLENBQUMsWUFBWSxFQUFFLFVBQVUsQ0FBQyxDQUFDO0lBQ3ZELENBQUM7O3lHQWpDUSxZQUFZOzZHQUFaLFlBQVksY0FGVCxNQUFNOzJGQUVULFlBQVk7a0JBSHhCLFVBQVU7bUJBQUM7b0JBQ1IsVUFBVSxFQUFFLE1BQU07aUJBQ3JCIiwic291cmNlc0NvbnRlbnQiOlsiLy8vPHJlZmVyZW5jZSBwYXRoPVwiLi4vLi4vLi4vLi4vLi4vLi4vbm9kZV9tb2R1bGVzL2FwcC13ZWItcmVzb3VyY2VzL0FwcC9GcmFtZXdvcmsvc2NyaXB0cy9hcHAuZC50c1wiLz5cblxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xuXG5ASW5qZWN0YWJsZSh7XG4gICAgcHJvdmlkZWRJbjogJ3Jvb3QnXG59KVxuZXhwb3J0IGNsYXNzIFRva2VuU2VydmljZSB7XG5cbiAgICBnZXRUb2tlbigpOiBzdHJpbmcge1xuICAgICAgICByZXR1cm4gYXBwLmF1dGguZ2V0VG9rZW4oKTtcbiAgICB9XG5cbiAgICBnZXRUb2tlbkNvb2tpZU5hbWUoKTogc3RyaW5nIHtcbiAgICAgICAgcmV0dXJuIGFwcC5hdXRoLnRva2VuQ29va2llTmFtZTtcbiAgICB9XG5cbiAgICBjbGVhclRva2VuKCk6IHZvaWQge1xuICAgICAgICBhcHAuYXV0aC5jbGVhclRva2VuKCk7XG4gICAgfVxuXG4gICAgc2V0VG9rZW4oYXV0aFRva2VuOiBzdHJpbmcsIGV4cGlyZURhdGU/OiBEYXRlKTogdm9pZCB7XG4gICAgICAgIGFwcC5hdXRoLnNldFRva2VuKGF1dGhUb2tlbiwgZXhwaXJlRGF0ZSk7XG4gICAgfVxuXG4gICAgLy9yZWZyZXNoIHRva2VuXG4gICAgZ2V0UmVmcmVzaFRva2VuKCk6IHN0cmluZyB7XG4gICAgICAgIHJldHVybiBhcHAuYXV0aC5nZXRSZWZyZXNoVG9rZW4oKTtcbiAgICB9XG5cbiAgICBnZXRSZWZyZXNoVG9rZW5Db29raWVOYW1lKCk6IHN0cmluZyB7XG4gICAgICAgIHJldHVybiBhcHAuYXV0aC5yZWZyZXNoVG9rZW5Db29raWVOYW1lO1xuICAgIH1cblxuICAgIGNsZWFyUmVmcmVzaFRva2VuKCk6IHZvaWQge1xuICAgICAgICBhcHAuYXV0aC5jbGVhclJlZnJlc2hUb2tlbigpO1xuICAgIH1cblxuICAgIHNldFJlZnJlc2hUb2tlbihyZWZyZXNoVG9rZW46IHN0cmluZywgZXhwaXJlRGF0ZT86IERhdGUpOiB2b2lkIHtcbiAgICAgICAgYXBwLmF1dGguc2V0UmVmcmVzaFRva2VuKHJlZnJlc2hUb2tlbiwgZXhwaXJlRGF0ZSk7XG4gICAgfVxufSJdfQ==