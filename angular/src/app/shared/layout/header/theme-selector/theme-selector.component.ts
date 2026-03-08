import {Component, Injector, OnInit} from '@angular/core';
import {ChangeUiThemeInput, ConfigurationServiceProxy} from '@shared/service-proxies/service-proxies';
import {AppComponentBase} from '@shared/common/app-component-base';

@Component({
    selector: 'theme-selector',
    templateUrl: './theme-selector.component.html',
    styles: []
})
export class ThemeSelectorComponent extends AppComponentBase implements OnInit {
    private _currentTheme: string;
    public get currentTheme(): string {
        return this._currentTheme;
    }
    public set currentTheme(value: string) {
        this._currentTheme = value;
    }
    constructor(injector: Injector, private _configurationServiceProxy: ConfigurationServiceProxy) {
        super(injector);
    }

    ngOnInit(): void {
        this.currentTheme = app.setting.get('App.UiTheme');
    }

    changeTheme(themeName) {
        let input = new ChangeUiThemeInput();
        input.theme = themeName;
        this._configurationServiceProxy.changeUiTheme(input).subscribe(() => {
            window.location.reload();
        });
    }

}
