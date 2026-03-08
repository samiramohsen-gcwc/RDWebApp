import { LoginService } from '@account/login/login.service';
import { Component, Injector, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { AppComponentBase } from '@shared/common/app-component-base';
import { RaqamyAuthenticateModel } from '@shared/service-proxies/service-proxies';

@Component({
  template: `
      <div class="login-form">
          <div class="alert alert-success text-center" role="alert">
              <div class="alert-text">{{waitMessage}}</div>
          </div>
      </div>`
})

export class RaqamySsoComponent extends AppComponentBase implements OnInit {
  submitting = false;
  waitMessage: string;
  model: RaqamyAuthenticateModel = new RaqamyAuthenticateModel();
  constructor(injector: Injector,
              private loginService: LoginService,
              private _router: Router,
              private _activatedRoute: ActivatedRoute) {
      super(injector);
  }

  ngOnInit(): void {
      this.waitMessage = this.l('PleaseWaitToConfirmYourRaqamySessionMessage');
      this.model.s = this._activatedRoute.snapshot.queryParams['s'];
      this.model.i = this._activatedRoute.snapshot.queryParams['i'];

      this.showMainSpinner();

      this.submitting = true;
      this.loginService.raqamyAuthenticate(
          this.model,
          null,
          () => {
              this.submitting = false;
              this.hideMainSpinner();
          }
      );
  }
}