import { Component, OnInit } from '@angular/core';
import { LocalDataSource } from 'ng2-smart-table';
import { ProjectService } from '../../../@core/services/project.service';
import { ProjectInfo } from '../../../@core/models/ui-models/project-info';
import { Project } from '../../../@core/models/project.interface';
import { Customer } from '../../../@core/models/customer.interface';
import { CustomerService } from '../../../@core/services/customer.service';
import { ValueTitleData } from '../../../@core/models/value-title-data.interface';
import { ViewCheckBoxComponent } from '../../../custom-components/custom-checkbox-render/custom-checkbox-render.component';
import { EditCheckBoxComponent } from '../../../custom-components/custom-checkbox-editor/custom-checkbox-editor.component';
import { AutoCompleterEditorComponent } from '../../../custom-components/custom-autocomplete-editor/custom-autocomplete-editor.component';
import { CustomDatepickerComponent } from '../../../custom-components/custom-datepicker/custom-datepicker.component';
import { CustomDatepickerDateRenderComponent } from '../../../custom-components/custom-datepicker-renders/custom-datepicker-date-render.component';
import * as FilterFunctions from '../../../@core/utils/filter-functions/customFilterFunctions';
import { CustomAutocompleterRenderComponent } from '../../../custom-components/custom-autocompleter-render/custom-autocompleter-render.component';



@Component({
  selector: 'ngx-project-table',
  templateUrl: './project-table.component.html',
  styleUrls: ['./project-table.component.scss'],
})

export class ProjectTableComponent implements OnInit {

  constructor(private projectService: ProjectService, private customerService: CustomerService) {
  }

  source: LocalDataSource = new LocalDataSource();
  customers: Customer[];

  settings = {
    add: {
      addButtonContent: '<i class="nb-plus"></i>',
      createButtonContent: '<i class="nb-checkmark"></i>',
      cancelButtonContent: '<i class="nb-close"></i>',
      confirmCreate: true,
    },
    edit: {
      editButtonContent: '<i class="nb-edit"></i>',
      saveButtonContent: '<i class="nb-checkmark"></i>',
      cancelButtonContent: '<i class="nb-close"></i>',
      confirmSave: true,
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
      customer: {
        title: 'Customer name',
        type: 'custom',
        renderComponent: CustomAutocompleterRenderComponent,
        editor: {
          type: 'custom',
          component: AutoCompleterEditorComponent,
          config: {
                completer: {
                  data: [],
                  searchFields: 'title',
                  titleField: 'title',
                  pause: 300,
                  placeholder: 'Customer name',
                },
          },
        },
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
      agreementType: {
        title: 'Agreement type',
      },
      agreementDate: {
        title: 'Agreement date',
        type: 'custom',
        sort: true,
        sortDirection: 'desc',
        renderComponent: CustomDatepickerDateRenderComponent,
        filterFunction: FilterFunctions.DateFilterFunction,
        editor: {
          type: 'custom',
          component: CustomDatepickerComponent,
        },
      },
      paidInDays: {
        title: 'Payment Period',
        width: '25px',
      },
      requiresInvoices: {
        title: 'Requires invoices',
        type: 'custom',
        width: '25px',
        renderComponent: ViewCheckBoxComponent,
        editor: {
          type: 'custom',
          component: EditCheckBoxComponent,
        },
      },
      requiresTimesheets: {
        title: 'Requires timesheets',
        type: 'custom',
        width: '25px',
        renderComponent: ViewCheckBoxComponent,
        editor: {
          type: 'custom',
          component: EditCheckBoxComponent,
        },
      },
    },
  };

  ngOnInit(): void {
    this.getCustomersDataAndArrange();
    this.refreshTable(this.source);
  }

  onDeleteConfirm($event): void {
    if (window.confirm('Are you sure you want to delete?')) {
      this.projectService.removeProjectById($event.data.id).subscribe(() =>
        this.refreshTable(this.source),
      );
    }
  }

  onCreateConfirm($event): void {
    this.projectService.addProject(this.getProjectDataFromEvent($event)).subscribe(() => {
      this.refreshTable(this.source);
      $event.confirm.resolve();
    },
    );
  }

  onSaveConfirm($event: any): void {
    this.projectService.updateProject(this.getProjectDataFromEvent($event)).subscribe(() =>
      this.refreshTable(this.source));
  }

  private refreshTable(source: LocalDataSource) {
    this.projectService.getData().subscribe((data) => {
      const projects = [];
      data.forEach((project: ProjectInfo) => {
        projects.push({
          id: project.id,
          customer: {value: project.customerId, title: project.customerName},
          agreementType: project.agreementType,
          agreementDate: project.agreementDate,
          paidInDays: project.paidInDays,
          requiresInvoices: project.requiresInvoices,
          requiresTimesheets: project.requiresTimesheets,
        });
      });
      source.load(projects);
    });
  }

  private getCustomersDataAndArrange() {
    this.customerService.getAllCustomers().subscribe(
      data => {
        this.customers = data;
        const customersForCompleter = new Array<ValueTitleData>();
        data.forEach(customer => {
          customersForCompleter.push(
            {value: customer.id, title: customer.customerName});
        });
      this.settings.columns.customer.filter.config.list = customersForCompleter;
      this.settings.columns.customer.editor.config.completer.data = customersForCompleter;
      this.settings = Object.assign({}, this.settings);
      },
    );
  }

  private getProjectDataFromEvent($event): Project {                                
    const newProjectData: Project = {
      'id': $event.newData.id || 0,
      'customerID' : $event.newData.customer.value,
      'agreementType' : $event.newData.agreementType,
      'agreementDate' : $event.newData.agreementDate,
      'paidInDays' : Number($event.newData.paidInDays),
      'requiresInvoices' : $event.newData.requiresInvoices,
      'requiresTimesheets' : $event.newData.requiresTimesheets,
    };
    return newProjectData;
  }
}
