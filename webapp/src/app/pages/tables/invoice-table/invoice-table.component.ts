import { Component, OnInit } from '@angular/core';
import { LocalDataSource } from 'ng2-smart-table';
import { InvoiceService } from '../../../@core/services/invoice.service';
import { FormControl, FormGroup } from '@angular/forms';
import { CustomerService } from '../../../@core/services/customer.service';
import { Customer } from '../../../@core/models/customer.interface';
import { InvoiceInfo } from '../../../@core/models/ui-models/invoice-info';
import { InvoiceCustomerCounters } from '../../../@core/models/ui-models/invoice-customer-counters';
import { CustomDatepickerDateRenderComponent } from '../../../custom-components/custom-datepicker-renders/custom-datepicker-date-render.component';
import { CustomDatepickerDateTimeRenderComponent } from '../../../custom-components/custom-datepicker-renders/custom-datepicker-datetime-render.component';
import { ValueTitleData } from '../../../@core/models/value-title-data.interface';
import * as FilterFunctions from '../../../@core/utils/filter-functions/customFilterFunctions';



@Component({
  selector: 'ngx-invoice-table',
  templateUrl: './invoice-table.component.html',
  styleUrls: ['./invoice-table.component.scss'],
})

export class InvoiceTableComponent implements OnInit {

  constructor(private invoiceService: InvoiceService, private customersService: CustomerService) { }
  source: LocalDataSource = new LocalDataSource();
  customers: Customer[];
  invoiceCounter: InvoiceCustomerCounters[];

  form: FormGroup = new FormGroup({
    customer: new FormControl(''),
    timePicker: new FormControl(
      {
        start: new Date(new Date().getFullYear(), new Date().getMonth() - 1, 1),
        end: new Date(new Date().getFullYear(), new Date().getMonth(), 0),
      }),
    invoiceNumber: new FormControl(''),
    invoiceDate: new FormControl(''),
  });

  settings = {
    actions: {
      add : false,
      edit: false,
    },
    delete: {
      deleteButtonContent: '<i class="nb-trash"></i>',
      confirmDelete: true,
    },
    columns: {
      id: {
        title: '№',
        width: '25px',
      },
      customerName: {
        title: 'Customer name',
        filter: {
          type: 'list',
          config: {
            selectText: 'All',
            list: [],
          },
        },
        filterFunction: FilterFunctions.CommonFilterFunction,
        valuePrepareFunction: FilterFunctions.CommonValuePrepareFunction,
      },
      invoiceName: {
        title: 'Invoice name',
      },
      createdDate: {
        title: 'Created date',
        type: 'custom',
        renderComponent: CustomDatepickerDateTimeRenderComponent,
        filterFunction: FilterFunctions.DateTimeFilterFunction,
        editable: false,
        sort: true,
        sortDirection: 'desc',
      },
      invoiceDate: {
        title: 'Invoice date',
        type: 'custom',
        renderComponent: CustomDatepickerDateRenderComponent,
        filterFunction: FilterFunctions.DateFilterFunction,
      },
      periodStart: {
        title: 'Period start',
        type: 'custom',
        renderComponent: CustomDatepickerDateRenderComponent,
        filterFunction: FilterFunctions.DateFilterFunction,
      },
      periodEnd: {
        title: 'Period end',
        type: 'custom',
        renderComponent: CustomDatepickerDateRenderComponent,
        filterFunction: FilterFunctions.DateFilterFunction,
      },
    },
  };

  ngOnInit(): void {
    this.refreshCustomers();
    this.refreshTable(this.source);
    this.form.get('invoiceDate').setValue(new Date());
  }

  private refreshTable(source: LocalDataSource): void {
    this.invoiceService.getInvoicesInfoData().subscribe((data) => {
      source.load(data);
    });
    this.invoiceService.getInvoicesCustomerCountersData().subscribe((data) => {
      this.invoiceCounter = data;
      this.CustomerChange(this.form.get('customer').value);
    });

  }

  CustomerChange($event) {
    const customerId = $event;
    const customerName = this.customers.find((customer) => customer.id === customerId).customerName;
    const customerInvoiceCount = this.invoiceCounter.find((counter) => counter.customerName === customerName).count + 1;
    this.form.get('invoiceNumber').setValue(customerInvoiceCount);
  }

  generatePdf(): void {
    const startPeriod: Date = new Date(`${this.form.value.timePicker.start}`);
    const endPeriod: Date = new Date(`${this.form.value.timePicker.end}`);
    const invoiceDate: Date = new Date(`${this.form.value.invoiceDate}`);
    const invoiceNumber: number = Number(this.form.value.invoiceNumber);

    const startPeriodString = `${startPeriod.getFullYear()}-${startPeriod.getMonth() + 1}-${startPeriod.getDate()}`;
    const endPeriodString = `${endPeriod.getFullYear()}-${endPeriod.getMonth() + 1}-${endPeriod.getDate()}`;
    const invoiceDateString = `${invoiceDate.getFullYear()}-${invoiceDate.getMonth() + 1}-${invoiceDate.getDate()}`;

    this.invoiceService.generatePdf(this.form.value.customer, invoiceNumber, invoiceDateString, startPeriodString, endPeriodString)
      .subscribe(() => this.refreshTable(this.source));
  }

  onDeleteConfirm($event): void {
    if (window.confirm('Are you sure you want to delete?')) {
      this.invoiceService.deleteInvoice($event.data.id).subscribe(() =>
          this.refreshTable(this.source),
      );
    }
  }

  private refreshCustomers(): void {
    this.customersService.getAllCustomers().subscribe((data) => {
      this.customers = data;
      this.form.get('customer').setValue(this.customers[0].id);
      const customersForFilter = new Array<ValueTitleData>();
      data.forEach(customer => {
          customersForFilter.push(
            {value: customer.customerName, title: customer.customerName});
      });
      this.settings.columns.customerName.filter.config.list = customersForFilter;
      this.settings = Object.assign({}, this.settings);
    });
  }
}
