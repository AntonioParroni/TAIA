import { Component, OnInit } from '@angular/core';
import { LocalDataSource } from 'ng2-smart-table';
import { CustomerRateCard } from '../../../@core/models/customer-rate-card.interface';
import { Customer } from '../../../@core/models/customer.interface';
import { Position } from '../../../@core/models/position.interface';
import { ProjectInfo } from '../../../@core/models/ui-models/project-info';
import { ValueTitleData } from '../../../@core/models/value-title-data.interface';
import { CustomerRateCardService } from '../../../@core/services/customer-rate-card.service';
import { CustomerService } from '../../../@core/services/customer.service';
import { PositionService } from '../../../@core/services/position.service';
import { ProjectService } from '../../../@core/services/project.service';
import { AutoCompleterEditorComponent } from '../../../custom-components/custom-autocomplete-editor/custom-autocomplete-editor.component';
import { CustomDatepickerDateRenderComponent } from '../../../custom-components/custom-datepicker-renders/custom-datepicker-date-render.component';
import { CustomDatepickerComponent } from '../../../custom-components/custom-datepicker/custom-datepicker.component';
import * as FilterFunctions from '../../../@core/utils/filter-functions/customFilterFunctions';
import { CustomAutocompleterRenderComponent } from '../../../custom-components/custom-autocompleter-render/custom-autocompleter-render.component';

@Component({
  selector: 'ngx-customer-rate-cards-table',
  templateUrl: './customer-rate-cards-table.component.html',
  styleUrls: ['./customer-rate-cards-table.component.scss'],
})
export class CustomerRateCardsTableComponent implements OnInit {

  constructor(private customerRateCardsService: CustomerRateCardService,
              private projectService: ProjectService,
              private positionService: PositionService,
              private customerService: CustomerService) { }

  projects: ProjectInfo[];
  positions: Position[];
  customers: Customer[];
  source: LocalDataSource = new LocalDataSource();

  ngOnInit(): void {
    this.arrangeTableServiceData();
    this.refreshTable(this.source);
  }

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
        editable: false,
        addable: false,
        hide: true,
      },
      customerName: {
        title: 'Customer name',
        editable: false,
        addable: false,
        filter: {
          type: 'list',
          config: {
            selectText: 'All',
            list: [],
          },
        },
        filterFunction: FilterFunctions.CommonFilterFunction,
      },
      project: {
        title: 'Agreement type',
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
                  placeholder: 'Agreement type',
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
      position: {
        title: 'Position name',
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
                  placeholder: 'Position name',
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
      rate: {
        title: 'Rate',
        width: '5%',
      },
      currency: {
        title: 'Currency',
        editable: false,
        addable: false,
        width: '5%',
      },
      signoffDate: {
        title: 'Sign off date',
        type: 'custom',
        sort: true,
        sortDirection: 'desc',
        width: '10%',
        renderComponent: CustomDatepickerDateRenderComponent,
        filterFunction: FilterFunctions.DateFilterFunction,
        editor: {
          type: 'custom',
          component: CustomDatepickerComponent,
        },
      }
    },
  };

  onDeleteConfirm($event): void {
    if (window.confirm('Are you sure you want to delete?')) {
      this.customerRateCardsService.removeById($event.data.id).subscribe(() => {
        this.refreshTable(this.source);
      });
      $event.confirm.resolve();
    } else {
      $event.confirm.reject();
    }
  }

  onCreateConfirm($event): void {
    this.customerRateCardsService.add(this.parseCustomerRateCardData($event)).subscribe(
      complete => {
        this.refreshTable(this.source);
        $event.confirm.resolve();
      },
    );
  }

  onSaveConfirm($event: any): void {
    this.customerRateCardsService.update(this.parseCustomerRateCardData($event)).subscribe(() => {
      this.refreshTable(this.source);
    });
  }

  private refreshTable(source: LocalDataSource) {
    this.customerRateCardsService.getAllCustomersRateCards().subscribe((data) => {
      const dataForTable = [];
      data.forEach((customerRateCardInfo) => {
        dataForTable.push({
          id: customerRateCardInfo.id,
          customerName: customerRateCardInfo.customerName,
          project: {value: customerRateCardInfo.projectID, title: customerRateCardInfo.agreementType},
          position: {value: customerRateCardInfo.positionID, title: customerRateCardInfo.positionName},
          rate: customerRateCardInfo.rate,
          currency: customerRateCardInfo.currency,
          signoffDate: customerRateCardInfo.signoffDate
        });
      });
      source.load(dataForTable);
    });
  }

  private arrangeTableServiceData() {
    const positionsComponentData = new Array<ValueTitleData>();
  
    const agreementTypeComponentData = new Array<ValueTitleData>();
    const customerFilterData = new Array<ValueTitleData>();
    this.positionService.getAllPositions().subscribe((data) =>  {
      this.positions = data;
      data.forEach(position => {
        positionsComponentData.push(
            {value: position.id, title: position.positionName});
        this.settings.columns.position.editor.config.completer.data = positionsComponentData;
        this.settings.columns.position.filter.config.list = positionsComponentData;
        this.settings = Object.assign({}, this.settings);
      });
    });
    this.projectService.getData().subscribe((data) =>  {
      this.projects = data;
      data.forEach(project => {
        agreementTypeComponentData.push(
            {value: project.id, title: `${project.agreementType} - ${project.customerName}`});
        this.settings.columns.project.editor.config.completer.data = agreementTypeComponentData;
        this.settings.columns.project.filter.config.list = agreementTypeComponentData;
        this.settings = Object.assign({}, this.settings);
      });
    });
    this.customerService.getAllCustomers().subscribe((data) => {
      this.customers = data;
      data.forEach(customer => {
        customerFilterData.push(
          {value: customer.customerName, title: customer.customerName});
      })
      this.settings.columns.customerName.filter.config.list = customerFilterData;
      this.settings = Object.assign({}, this.settings);
    })
    }

  private parseCustomerRateCardData($event: any) : CustomerRateCard {
      const CustomerRateCardData: CustomerRateCard = {
        'id': $event.newData.id || 0,
        'projectID' : $event.newData.project.value,
        'positionID' : $event.newData.position.value,
        'rate' : Number($event.newData.rate),
        'signoffDate' : $event.newData.signoffDate,
      };
      return CustomerRateCardData;
    }
}
