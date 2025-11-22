import { Component, Input, OnInit } from '@angular/core';
import { NbSortDirection, NbSortRequest, NbTreeGridDataSource, NbTreeGridDataSourceBuilder } from '@nebular/theme';
import { DashboardService } from '../../../@core/services/dashboard.service';
import { DashboardCustomer } from '../../../@core/models/dashboard-models/dashboard-customer';
import { DashboardTimesheet } from '../../../@core/models/dashboard-models/dasboard-timesheet';
import { DashboardInvoice } from '../../../@core/models/dashboard-models/dasboard-invoice';

interface TreeNode<T> {
  data: T;
  children?: TreeNode<T>[];
  expanded?: boolean;
}

interface FSEntry {
  Customer: string;
  kind: string;
  SendDate: string;
  PeriodStart: string;
  PeriodEnd: string;
}

@Component({
  selector: 'ngx-customers-tree-grid',
  templateUrl: './customers-tree-grid.component.html',
  styleUrls: ['./customers-tree-grid.component.scss'],
})
export class CustomersTreeGridComponent implements OnInit {
  constructor(
    private dashboardService: DashboardService,
    private dataSourceBuilder: NbTreeGridDataSourceBuilder<FSEntry>
  ) {
    this.dashboardService.getTreeGridInfo().subscribe(data => {
      this.createDataForTree(data);
    });
  }

  customColumn = 'Customer';
  defaultColumns = ['SendDate', 'PeriodStart', 'PeriodEnd'];
  headersColumns = ['Send date', 'Period start', 'Period end'];
  allColumns = [this.customColumn, ...this.defaultColumns];

  dataSource: NbTreeGridDataSource<FSEntry>;
  sortColumn: string;
  sortDirection: NbSortDirection = NbSortDirection.NONE;

  updateSort(sortRequest: NbSortRequest): void {
    this.sortColumn = sortRequest.column;
    this.sortDirection = sortRequest.direction;
  }

  getSortDirection(column: string): NbSortDirection {
    if (this.sortColumn === column) {
      return this.sortDirection;
    }
    return NbSortDirection.NONE;
  }

  createDataForTree(customersData: DashboardCustomer[]): void {
    const tabelData: TreeNode<FSEntry>[] = [];
    customersData.forEach((element: DashboardCustomer) => {
      const timesheetsData: TreeNode<FSEntry>[] = [];
      element.timesheets.forEach((timesheet: DashboardTimesheet) => {
        timesheetsData.push({
          data: {
            Customer: timesheet.timesheetName,
            SendDate: new Date(timesheet.timesheetDate).toLocaleDateString(),
            kind: 'file',
            PeriodStart: new Date(timesheet.periodStart).toLocaleDateString(),
            PeriodEnd: new Date(timesheet.periodEnd).toLocaleDateString(),
          },
        });
      });

      const invoicesData: TreeNode<FSEntry>[] = [];
      element.invoices.forEach((invoice: DashboardInvoice) => {
        invoicesData.push({
          data: {
            Customer: invoice.invoiceName,
            SendDate: new Date(invoice.invoiceDate).toLocaleDateString(),
            kind: 'file',
            PeriodStart: new Date(invoice.periodStart).toLocaleDateString(),
            PeriodEnd: new Date(invoice.periodEnd).toLocaleDateString(),
          },
        });
      });

      tabelData.push({
        data: {
          Customer:
            element.customerName +
            ` (Timesheets: ${element.timesheetsNumber},
                    Invoices: ${element.invoicesNumber})`,
          SendDate: null,
          kind: 'dir',
          PeriodStart: null,
          PeriodEnd: null,
        },
        children: [
          {
            data: {
              Customer: 'Timesheets',
              SendDate: null,
              kind: 'dir',
              PeriodStart: null,
              PeriodEnd: null,
            },
            children: timesheetsData,
          },
          {
            data: {
              Customer: 'Invoices',
              SendDate: null,
              kind: 'dir',
              PeriodStart: null,
              PeriodEnd: null,
            },
            children: invoicesData,
          },
        ],
      });
    });

    this.dataSource = this.dataSourceBuilder.create(tabelData);
  }

  getShowOn(index: number) {
    const minWithForMultipleColumns = 400;
    const nextColumnStep = 100;
    return minWithForMultipleColumns + nextColumnStep * index;
  }

  ngOnInit(): void {}

  hasCorrectDocumentsNumber(row?: string) {
    if (row?.includes('Timesheets: 0') || row?.includes('Invoices: 0')) {
      return false;
    } else {
      return true;
    }
  }
}

@Component({
  selector: 'ngx-fs-icon',
  template: `
    <nb-tree-grid-row-toggle [expanded]="expanded" *ngIf="isDir(); else fileIcon"> </nb-tree-grid-row-toggle>
    <ng-template #fileIcon>
      <nb-icon icon="file-text-outline"></nb-icon>
    </ng-template>
  `,
})
export class FsIconComponent {
  @Input() kind: string;
  @Input() expanded: boolean;

  isDir(): boolean {
    return this.kind === 'dir';
  }
}
