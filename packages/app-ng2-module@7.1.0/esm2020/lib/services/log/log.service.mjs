///<reference path="../../../../../../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
///<reference path="../../../../../../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
export class LogService {
    debug(logObject) {
        app.log.debug(logObject);
    }
    info(logObject) {
        app.log.info(logObject);
    }
    warn(logObject) {
        app.log.warn(logObject);
    }
    error(logObject) {
        app.log.error(logObject);
    }
    fatal(logObject) {
        app.log.fatal(logObject);
    }
}
LogService.ɵfac = i0.ɵɵngDeclareFactory({ minVersion: "12.0.0", version: "13.1.2", ngImport: i0, type: LogService, deps: [], target: i0.ɵɵFactoryTarget.Injectable });
LogService.ɵprov = i0.ɵɵngDeclareInjectable({ minVersion: "12.0.0", version: "13.1.2", ngImport: i0, type: LogService, providedIn: 'root' });
i0.ɵɵngDeclareClassMetadata({ minVersion: "12.0.0", version: "13.1.2", ngImport: i0, type: LogService, decorators: [{
            type: Injectable,
            args: [{
                    providedIn: 'root'
                }]
        }] });
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibG9nLnNlcnZpY2UuanMiLCJzb3VyY2VSb290IjoiIiwic291cmNlcyI6WyIuLi8uLi8uLi8uLi8uLi8uLi9wcm9qZWN0cy9hcHAtbmcyLW1vZHVsZS9zcmMvbGliL3NlcnZpY2VzL2xvZy9sb2cuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxzR0FBc0c7QUFBdEcsc0dBQXNHO0FBRXRHLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7O0FBSzNDLE1BQU0sT0FBTyxVQUFVO0lBRW5CLEtBQUssQ0FBQyxTQUFlO1FBQ2pCLEdBQUcsQ0FBQyxHQUFHLENBQUMsS0FBSyxDQUFDLFNBQVMsQ0FBQyxDQUFDO0lBQzdCLENBQUM7SUFFRCxJQUFJLENBQUMsU0FBZTtRQUNoQixHQUFHLENBQUMsR0FBRyxDQUFDLElBQUksQ0FBQyxTQUFTLENBQUMsQ0FBQztJQUM1QixDQUFDO0lBRUQsSUFBSSxDQUFDLFNBQWU7UUFDaEIsR0FBRyxDQUFDLEdBQUcsQ0FBQyxJQUFJLENBQUMsU0FBUyxDQUFDLENBQUM7SUFDNUIsQ0FBQztJQUVELEtBQUssQ0FBQyxTQUFlO1FBQ2pCLEdBQUcsQ0FBQyxHQUFHLENBQUMsS0FBSyxDQUFDLFNBQVMsQ0FBQyxDQUFDO0lBQzdCLENBQUM7SUFFRCxLQUFLLENBQUMsU0FBZTtRQUNqQixHQUFHLENBQUMsR0FBRyxDQUFDLEtBQUssQ0FBQyxTQUFTLENBQUMsQ0FBQztJQUM3QixDQUFDOzt1R0FwQlEsVUFBVTsyR0FBVixVQUFVLGNBRlAsTUFBTTsyRkFFVCxVQUFVO2tCQUh0QixVQUFVO21CQUFDO29CQUNSLFVBQVUsRUFBRSxNQUFNO2lCQUNyQiIsInNvdXJjZXNDb250ZW50IjpbIi8vLzxyZWZlcmVuY2UgcGF0aD1cIi4uLy4uLy4uLy4uLy4uLy4uL25vZGVfbW9kdWxlcy9hcHAtd2ViLXJlc291cmNlcy9BcHAvRnJhbWV3b3JrL3NjcmlwdHMvYXBwLmQudHNcIi8+XG5cbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcblxuQEluamVjdGFibGUoe1xuICAgIHByb3ZpZGVkSW46ICdyb290J1xufSlcbmV4cG9ydCBjbGFzcyBMb2dTZXJ2aWNlIHtcblxuICAgIGRlYnVnKGxvZ09iamVjdD86IGFueSk6IHZvaWQge1xuICAgICAgICBhcHAubG9nLmRlYnVnKGxvZ09iamVjdCk7XG4gICAgfVxuXG4gICAgaW5mbyhsb2dPYmplY3Q/OiBhbnkpOiB2b2lkIHtcbiAgICAgICAgYXBwLmxvZy5pbmZvKGxvZ09iamVjdCk7XG4gICAgfVxuXG4gICAgd2Fybihsb2dPYmplY3Q/OiBhbnkpOiB2b2lkIHtcbiAgICAgICAgYXBwLmxvZy53YXJuKGxvZ09iamVjdCk7XG4gICAgfVxuXG4gICAgZXJyb3IobG9nT2JqZWN0PzogYW55KTogdm9pZCB7XG4gICAgICAgIGFwcC5sb2cuZXJyb3IobG9nT2JqZWN0KTtcbiAgICB9XG5cbiAgICBmYXRhbChsb2dPYmplY3Q/OiBhbnkpOiB2b2lkIHtcbiAgICAgICAgYXBwLmxvZy5mYXRhbChsb2dPYmplY3QpO1xuICAgIH1cblxufSJdfQ==