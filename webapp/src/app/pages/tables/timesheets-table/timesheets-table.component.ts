import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { LocalDataSource } from 'ng2-smart-table';
import { Customer } from '../../../@core/models/customer.interface';
import { CustomerService } from '../../../@core/services/customer.service';
import { TimesheetService } from '../../../@core/services/timesheet.service';
import { CustomDatepickerDateTimeRenderComponent } from '../../../custom-components/custom-datepicker-renders/custom-datepicker-datetime-render.component';
import { CustomDatepickerDateRenderComponent } from '../../../custom-components/custom-datepicker-renders/custom-datepicker-date-render.component';
import * as FilterFunctions from '../../../@core/utils/filter-functions/customFilterFunctions';

@Component({
  selector: 'ngx-timesheets-table',
  templateUrl: './timesheets-table.component.html',
  styleUrls: ['./timesheets-table.component.scss'],
})
export class TimesheetsTableComponent implements OnInit {
  constructor(private timesheetService: TimesheetService, private customersService: CustomerService) {}

  form: FormGroup = new FormGroup({
    customer: new FormControl(''),
    timePicker: new FormControl({
      start: new Date(new Date().getFullYear(), new Date().getMonth() - 1, 1),
      end: new Date(new Date().getFullYear(), new Date().getMonth(), 0),
    }),
  });

  source: LocalDataSource = new LocalDataSource();
  customers: Customer[];

  settings = {
    actions: {
      add: false,
      edit: false,
    },
    delete: {
      deleteButtonContent: '<i class="nb-trash"></i>',
      confirmDelete: true,
    },
    columns: {
      id: {
        title: 'id',
        hide: true,
      },
      customerName: {
        title: 'Customer name',
      },
      timesheetName: {
        title: 'File name',
      },
      timesheetDate: {
        title: 'Generated date',
        type: 'custom',
        sort: true,
        sortDirection: 'desc',
        renderComponent: CustomDatepickerDateTimeRenderComponent,
        filterFunction: FilterFunctions.DateTimeFilterFunction
      },
      periodStart: {
        title: 'Period start',
        type: 'custom',
        renderComponent: CustomDatepickerDateRenderComponent,
        filterFunction: FilterFunctions.DateFilterFunction      
      },
      periodEnd: {
        title: 'Period end',
        type: 'custom',
        renderComponent: CustomDatepickerDateRenderComponent,
        filterFunction: FilterFunctions.DateFilterFunction      
      },
    },
  };

  ngOnInit(): void {
    this.refreshCustomers();
    this.refreshTable(this.source);
  }

  private refreshTable(source: LocalDataSource): void {
    this.timesheetService.getAllTimesheets().subscribe(data => {
      source.load(data);
    });
  }

  private refreshCustomers(): void {
    this.customersService.getAllCustomers().subscribe(data => {
      this.customers = data;
      this.form.get('customer').setValue(this.customers[0].id);
    });
  }

  generatePdf(): void {
    const startPeriod: Date = new Date(`${this.form.value.timePicker.start}`);
    const endPeriod: Date = new Date(`${this.form.value.timePicker.end}`);

    const startPeriodString = `${startPeriod.getFullYear()}-${startPeriod.getMonth() + 1}-${startPeriod.getDate()}`;
    const endPeriodString = `${endPeriod.getFullYear()}-${endPeriod.getMonth() + 1}-${endPeriod.getDate()}`;

    this.timesheetService
      .generatePdf(this.form.value.customer, startPeriodString, endPeriodString)
      .subscribe(() => this.refreshTable(this.source));
  }

  onDeleteConfirm($event): void {
    if (window.confirm('Are you sure you want to delete?')) {
      this.timesheetService.deleteTimesheet($event.data.id).subscribe(() => this.refreshTable(this.source));
    }
  }
}
