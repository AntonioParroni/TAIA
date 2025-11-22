import { Component, Input, OnInit } from '@angular/core';
import { ViewCell } from 'ng2-smart-table';

@Component({
  selector: 'ngx-custom-multiselect-render',
  templateUrl: './custom-multiselect-render.component.html',
  styleUrls: []
})
export class CustomMultiselectRenderComponent implements ViewCell, OnInit {

  constructor() { }
  @Input() value: any;
  @Input() rowData: any;

  ngOnInit(): void {
  }

}
