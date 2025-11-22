import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { LocalDataSource } from 'ng2-smart-table';
import { Country } from '../../../@core/models/country.interface';
import { ValueTitleData } from '../../../@core/models/value-title-data.interface';
import { CountryService } from '../../../@core/services/countries.service';
import { CustomerService } from '../../../@core/services/customer.service';
import { AutoCompleterEditorComponent } from '../../../custom-components/custom-autocomplete-editor/custom-autocomplete-editor.component';
import { CustomAutocompleterRenderComponent } from '../../../custom-components/custom-autocompleter-render/custom-autocompleter-render.component';
import * as FilterFunctions from '../../../@core/utils/filter-functions/customFilterFunctions';

@Component({
  selector: 'ngx-customers-table',
  templateUrl: './customers-table.component.html',
  styleUrls: ['./customers-table.component.scss'],
})
export class CustomersTableComponent implements OnInit {

  constructor(private customerService: CustomerService, private countryService: CountryService) { }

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
        type: 'number',
        editable: false,
        addable: false,
        hide: true,
      },
      customerName: {
        title: 'Customer name',
      },
      address: {
        title: 'Address',
      },
      phone: {
        title: 'Phone',
      },
      bankName: {
        title: 'Bank name',
      },
      bankAddress1: {
        title: 'Bank address 1',
      },
      bankAddress2: {
        title: 'Bank address 2',
      },
      swift: {
        title: 'SWIFT',
      },
      currency: {
        title: 'Currrency',
      },
      country: {
        title: 'Country',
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
      }  
    },
  };

  source: LocalDataSource = new LocalDataSource();

  ngOnInit(): void {
    this.getCountriesDataAndArrange();
    this.refreshTable(this.source);
  }

  private refreshTable(source: LocalDataSource) {
    this.customerService.getAllCustomers().subscribe((data) =>{
      const dataForTable = [];
      data.forEach((customer) => {
        dataForTable.push({
          id: customer.id,
          customerName: customer.customerName,
          address: customer.address,
          phone: customer.phone,
          bankName: customer.bankName,
          bankAddress1: customer.bankAddress1,
          bankAddress2: customer.bankAddress2,
          swift: customer.swift,
          currency: customer.currency,
          country: {value: customer.countryID, title: customer.country}
        });
      });
      
      source.load(dataForTable) 
    });
  }

  private getCountriesDataAndArrange() {
    this.countryService.getAllCountries().subscribe(
      data => {
        const countriesForCompleter: ValueTitleData[] = [];
        data.forEach( (country : Country) => {
          countriesForCompleter.push({
              value: country.id, 
              title: country.country
          });
      });
      this.settings.columns.country.filter.config.list = countriesForCompleter;
      this.settings.columns.country.editor.config.completer.data = countriesForCompleter;
      this.settings = Object.assign({}, this.settings);
      },
    );
  }

  onDeleteConfirm($event): void { // HTTP DELETE
    if (window.confirm('Are you sure you want to delete?')) {
      this.customerService.removeById($event.data.id).subscribe(() => {
        this.refreshTable(this.source);
      });
      $event.confirm.resolve();
    } else {
      $event.confirm.reject();
    }
  }

  onCreateConfirm($event): void { // HTTP POST
    this.customerService.add(this.createCustomer($event.newData)).subscribe(
      complete => {
        this.refreshTable(this.source);
        $event.confirm.resolve();
      },
    );
  }

  onSaveConfirm($event: any): void { // HTTP PUT
    this.customerService.update(this.createCustomer($event.newData)).subscribe(() => {
      this.refreshTable(this.source);
    });
  }

  private createCustomer(data: any){
    const customer = {
      id: data.id,
      customerName: data.customerName,
      address: data.address,
      phone: data.phone,
      bankName: data.bankName,
      bankAddress1: data.bankAddress1,
      bankAddress2: data.bankAddress2,
      swift: data.swift,
      currency: data.currency,
      countryID: data.country.value
    }

    return customer;
  }

}
