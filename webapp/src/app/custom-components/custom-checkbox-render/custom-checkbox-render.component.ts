import { Component, Input } from '@angular/core';
import { DefaultFilter } from 'ng2-smart-table';


@Component({
  selector: 'ngx-view-table-boolean-checkbox',
  templateUrl: './custom-checkbox-render.component.html',
  styleUrls: ['./custom-checkbox-render.component.scss']
})


export class ViewCheckBoxComponent extends DefaultFilter {

  inputValue: boolean;
  @Input() public set value(v : boolean) {
    if (v === null) {
      this.inputValue = false;
    }
    this.inputValue = v;
  }
  constructor() {
    super();
  }

}
