import { Component, Input, OnInit } from '@angular/core';
import { ViewCell } from 'ng2-smart-table';

@Component({
  selector: 'ngx-custom-autocompleter-render',
  templateUrl: './custom-autocompleter-render.component.html',
  styleUrls: []
})
export class CustomAutocompleterRenderComponent implements ViewCell, OnInit {

  constructor() {}
  @Input() value: any;
  @Input() rowData: any;

  ngOnInit(): void {
  }

}
