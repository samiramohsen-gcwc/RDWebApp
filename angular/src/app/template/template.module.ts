import {NgModule} from '@angular/core';
import {CommonModule} from '@angular/common';
import {templateRoutingModule} from './template-routing.module';
import {SubheaderModule} from '@app/shared/common/sub-header/subheader.module';
import {AppSharedModule} from '@app/shared/app-shared.module';
import {BsDatepickerModule} from 'ngx-bootstrap/datepicker';
import {BsDropdownModule} from 'ngx-bootstrap/dropdown';
import {ModalModule} from 'ngx-bootstrap/modal';
import {SharedModule} from '@progress/kendo-angular-grid';
import {UtilsModule} from '@shared/utils/utils.module';
import {NgChartsModule} from 'ng2-charts';
import {PopoverModule} from 'ngx-bootstrap/popover';
import {TabsModule} from 'ngx-bootstrap/tabs';
import {TooltipModule} from 'ngx-bootstrap/tooltip';
import {PopupComponent} from './popup/popup.component';
import {NgxGraphModule} from '@node_modules/@swimlane/ngx-graph';
import {MatExpansionModule} from '@angular/material/expansion';
import { MatFormFieldModule } from '@angular/material/form-field';

@NgModule({
  declarations: [
    PopupComponent,
  ],
  imports: [                       
    CommonModule,
    templateRoutingModule,
    SubheaderModule,
    ModalModule.forRoot(),
    TabsModule.forRoot(),
    TooltipModule.forRoot(),
    PopoverModule.forRoot(),
    BsDropdownModule.forRoot(),
    BsDatepickerModule.forRoot(),
    NgChartsModule,
    UtilsModule,
    SharedModule,
    AppSharedModule,
    NgxGraphModule,
    MatExpansionModule,
    MatFormFieldModule
  ]
})
export class templateModule {
}
