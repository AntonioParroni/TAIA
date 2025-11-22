import { NgModule } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import {
  NbButtonModule,
  NbCardModule,
  NbDatepickerModule,
  NbIconModule,
  NbInputModule,
  NbListModule,
  NbSelectModule,
  NbTreeGridModule,
} from '@nebular/theme';
import { Ng2SmartTableModule } from 'ng2-smart-table';
import { ThemeModule } from '../../@theme/theme.module';
import { TablesRoutingModule, routedComponents } from './tables-routing.module';
import { FsIconComponent } from './tree-grid/tree-grid.component';
import { NgxUploadModule } from '@wkoza/ngx-upload';
import { CustomComponentsModule } from '../../custom-components/custom-components-module';
import { TotalValuesComponent } from './reported-hours-table/total-values/total-values.component';

@NgModule({
  imports: [
    NbCardModule,
    NbTreeGridModule,
    NbIconModule,
    NbInputModule,
    ThemeModule,
    TablesRoutingModule,
    Ng2SmartTableModule,
    NbDatepickerModule,
    NbSelectModule,
    NbButtonModule,
    ReactiveFormsModule,
    NgxUploadModule,
    NbListModule,
    CustomComponentsModule
  ],
  declarations: [...routedComponents, FsIconComponent, TotalValuesComponent],
})
export class TablesModule {}
