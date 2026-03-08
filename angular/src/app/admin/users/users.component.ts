import {Component, Injector, OnInit, ViewChild, ViewEncapsulation, Output} from '@angular/core';
import {ActivatedRoute} from '@angular/router';
import {AppConsts} from '@shared/AppConsts';
import {appModuleAnimation} from '@shared/animations/routerTransition';
import {AppComponentBase} from '@shared/common/app-component-base';
import {
    EntityDtoOfInt64,
    GetUsersInput,
    UserListDto,
    UserServiceProxy
} from '@shared/service-proxies/service-proxies';
import {FileDownloadService} from '@shared/utils/file-download.service';
import {CreateOrEditUserModalComponent} from './create-or-edit-user-modal.component';
import {EditUserPermissionsModalComponent} from './edit-user-permissions-modal.component';
import {HttpClient} from '@angular/common/http';
import {finalize, map} from 'rxjs/operators';
import {PermissionTreeModalComponent} from '../shared/permission-tree-modal.component';
import {LocalStorageService} from '@shared/utils/local-storage.service';
import {GridDataResult} from '@node_modules/@progress/kendo-angular-grid';

@Component({
    templateUrl: './users.component.html',
    encapsulation: ViewEncapsulation.None,
    styleUrls: ['./users.component.less'],
    animations: [appModuleAnimation()]
})
export class UsersComponent extends AppComponentBase implements OnInit {

    @ViewChild('createOrEditUserModal', {static: true}) createOrEditUserModal: CreateOrEditUserModalComponent;
    @ViewChild('editUserPermissionsModal', {static: true}) editUserPermissionsModal: EditUserPermissionsModalComponent;
    @ViewChild('permissionFilterTreeModal', {static: true}) permissionFilterTreeModal: PermissionTreeModalComponent;

    uploadUrl: string;

    //Filters
    advancedFiltersAreShown = false;
    filterText = '';
    role = '';
    onlyLockedUsers = false;

    constructor(
        injector: Injector,
        private _userServiceProxy: UserServiceProxy,
        private _fileDownloadService: FileDownloadService,
        private _activatedRoute: ActivatedRoute,
        private _httpClient: HttpClient,
        private _localStorageService: LocalStorageService
    ) {
        super(injector);
        this.filterText = this._activatedRoute.snapshot.queryParams['filterText'] || '';
        this.uploadUrl = AppConsts.remoteServiceBaseUrl + '/Users/ImportFromExcel';
    }

    ngOnInit(): void {
        this.getUsers();
    }

    ImportUsers() {
        this.gridHelper.showLoadingIndicator();
       /* this._userServiceProxy.insertOutputUsers().subscribe(response => {

            this.getUsers();
            this.gridHelper.hideLoadingIndicator();

        });*/
    }

    getUsers(event?: any) {
        this.gridHelper.state = event;
        if (this.gridHelper.shouldResetPaging(event)) {
            this.gridHelper.state = this.gridHelper.defaultState;
        }
        this.gridHelper.showLoadingIndicator();
        this._userServiceProxy.getUsers(new GetUsersInput({
                filter: this.filterText,
                permissions: this.permissionFilterTreeModal.getSelectedPermissions(),
                role: this.role !== '' ? parseInt(this.role) : undefined,
                onlyLockedUsers: this.onlyLockedUsers,
                sorting: this.gridHelper.getSorting(this.gridHelper.state.sort),
                maxResultCount: this.gridHelper.state.take,
                skipCount: this.gridHelper.state.skip
            })
        ).pipe(
            map(result => ({data: result.items as UserListDto[], total: result.totalCount} as GridDataResult)),
            finalize(() => this.gridHelper.hideLoadingIndicator())
        ).subscribe(result => {
            this.gridHelper.gridData = result;
            this.setUsersProfilePictureUrl(result.data);
            this.gridHelper.hideLoadingIndicator();
        });
    }

    unlockUser(record): void {
        this._userServiceProxy.unlockUser(new EntityDtoOfInt64({id: record.id})).subscribe(() => {
            this.notify.success(this.l('UnlockedTheUser', record.userName));
        });
    }

    getRolesAsString(roles): string {
        let roleNames = '';

        for (let j = 0; j < roles.length; j++) {
            if (roleNames.length) {
                roleNames = roleNames + ', ';
            }

            roleNames = roleNames + roles[j].roleName;
        }

        return roleNames;
    }

    reloadPage(): void {
        this.getUsers(this.gridHelper.state);
    }

    exportToExcel(): void {
        this._userServiceProxy.getUsersToExcel(
            this.filterText,
            this.permissionFilterTreeModal.getSelectedPermissions(),
            this.role !== '' ? parseInt(this.role) : undefined,
            this.onlyLockedUsers,
            this.gridHelper.getSorting(this.gridHelper.state.sort))
            .subscribe(result => {
                this._fileDownloadService.downloadTempFile(result);
            });
    }

    createUser(): void {
        this.createOrEditUserModal.show();
    }

    uploadExcel(event): void {
        const formData: FormData = new FormData();
        const file = event.target.files[0];
        formData.append('file', file, file.name);

        this._httpClient
            .post<any>(this.uploadUrl, formData)
            .pipe(finalize(() => {
            }))
            .subscribe(response => {
                if (response.success) {
                    this.notify.success(this.l('ImportUsersProcessStart'));
                } else if (response.error != null) {
                    this.notify.error(this.l('ImportUsersUploadFailed'));
                }
            });
    }

    onUploadExcelError(): void {
        this.notify.error(this.l('ImportUsersUploadFailed'));
    }

    deleteUser(user: UserListDto): void {
        if (user.userName === AppConsts.userManagement.defaultAdminUserName) {
            this.message.warn(this.l('{0}UserCannotBeDeleted', AppConsts.userManagement.defaultAdminUserName));
            return;
        }

        this.message.confirm(
            this.l('UserDeleteWarningMessage', user.userName),
            this.l('AreYouSure'),
            (isConfirmed) => {
                if (isConfirmed) {
                    this._userServiceProxy.deleteUser(user.id)
                        .subscribe(() => {
                            this.reloadPage();
                            this.notify.success(this.l('SuccessfullyDeleted'));
                        });
                }
            }
        );
    }



    setUsersProfilePictureUrl(users: UserListDto[]): void {
        for (let i = 0; i < users.length; i++) {
            let user = users[i];
            this._localStorageService.getItem(AppConsts.authorization.encryptedAuthTokenName, function (err, value) {
                (user as any).profilePictureUrl = AppConsts.remoteServiceBaseUrl + '/Profile/GetProfilePictureByUser?userId=' + user.id + '&' + AppConsts.authorization.encryptedAuthTokenName + '=' + encodeURIComponent(value.token);
            });
        }
    }
}
