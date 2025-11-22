import { NgModule } from '@angular/core';
import { NbCardModule, NbIconModule, NbInputModule, NbProgressBarModule, NbTreeGridModule} from '@nebular/theme';
import { MonthlyProgressComponent } from './monthly-progress/monthly-progress.component';
import { ThemeModule } from '../../@theme/theme.module';
import { MainDashboardComponent } from './main-dashboard.component';
import { CustomersTreeGridComponent, FsIconComponent } from './customers-tree-grid/customers-tree-grid.component';

@NgModule({
  declarations: [
    MonthlyProgressComponent,
    MainDashboardComponent,
    CustomersTreeGridComponent,
    FsIconComponent,
  ],
  imports: [
    ThemeModule,
    NbCardModule,
    NbProgressBarModule,
    NbTreeGridModule,
    NbIconModule,
    NbInputModule,
  ],
  exports: [
    MainDashboardComponent,
  ],
})
export class MainDashboardModule { }
