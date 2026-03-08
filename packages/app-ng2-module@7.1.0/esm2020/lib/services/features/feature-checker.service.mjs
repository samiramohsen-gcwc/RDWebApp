///<reference path="../../../../../../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
///<reference path="../../../../../../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
export class FeatureCheckerService {
    get(featureName) {
        return app.features.get(featureName);
    }
    getValue(featureName) {
        return app.features.getValue(featureName);
    }
    isEnabled(featureName) {
        return app.features.isEnabled(featureName);
    }
}
FeatureCheckerService.ɵfac = i0.ɵɵngDeclareFactory({ minVersion: "12.0.0", version: "13.1.2", ngImport: i0, type: FeatureCheckerService, deps: [], target: i0.ɵɵFactoryTarget.Injectable });
FeatureCheckerService.ɵprov = i0.ɵɵngDeclareInjectable({ minVersion: "12.0.0", version: "13.1.2", ngImport: i0, type: FeatureCheckerService, providedIn: 'root' });
i0.ɵɵngDeclareClassMetadata({ minVersion: "12.0.0", version: "13.1.2", ngImport: i0, type: FeatureCheckerService, decorators: [{
            type: Injectable,
            args: [{
                    providedIn: 'root'
                }]
        }] });
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZmVhdHVyZS1jaGVja2VyLnNlcnZpY2UuanMiLCJzb3VyY2VSb290IjoiIiwic291cmNlcyI6WyIuLi8uLi8uLi8uLi8uLi8uLi9wcm9qZWN0cy9hcHAtbmcyLW1vZHVsZS9zcmMvbGliL3NlcnZpY2VzL2ZlYXR1cmVzL2ZlYXR1cmUtY2hlY2tlci5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLHNHQUFzRztBQUF0RyxzR0FBc0c7QUFFdEcsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7QUFLM0MsTUFBTSxPQUFPLHFCQUFxQjtJQUU5QixHQUFHLENBQUMsV0FBbUI7UUFDbkIsT0FBTyxHQUFHLENBQUMsUUFBUSxDQUFDLEdBQUcsQ0FBQyxXQUFXLENBQUMsQ0FBQztJQUN6QyxDQUFDO0lBRUQsUUFBUSxDQUFDLFdBQW1CO1FBQ3hCLE9BQU8sR0FBRyxDQUFDLFFBQVEsQ0FBQyxRQUFRLENBQUMsV0FBVyxDQUFDLENBQUM7SUFDOUMsQ0FBQztJQUVELFNBQVMsQ0FBQyxXQUFtQjtRQUN6QixPQUFPLEdBQUcsQ0FBQyxRQUFRLENBQUMsU0FBUyxDQUFDLFdBQVcsQ0FBQyxDQUFDO0lBQy9DLENBQUM7O2tIQVpRLHFCQUFxQjtzSEFBckIscUJBQXFCLGNBRmxCLE1BQU07MkZBRVQscUJBQXFCO2tCQUhqQyxVQUFVO21CQUFDO29CQUNSLFVBQVUsRUFBRSxNQUFNO2lCQUNyQiIsInNvdXJjZXNDb250ZW50IjpbIi8vLzxyZWZlcmVuY2UgcGF0aD1cIi4uLy4uLy4uLy4uLy4uLy4uL25vZGVfbW9kdWxlcy9hcHAtd2ViLXJlc291cmNlcy9BcHAvRnJhbWV3b3JrL3NjcmlwdHMvYXBwLmQudHNcIi8+XG5cbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcblxuQEluamVjdGFibGUoe1xuICAgIHByb3ZpZGVkSW46ICdyb290J1xufSlcbmV4cG9ydCBjbGFzcyBGZWF0dXJlQ2hlY2tlclNlcnZpY2Uge1xuXG4gICAgZ2V0KGZlYXR1cmVOYW1lOiBzdHJpbmcpOiBhcHAuZmVhdHVyZXMuSUZlYXR1cmUge1xuICAgICAgICByZXR1cm4gYXBwLmZlYXR1cmVzLmdldChmZWF0dXJlTmFtZSk7XG4gICAgfVxuXG4gICAgZ2V0VmFsdWUoZmVhdHVyZU5hbWU6IHN0cmluZyk6IHN0cmluZyB7XG4gICAgICAgIHJldHVybiBhcHAuZmVhdHVyZXMuZ2V0VmFsdWUoZmVhdHVyZU5hbWUpO1xuICAgIH1cblxuICAgIGlzRW5hYmxlZChmZWF0dXJlTmFtZTogc3RyaW5nKTogYm9vbGVhbiB7XG4gICAgICAgIHJldHVybiBhcHAuZmVhdHVyZXMuaXNFbmFibGVkKGZlYXR1cmVOYW1lKTtcbiAgICB9XG5cbn0iXX0=