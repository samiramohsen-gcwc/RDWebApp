import {Component, ChangeDetectionStrategy, ViewEncapsulation} from '@angular/core';

@Component({
    selector: 'sidebar-logo',
    templateUrl: './sidebar-logo.component.html',
    encapsulation: ViewEncapsulation.None,
})
export class SidebarLogoComponent {
    get appLogo(): string {
        if (document.documentElement.dir === 'rtl') {
            return 'assets/img/logo icon2.png';
        } else {
            return 'assets/img/logo icon2.png';
        }
    }
}
