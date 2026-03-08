import {
  AfterViewInit,
  Component,
  ElementRef,
  Injector,
  NgZone,
  OnDestroy,
  OnInit,
  ViewChild,
  ViewEncapsulation
} from '@angular/core';
import {AppComponentBase} from '@shared/common/app-component-base';
import {Router, NavigationEnd, NavigationCancel} from '@angular/router';
import {Subscription} from 'rxjs';
import {MenuItem} from '@shared/layout/menu-item';
import {AppSessionService} from '@shared/common/session/app-session.service';
import {DrawerComponent, MenuComponent, ScrollComponent, ToggleComponent} from '@metronic/app/kt/components';
import {PermissionCheckerService} from 'app-ng2-module';

@Component({
  selector: 'sidebar-menu',
  templateUrl: './sidebar-menu.component.html',
  encapsulation: ViewEncapsulation.None,
})
export class SidebarMenuComponent extends AppComponentBase implements OnInit, AfterViewInit, OnDestroy {
  menuItems: MenuItem[];
  private unsubscribe: Subscription[] = [];
  @ViewChild('ktAsideScroll', {static: true}) ktAsideScroll: ElementRef;

  constructor(
    injector: Injector,
    private router: Router,
    private _appSessionService: AppSessionService,
    private _permissionCheckerService: PermissionCheckerService,
    public _zone: NgZone) {
    super(injector);
  }

  ngOnInit(): void {
    this.menuItems = this.getMenuItems();
    this.routingChanges();
    this.registerToEvents();
  }

  getMenuItems(): MenuItem[] {
    return [
      new MenuItem('Dashboard', '/app/admin/home', null, 'fa-duotone fa-chart-pie fs-2'),     
      new MenuItem('Tenants', '/app/admin/tenants', null, 'fa-duotone fa-buildings fs-2', 'Pages.Tenants'),

      new MenuItem('Administration', '', null, 'fa-duotone fa-tools fs-2', 'Pages.Administration', [
        new MenuItem('OrganizationUnits', '/app/admin/organization-units', null, 'fa-duotone fa-sitemap fs-2', 'Pages.Administration.OrganizationUnits'),
        new MenuItem('Roles', '/app/admin/roles', null, 'fa-duotone fa-users-class fs-2', 'Pages.Administration.Roles'),
        new MenuItem('Users', '/app/admin/users', null, 'fa-duotone fa-users-cog fs-2', 'Pages.Administration.Users'),
        new MenuItem('AuditLogs', '/app/admin/auditLogs', null, 'fa-duotone fa-file-signature fs-2', 'Pages.Administration.AuditLogs'),
        new MenuItem('Maintenance', '/app/admin/maintenance', null, 'fa-duotone fa-tools fs-2', 'Pages.Administration.Host.Maintenance'),
        new MenuItem('Settings', '/app/admin/tenantSettings', null, 'fa-duotone fa-cog fs-2', 'Pages.Administration.Tenant.Settings'),
      ]),

      new MenuItem('EmployeeAssetsRecord', '', null, 'fa-duotone fa-tools fs-2', 'Pages.EmployeeAssetsRecord', [
        new MenuItem('AssetSource', '/app/admin/organization-units', null, 'fa-duotone fa-sitemap fs-2', 'Pages.EmployeeAssetsRecord.AssetSources'),
        new MenuItem('AssetType', '/app/admin/roles', null, 'fa-duotone fa-users-class fs-2', 'Pages.EmployeeAssetsRecord.AssetTypes'),
        new MenuItem('AssetModel', '/app/admin/users', null, 'fa-duotone fa-users-cog fs-2', 'Pages.EmployeeAssetsRecord.AssetModels'),
        new MenuItem('AssetAttribute', '/app/admin/auditLogs', null, 'fa-duotone fa-file-signature fs-2', 'Pages.EmployeeAssetsRecord.AssetAttributes'),
        new MenuItem('AssetAttributeValue', '/app/admin/maintenance', null, 'fa-duotone fa-tools fs-2', 'Pages.EmployeeAssetsRecord.AssetAttributeValues'),
        new MenuItem('Settings', '/app/admin/tenantSettings', null, 'fa-duotone fa-cog fs-2', 'Pages.Administration.Tenant.Settings'),
      ]),

      new MenuItem('HumanResources', '', null, 'fa-duotone fa-tools fs-2', 'Pages.HumanResources', [
        
      ]),

    ];
  }

  checkChildMenuItemPermission(menuItem: MenuItem): boolean {
    for (let i = 0; i < menuItem.children.length; i++) {
      let subMenuItem = menuItem.children[i];

      if (subMenuItem.permissionName === '' || subMenuItem.permissionName === null) {
        if (subMenuItem.route) {
          return true;
        }
      } else if (this._permissionCheckerService.isGranted(subMenuItem.permissionName)) {
        return true;
      }

      if (subMenuItem.children && subMenuItem.children.length) {
        let isAnyChildItemActive = this.checkChildMenuItemPermission(subMenuItem);
        if (isAnyChildItemActive) {
          return true;
        }
      }
    }
    return false;
  }

  showMenuItem(menuItem: MenuItem): boolean {
    let hideMenuItem = false;

    if (menuItem.permissionName && !this._permissionCheckerService.isGranted(menuItem.permissionName)) {
      hideMenuItem = true;
    }

    if (!hideMenuItem && menuItem.children && menuItem.children.length) {
      return this.checkChildMenuItemPermission(menuItem);
    }

    return !hideMenuItem;
  }

  routingChanges() {
    const routerSubscription = this.router.events.subscribe((event) => {
      if (event instanceof NavigationEnd || event instanceof NavigationCancel) {
        this.reinitializeMenu();
      }
    });
    this.unsubscribe.push(routerSubscription);
  }

  showCurrentActive() {
    setTimeout(() => {
      const menuElement = document.getElementById('#kt_aside_menu');
      if (menuElement) {
        let menu = MenuComponent.getInstance(menuElement as HTMLElement);
        if (menu) {
          const item = document.querySelector('.menu-link.active');
          const parents = menu.getItemParentElements(item);
          menu.show(item);
          if (parents) {
            for (let i = 0; i < parents.length; i++) {
              menu.show(parents[i]);
            }
          }
        }
      }
    }, 50);
  }

  reinitializeMenu(): void {
    setTimeout(() => {
      MenuComponent.reinitialization();
      DrawerComponent.reinitialization();
      ToggleComponent.reinitialization();
      ScrollComponent.reinitialization();
    }, 50);
  }

  registerToEvents() {
    const onBadgesChange = () => {
      //
    };

    let self = this;
    this.subscribeToEvent('app.badges.refresh', () => {
      self._zone.run(() => {
        onBadgesChange();
      });
    });
  }

  ngOnDestroy() {
    this.unsubscribe.forEach((sb) => sb.unsubscribe());
  }

  ngAfterViewInit(): void {
    this.showCurrentActive();
  }
}
