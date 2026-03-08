import {Component, Injector, ChangeDetectionStrategy} from '@angular/core';
import {AppComponentBase} from '@shared/common/app-component-base';
import {appModuleAnimation} from '@shared/animations/routerTransition';
import {AppConsts} from '@shared/AppConsts';

@Component({
    templateUrl: './home.component.html',
    animations: [appModuleAnimation()],
    changeDetection: ChangeDetectionStrategy.OnPush,
/*    styles: [`
        @import url('http://kendo.cdn.telerik.com/2021.3.1109/styles/kendo.common.min.css');
        @import url('http://kendo.cdn.telerik.com/2021.3.1109/styles/kendo.materialblack.min.css');
    `]*/
})
export class HomeComponent extends AppComponentBase {
    viewerContainerStyle = {
        position: 'relative',
        width: '1000px',
        height: '1210px',
        left: '5px',
        right: '5px',
        direction: 'ltr',
        ['font-family']: 'ms sans serif'
    };
    serviceBaseUrl = AppConsts.remoteServiceBaseUrl;

    constructor(injector: Injector) {
        super(injector);
    }
}
