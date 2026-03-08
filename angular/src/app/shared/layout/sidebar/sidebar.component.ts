import {Component, ChangeDetectionStrategy, Renderer2, OnInit, ViewEncapsulation} from '@angular/core';
import {LayoutStoreService} from '@shared/layout/layout-store.service';

@Component({
    selector: 'sidebar',
    templateUrl: './sidebar.component.html',
    encapsulation: ViewEncapsulation.None,
})
export class SidebarComponent implements OnInit {
    currentTheme = 'dark ';
    constructor() {
    }

    ngOnInit(): void {
        this.currentTheme = app.setting.get('App.UiTheme');
    }
}
