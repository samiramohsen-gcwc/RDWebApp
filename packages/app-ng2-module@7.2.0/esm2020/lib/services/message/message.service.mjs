///<reference path="../../../../../../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
///<reference path="../../../../../../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
export class MessageService {
    info(message, title, options) {
        return app.message.info(message, title, options);
    }
    success(message, title, options) {
        return app.message.success(message, title, options);
    }
    warn(message, title, options) {
        return app.message.warn(message, title, options);
    }
    error(message, title, options) {
        return app.message.error(message, title, options);
    }
    confirm(message, title, callback, options) {
        return app.message.confirm(message, title, callback, options);
    }
}
MessageService.ɵfac = i0.ɵɵngDeclareFactory({ minVersion: "12.0.0", version: "14.1.3", ngImport: i0, type: MessageService, deps: [], target: i0.ɵɵFactoryTarget.Injectable });
MessageService.ɵprov = i0.ɵɵngDeclareInjectable({ minVersion: "12.0.0", version: "14.1.3", ngImport: i0, type: MessageService, providedIn: 'root' });
i0.ɵɵngDeclareClassMetadata({ minVersion: "12.0.0", version: "14.1.3", ngImport: i0, type: MessageService, decorators: [{
            type: Injectable,
            args: [{
                    providedIn: 'root'
                }]
        }] });
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibWVzc2FnZS5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6IiIsInNvdXJjZXMiOlsiLi4vLi4vLi4vLi4vLi4vLi4vcHJvamVjdHMvYXBwLW5nMi1tb2R1bGUvc3JjL2xpYi9zZXJ2aWNlcy9tZXNzYWdlL21lc3NhZ2Uuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxzR0FBc0c7QUFBdEcsc0dBQXNHO0FBRXRHLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7O0FBSzNDLE1BQU0sT0FBTyxjQUFjO0lBRXZCLElBQUksQ0FBQyxPQUFlLEVBQUUsS0FBYyxFQUFFLE9BQWE7UUFDL0MsT0FBTyxHQUFHLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQyxPQUFPLEVBQUUsS0FBSyxFQUFFLE9BQU8sQ0FBQyxDQUFDO0lBQ3JELENBQUM7SUFFRCxPQUFPLENBQUMsT0FBZSxFQUFFLEtBQWMsRUFBRSxPQUFhO1FBQ2xELE9BQU8sR0FBRyxDQUFDLE9BQU8sQ0FBQyxPQUFPLENBQUMsT0FBTyxFQUFFLEtBQUssRUFBRSxPQUFPLENBQUMsQ0FBQztJQUN4RCxDQUFDO0lBRUQsSUFBSSxDQUFDLE9BQWUsRUFBRSxLQUFjLEVBQUUsT0FBYTtRQUMvQyxPQUFPLEdBQUcsQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLE9BQU8sRUFBRSxLQUFLLEVBQUUsT0FBTyxDQUFDLENBQUM7SUFDckQsQ0FBQztJQUVELEtBQUssQ0FBQyxPQUFlLEVBQUUsS0FBYyxFQUFFLE9BQWE7UUFDaEQsT0FBTyxHQUFHLENBQUMsT0FBTyxDQUFDLEtBQUssQ0FBQyxPQUFPLEVBQUUsS0FBSyxFQUFFLE9BQU8sQ0FBQyxDQUFDO0lBQ3RELENBQUM7SUFFRCxPQUFPLENBQUMsT0FBZSxFQUFFLEtBQWMsRUFBRSxRQUFnRCxFQUFFLE9BQWE7UUFDcEcsT0FBTyxHQUFHLENBQUMsT0FBTyxDQUFDLE9BQU8sQ0FBQyxPQUFPLEVBQUUsS0FBSyxFQUFFLFFBQVEsRUFBRSxPQUFPLENBQUMsQ0FBQztJQUNsRSxDQUFDOzsyR0FwQlEsY0FBYzsrR0FBZCxjQUFjLGNBRlgsTUFBTTsyRkFFVCxjQUFjO2tCQUgxQixVQUFVO21CQUFDO29CQUNSLFVBQVUsRUFBRSxNQUFNO2lCQUNyQiIsInNvdXJjZXNDb250ZW50IjpbIi8vLzxyZWZlcmVuY2UgcGF0aD1cIi4uLy4uLy4uLy4uLy4uLy4uL25vZGVfbW9kdWxlcy9hcHAtd2ViLXJlc291cmNlcy9BcHAvRnJhbWV3b3JrL3NjcmlwdHMvYXBwLmQudHNcIi8+XG5cbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcblxuQEluamVjdGFibGUoe1xuICAgIHByb3ZpZGVkSW46ICdyb290J1xufSlcbmV4cG9ydCBjbGFzcyBNZXNzYWdlU2VydmljZSB7XG5cbiAgICBpbmZvKG1lc3NhZ2U6IHN0cmluZywgdGl0bGU/OiBzdHJpbmcsIG9wdGlvbnM/OiBhbnkpOiBhbnkge1xuICAgICAgICByZXR1cm4gYXBwLm1lc3NhZ2UuaW5mbyhtZXNzYWdlLCB0aXRsZSwgb3B0aW9ucyk7XG4gICAgfVxuXG4gICAgc3VjY2VzcyhtZXNzYWdlOiBzdHJpbmcsIHRpdGxlPzogc3RyaW5nLCBvcHRpb25zPzogYW55KTogYW55IHtcbiAgICAgICAgcmV0dXJuIGFwcC5tZXNzYWdlLnN1Y2Nlc3MobWVzc2FnZSwgdGl0bGUsIG9wdGlvbnMpO1xuICAgIH1cblxuICAgIHdhcm4obWVzc2FnZTogc3RyaW5nLCB0aXRsZT86IHN0cmluZywgb3B0aW9ucz86IGFueSk6IGFueSB7XG4gICAgICAgIHJldHVybiBhcHAubWVzc2FnZS53YXJuKG1lc3NhZ2UsIHRpdGxlLCBvcHRpb25zKTtcbiAgICB9XG5cbiAgICBlcnJvcihtZXNzYWdlOiBzdHJpbmcsIHRpdGxlPzogc3RyaW5nLCBvcHRpb25zPzogYW55KTogYW55IHtcbiAgICAgICAgcmV0dXJuIGFwcC5tZXNzYWdlLmVycm9yKG1lc3NhZ2UsIHRpdGxlLCBvcHRpb25zKTtcbiAgICB9XG5cbiAgICBjb25maXJtKG1lc3NhZ2U6IHN0cmluZywgdGl0bGU/OiBzdHJpbmcsIGNhbGxiYWNrPzogKHJlc3VsdDogYm9vbGVhbiwgaW5mbz86IGFueSkgPT4gdm9pZCwgb3B0aW9ucz86IGFueSk6IGFueSB7XG4gICAgICAgIHJldHVybiBhcHAubWVzc2FnZS5jb25maXJtKG1lc3NhZ2UsIHRpdGxlLCBjYWxsYmFjaywgb3B0aW9ucyk7XG4gICAgfVxuXG59Il19