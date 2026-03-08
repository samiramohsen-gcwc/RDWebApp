import {AfterViewInit, Component, Injector, Input, OnInit, ViewEncapsulation} from '@angular/core';
import {AppComponentBase} from '@shared/common/app-component-base';
import {AppAuthService} from '@app/shared/common/auth/app-auth.service';
import {ProfileServiceProxy} from '@shared/service-proxies/service-proxies';
import {AppConsts} from '@shared/AppConsts';
import {BehaviorSubject} from 'rxjs';

@Component({
    selector: 'header-user-menu',
    templateUrl: './header-user-menu.component.html',
    encapsulation: ViewEncapsulation.None,
})
export class HeaderUserMenuComponent extends AppComponentBase implements OnInit, AfterViewInit {
    userName = '';
    usernameFirstLetter = '';
    profilePicture = new BehaviorSubject(AppConsts.appBaseUrl + '/assets/metronic/media/avatars/blank.png');
    @Input() togglerCssClass = 'btn btn-icon btn-active-light-primary position-relative w-auto h-30px h-md-40px px-5';
    @Input() textCssClass = 'text-dark-50 font-weight-bolder font-size-base d-none d-md-inline me-3';
    @Input() symbolCssClass = 'symbol symbol-lg-30px symbol-20px';
    @Input() symbolTextCssClass = 'symbol-label fs-2 fw-bold bg-success text-inverse-success';
    constructor(injector: Injector,
                private _authService: AppAuthService,
                private _profileServiceProxy: ProfileServiceProxy,
    ) {
        super(injector);
    }

    ngOnInit(): void {
        this.getProfilePicture();
        this.registerToEvents();
        this.userName =  this.appSession.user.userName;
        this.usernameFirstLetter =  this.userName.substring(0, 1).toUpperCase();

    }

    changeProfilePicture(): void {
        app.event.trigger('app.show.changeProfilePictureModal');
    }
    changeMySettings(): void {
        app.event.trigger('app.show.mySettingsModal');
    }
    changePassword(): void {
        app.event.trigger('app.show.changePasswordModal');
    }

    getProfilePicture(): void {
        this._profileServiceProxy.getProfilePicture().subscribe((result) => {
            if (result && result.profilePicture) {
                this.profilePicture.next('data:image/jpeg;base64,' + result.profilePicture);
            }
        });
    }

    logout(): void {
        this._authService.logout();
    }

    registerToEvents() {
        this.subscribeToEvent('profilePictureChanged', () => {
            this.getProfilePicture();
        });
        this.subscribeToEvent('app.onMySettingsModalSaved', () => {
            this.onMySettingsModalSaved();
        });
    }

    onMySettingsModalSaved(): void {
        this.usernameFirstLetter = this.appSession.getShownLoginName().substring(0, 1).toUpperCase();
    }

    ngAfterViewInit(): void {
        this.getProfilePicture();
    }
}
