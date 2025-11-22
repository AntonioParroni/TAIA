import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { TablesComponent } from './tables.component';
import { TreeGridComponent } from './tree-grid/tree-grid.component';
import { ProjectTableComponent } from './project-table/project-table.component';
import { TimesheetsTableComponent } from './timesheets-table/timesheets-table.component';
import { TimeReportTableComponent } from './timereports-table/timereport-table.component';
import { InvoiceTableComponent } from './invoice-table/invoice-table.component';
import { CustomersTableComponent } from './customers-table/customers-table.component';
import { PositionsTableComponent } from './positions-table/positions-table.component';
import { CustomerRateCardsTableComponent } from './customer-rate-cards-table/customer-rate-cards-table.component';
import { PeopleTableComponent } from './people-table/people-table.component';
import { ReportedHoursTableComponent } from './reported-hours-table/reported-hours-table.component';

const routes: Routes = [
  {
    path: '',
    component: TablesComponent,
    children: [
      {
        path: 'project-table',
        component: ProjectTableComponent,
      },
      {
        path: 'customers-table',
        component: CustomersTableComponent,
      },
      {
        path: 'customer-rate-cards-table',
        component: CustomerRateCardsTableComponent,
      },
      {
        path: 'people-table',
        component: PeopleTableComponent,
      },
      {
        path: 'timesheets-table',
        component: TimesheetsTableComponent,
      },
      {
        path: 'timereports-table',
        component: TimeReportTableComponent,
      },
      {
        path: 'reported-hours-table',
        component: ReportedHoursTableComponent,
      },
      {
        path: 'invoice-table',
        component: InvoiceTableComponent,
      },
      {
        path: 'positions-table',
        component: PositionsTableComponent,
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class TablesRoutingModule {}

export const routedComponents = [
  TablesComponent,
  TreeGridComponent,
  ProjectTableComponent,
  TimesheetsTableComponent,
  TimeReportTableComponent,
  InvoiceTableComponent,
  CustomersTableComponent,
  PositionsTableComponent,
  CustomerRateCardsTableComponent,
  PeopleTableComponent,
  ReportedHoursTableComponent,
];
