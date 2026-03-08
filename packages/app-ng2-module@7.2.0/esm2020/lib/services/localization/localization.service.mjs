///<reference path="../../../../../../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
///<reference path="../../../../../../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
export class LocalizationService {
    get languages() {
        return app.localization.languages;
    }
    get currentLanguage() {
        return app.localization.currentLanguage;
    }
    localize(key, sourceName) {
        return app.localization.localize(key, sourceName);
    }
    getSource(sourceName) {
        return app.localization.getSource(sourceName);
    }
}
LocalizationService.ɵfac = i0.ɵɵngDeclareFactory({ minVersion: "12.0.0", version: "14.1.3", ngImport: i0, type: LocalizationService, deps: [], target: i0.ɵɵFactoryTarget.Injectable });
LocalizationService.ɵprov = i0.ɵɵngDeclareInjectable({ minVersion: "12.0.0", version: "14.1.3", ngImport: i0, type: LocalizationService, providedIn: 'root' });
i0.ɵɵngDeclareClassMetadata({ minVersion: "12.0.0", version: "14.1.3", ngImport: i0, type: LocalizationService, decorators: [{
            type: Injectable,
            args: [{
                    providedIn: 'root'
                }]
        }] });
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibG9jYWxpemF0aW9uLnNlcnZpY2UuanMiLCJzb3VyY2VSb290IjoiIiwic291cmNlcyI6WyIuLi8uLi8uLi8uLi8uLi8uLi9wcm9qZWN0cy9hcHAtbmcyLW1vZHVsZS9zcmMvbGliL3NlcnZpY2VzL2xvY2FsaXphdGlvbi9sb2NhbGl6YXRpb24uc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxzR0FBc0c7QUFBdEcsc0dBQXNHO0FBRXRHLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7O0FBSzNDLE1BQU0sT0FBTyxtQkFBbUI7SUFFNUIsSUFBSSxTQUFTO1FBQ1QsT0FBTyxHQUFHLENBQUMsWUFBWSxDQUFDLFNBQVMsQ0FBQztJQUN0QyxDQUFDO0lBRUQsSUFBSSxlQUFlO1FBQ2YsT0FBTyxHQUFHLENBQUMsWUFBWSxDQUFDLGVBQWUsQ0FBQztJQUM1QyxDQUFDO0lBRUQsUUFBUSxDQUFDLEdBQVcsRUFBRSxVQUFrQjtRQUNwQyxPQUFPLEdBQUcsQ0FBQyxZQUFZLENBQUMsUUFBUSxDQUFDLEdBQUcsRUFBRSxVQUFVLENBQUMsQ0FBQztJQUN0RCxDQUFDO0lBRUQsU0FBUyxDQUFDLFVBQWtCO1FBQ3hCLE9BQU8sR0FBRyxDQUFDLFlBQVksQ0FBQyxTQUFTLENBQUMsVUFBVSxDQUFDLENBQUM7SUFDbEQsQ0FBQzs7Z0hBaEJRLG1CQUFtQjtvSEFBbkIsbUJBQW1CLGNBRmhCLE1BQU07MkZBRVQsbUJBQW1CO2tCQUgvQixVQUFVO21CQUFDO29CQUNSLFVBQVUsRUFBRSxNQUFNO2lCQUNyQiIsInNvdXJjZXNDb250ZW50IjpbIi8vLzxyZWZlcmVuY2UgcGF0aD1cIi4uLy4uLy4uLy4uLy4uLy4uL25vZGVfbW9kdWxlcy9hcHAtd2ViLXJlc291cmNlcy9BcHAvRnJhbWV3b3JrL3NjcmlwdHMvYXBwLmQudHNcIi8+XG5cbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcblxuQEluamVjdGFibGUoe1xuICAgIHByb3ZpZGVkSW46ICdyb290J1xufSlcbmV4cG9ydCBjbGFzcyBMb2NhbGl6YXRpb25TZXJ2aWNlIHtcblxuICAgIGdldCBsYW5ndWFnZXMoKTogYXBwLmxvY2FsaXphdGlvbi5JTGFuZ3VhZ2VJbmZvW10ge1xuICAgICAgICByZXR1cm4gYXBwLmxvY2FsaXphdGlvbi5sYW5ndWFnZXM7XG4gICAgfVxuXG4gICAgZ2V0IGN1cnJlbnRMYW5ndWFnZSgpOiBhcHAubG9jYWxpemF0aW9uLklMYW5ndWFnZUluZm8ge1xuICAgICAgICByZXR1cm4gYXBwLmxvY2FsaXphdGlvbi5jdXJyZW50TGFuZ3VhZ2U7XG4gICAgfVxuXG4gICAgbG9jYWxpemUoa2V5OiBzdHJpbmcsIHNvdXJjZU5hbWU6IHN0cmluZyk6IHN0cmluZyB7XG4gICAgICAgIHJldHVybiBhcHAubG9jYWxpemF0aW9uLmxvY2FsaXplKGtleSwgc291cmNlTmFtZSk7XG4gICAgfVxuICAgIFxuICAgIGdldFNvdXJjZShzb3VyY2VOYW1lOiBzdHJpbmcpOiAoLi4ua2V5OiBzdHJpbmdbXSkgPT4gc3RyaW5nIHtcbiAgICAgICAgcmV0dXJuIGFwcC5sb2NhbGl6YXRpb24uZ2V0U291cmNlKHNvdXJjZU5hbWUpO1xuICAgIH1cblxufSJdfQ==