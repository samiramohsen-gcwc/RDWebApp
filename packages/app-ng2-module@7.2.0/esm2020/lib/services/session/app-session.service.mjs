///<reference path="../../../../../../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
///<reference path="../../../../../../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
export class AppSessionService {
    get userId() {
        return app.session.userId;
    }
    get tenantId() {
        return app.session.tenantId;
    }
    get impersonatorUserId() {
        return app.session.impersonatorUserId;
    }
    get impersonatorTenantId() {
        return app.session.impersonatorTenantId;
    }
    get multiTenancySide() {
        return app.session.multiTenancySide;
    }
}
AppSessionService.ɵfac = i0.ɵɵngDeclareFactory({ minVersion: "12.0.0", version: "14.1.3", ngImport: i0, type: AppSessionService, deps: [], target: i0.ɵɵFactoryTarget.Injectable });
AppSessionService.ɵprov = i0.ɵɵngDeclareInjectable({ minVersion: "12.0.0", version: "14.1.3", ngImport: i0, type: AppSessionService, providedIn: 'root' });
i0.ɵɵngDeclareClassMetadata({ minVersion: "12.0.0", version: "14.1.3", ngImport: i0, type: AppSessionService, decorators: [{
            type: Injectable,
            args: [{
                    providedIn: 'root'
                }]
        }] });
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYXBwLXNlc3Npb24uc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiIiLCJzb3VyY2VzIjpbIi4uLy4uLy4uLy4uLy4uLy4uL3Byb2plY3RzL2FwcC1uZzItbW9kdWxlL3NyYy9saWIvc2VydmljZXMvc2Vzc2lvbi9hcHAtc2Vzc2lvbi5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLHNHQUFzRztBQUF0RyxzR0FBc0c7QUFFdEcsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7QUFLM0MsTUFBTSxPQUFPLGlCQUFpQjtJQUUxQixJQUFJLE1BQU07UUFDTixPQUFPLEdBQUcsQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDO0lBQzlCLENBQUM7SUFFRCxJQUFJLFFBQVE7UUFDUixPQUFPLEdBQUcsQ0FBQyxPQUFPLENBQUMsUUFBUSxDQUFDO0lBQ2hDLENBQUM7SUFFRCxJQUFJLGtCQUFrQjtRQUNsQixPQUFPLEdBQUcsQ0FBQyxPQUFPLENBQUMsa0JBQWtCLENBQUM7SUFDMUMsQ0FBQztJQUVELElBQUksb0JBQW9CO1FBQ3BCLE9BQU8sR0FBRyxDQUFDLE9BQU8sQ0FBQyxvQkFBb0IsQ0FBQztJQUM1QyxDQUFDO0lBRUQsSUFBSSxnQkFBZ0I7UUFDaEIsT0FBTyxHQUFHLENBQUMsT0FBTyxDQUFDLGdCQUFnQixDQUFDO0lBQ3hDLENBQUM7OzhHQXBCUSxpQkFBaUI7a0hBQWpCLGlCQUFpQixjQUZkLE1BQU07MkZBRVQsaUJBQWlCO2tCQUg3QixVQUFVO21CQUFDO29CQUNSLFVBQVUsRUFBRSxNQUFNO2lCQUNyQiIsInNvdXJjZXNDb250ZW50IjpbIi8vLzxyZWZlcmVuY2UgcGF0aD1cIi4uLy4uLy4uLy4uLy4uLy4uL25vZGVfbW9kdWxlcy9hcHAtd2ViLXJlc291cmNlcy9BcHAvRnJhbWV3b3JrL3NjcmlwdHMvYXBwLmQudHNcIi8+XG5cbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcblxuQEluamVjdGFibGUoe1xuICAgIHByb3ZpZGVkSW46ICdyb290J1xufSlcbmV4cG9ydCBjbGFzcyBBcHBTZXNzaW9uU2VydmljZSB7XG5cbiAgICBnZXQgdXNlcklkKCk6IG51bWJlciB8IHVuZGVmaW5lZCB7XG4gICAgICAgIHJldHVybiBhcHAuc2Vzc2lvbi51c2VySWQ7XG4gICAgfVxuXG4gICAgZ2V0IHRlbmFudElkKCk6IG51bWJlciB8IHVuZGVmaW5lZCB7XG4gICAgICAgIHJldHVybiBhcHAuc2Vzc2lvbi50ZW5hbnRJZDtcbiAgICB9XG5cbiAgICBnZXQgaW1wZXJzb25hdG9yVXNlcklkKCk6IG51bWJlciB8IHVuZGVmaW5lZCB7XG4gICAgICAgIHJldHVybiBhcHAuc2Vzc2lvbi5pbXBlcnNvbmF0b3JVc2VySWQ7XG4gICAgfVxuXG4gICAgZ2V0IGltcGVyc29uYXRvclRlbmFudElkKCk6IG51bWJlciB8IHVuZGVmaW5lZCB7XG4gICAgICAgIHJldHVybiBhcHAuc2Vzc2lvbi5pbXBlcnNvbmF0b3JUZW5hbnRJZDtcbiAgICB9XG5cbiAgICBnZXQgbXVsdGlUZW5hbmN5U2lkZSgpOiBhcHAubXVsdGlUZW5hbmN5LnNpZGVzIHtcbiAgICAgICAgcmV0dXJuIGFwcC5zZXNzaW9uLm11bHRpVGVuYW5jeVNpZGU7XG4gICAgfVxuXG59Il19