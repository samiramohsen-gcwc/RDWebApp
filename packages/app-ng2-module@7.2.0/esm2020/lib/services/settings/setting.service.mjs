///<reference path="../../../../../../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
///<reference path="../../../../../../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
export class SettingService {
    get(name) {
        return app.setting.get(name);
    }
    getBoolean(name) {
        return app.setting.getBoolean(name);
    }
    getInt(name) {
        return app.setting.getInt(name);
    }
}
SettingService.ɵfac = i0.ɵɵngDeclareFactory({ minVersion: "12.0.0", version: "14.1.3", ngImport: i0, type: SettingService, deps: [], target: i0.ɵɵFactoryTarget.Injectable });
SettingService.ɵprov = i0.ɵɵngDeclareInjectable({ minVersion: "12.0.0", version: "14.1.3", ngImport: i0, type: SettingService, providedIn: 'root' });
i0.ɵɵngDeclareClassMetadata({ minVersion: "12.0.0", version: "14.1.3", ngImport: i0, type: SettingService, decorators: [{
            type: Injectable,
            args: [{
                    providedIn: 'root'
                }]
        }] });
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2V0dGluZy5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6IiIsInNvdXJjZXMiOlsiLi4vLi4vLi4vLi4vLi4vLi4vcHJvamVjdHMvYXBwLW5nMi1tb2R1bGUvc3JjL2xpYi9zZXJ2aWNlcy9zZXR0aW5ncy9zZXR0aW5nLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsc0dBQXNHO0FBQXRHLHNHQUFzRztBQUV0RyxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDOztBQUszQyxNQUFNLE9BQU8sY0FBYztJQUV2QixHQUFHLENBQUMsSUFBWTtRQUNaLE9BQU8sR0FBRyxDQUFDLE9BQU8sQ0FBQyxHQUFHLENBQUMsSUFBSSxDQUFDLENBQUM7SUFDakMsQ0FBQztJQUVELFVBQVUsQ0FBQyxJQUFZO1FBQ25CLE9BQU8sR0FBRyxDQUFDLE9BQU8sQ0FBQyxVQUFVLENBQUMsSUFBSSxDQUFDLENBQUM7SUFDeEMsQ0FBQztJQUVELE1BQU0sQ0FBQyxJQUFZO1FBQ2YsT0FBTyxHQUFHLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsQ0FBQztJQUNwQyxDQUFDOzsyR0FaUSxjQUFjOytHQUFkLGNBQWMsY0FGWCxNQUFNOzJGQUVULGNBQWM7a0JBSDFCLFVBQVU7bUJBQUM7b0JBQ1IsVUFBVSxFQUFFLE1BQU07aUJBQ3JCIiwic291cmNlc0NvbnRlbnQiOlsiLy8vPHJlZmVyZW5jZSBwYXRoPVwiLi4vLi4vLi4vLi4vLi4vLi4vbm9kZV9tb2R1bGVzL2FwcC13ZWItcmVzb3VyY2VzL0FwcC9GcmFtZXdvcmsvc2NyaXB0cy9hcHAuZC50c1wiLz5cblxuaW1wb3J0IHsgSW5qZWN0YWJsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xuXG5ASW5qZWN0YWJsZSh7XG4gICAgcHJvdmlkZWRJbjogJ3Jvb3QnXG59KVxuZXhwb3J0IGNsYXNzIFNldHRpbmdTZXJ2aWNlIHtcblxuICAgIGdldChuYW1lOiBzdHJpbmcpOiBzdHJpbmcge1xuICAgICAgICByZXR1cm4gYXBwLnNldHRpbmcuZ2V0KG5hbWUpO1xuICAgIH1cblxuICAgIGdldEJvb2xlYW4obmFtZTogc3RyaW5nKTogYm9vbGVhbiB7XG4gICAgICAgIHJldHVybiBhcHAuc2V0dGluZy5nZXRCb29sZWFuKG5hbWUpO1xuICAgIH1cbiAgICBcbiAgICBnZXRJbnQobmFtZTogc3RyaW5nKTogbnVtYmVyIHtcbiAgICAgICAgcmV0dXJuIGFwcC5zZXR0aW5nLmdldEludChuYW1lKTtcbiAgICB9XG5cbn0iXX0=