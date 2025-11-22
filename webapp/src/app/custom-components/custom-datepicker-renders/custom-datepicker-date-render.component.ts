import { Component, Input, OnInit } from '@angular/core';
import { ViewCell } from 'ng2-smart-table';

@Component({
  selector: 'ngx-custom-datepicker-date-render',
  template: `{{value | date : 'dd/MM/yyyy'}}`,
})
export class CustomDatepickerDateRenderComponent implements ViewCell, OnInit {

  @Input() value: string;
  @Input() rowData: any;

  constructor() { }

  ngOnInit(): void {
  }

}
