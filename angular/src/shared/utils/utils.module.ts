import {CommonModule} from '@angular/common';
import {NgModule} from '@angular/core';
import {AutoFocusDirective} from './auto-focus.directive';
import {BusyIfDirective} from './busy-if.directive';
import {ButtonBusyDirective} from './button-busy.directive';
import {ScriptLoaderService} from './script-loader.service';
import {StyleLoaderService} from './style-loader.service';
import {ArrayToTreeConverterService} from './array-to-tree-converter.service';
import {DatePickerMomentModifierDirective} from './date-picker-moment-modifier.directive';
import {DateRangePickerMomentModifierDirective} from './date-range-picker-moment-modifier.directive';
import {MomentFormatPipe} from './moment-format.pipe';
import {MomentFromNowPipe} from './moment-from-now.pipe';
import {AppLocalizationService} from '@app/shared/common/localization/app-localization.service';
import {PasswordComplexityValidator} from '@shared/utils/validation/password-complexity-validator.directive';
import {EqualValidator} from '@shared/utils/validation/equal-validator.directive';
import {LocalStorageService} from '@shared/utils/local-storage.service';
import {ValidationMessagesComponent} from '@shared/utils/validation-messages.component';
import {LocalizePipe} from '@shared/common/pipes/localize.pipe';
import {PermissionPipe} from '@shared/common/pipes/permission.pipe';
import {PermissionAnyPipe} from '@shared/common/pipes/permission-any.pipe';
import {FeatureCheckerPipe} from '@shared/common/pipes/feature-checker.pipe';
import {PermissionAllPipe} from '@shared/common/pipes/permission-all.pipe';
import {TreeDataHelperService} from '@shared/utils/tree-data-helper.service';
import {FileDownloadService} from '@shared/utils/file-download.service';

@NgModule({
    imports: [
        CommonModule
    ],
    providers: [
        FileDownloadService,
        AppLocalizationService,
        LocalStorageService,
        ScriptLoaderService,
        StyleLoaderService,
        ArrayToTreeConverterService,
        TreeDataHelperService,
    ],
    declarations: [
        EqualValidator,
        PasswordComplexityValidator,
        ButtonBusyDirective,
        AutoFocusDirective,
        BusyIfDirective,
        MomentFormatPipe,
        MomentFromNowPipe,
        ValidationMessagesComponent,
        LocalizePipe,
        PermissionPipe,
        PermissionAnyPipe,
        FeatureCheckerPipe,
        DatePickerMomentModifierDirective,
        DateRangePickerMomentModifierDirective,
        PermissionAllPipe
    ],
    exports: [
        EqualValidator,
        PasswordComplexityValidator,
        ButtonBusyDirective,
        AutoFocusDirective,
        BusyIfDirective,
        MomentFormatPipe,
        MomentFromNowPipe,
        ValidationMessagesComponent,
        LocalizePipe,
        PermissionPipe,
        PermissionAnyPipe,
        FeatureCheckerPipe,
        DatePickerMomentModifierDirective,
        DateRangePickerMomentModifierDirective,
        PermissionAllPipe
    ]
})
export class UtilsModule {

}
