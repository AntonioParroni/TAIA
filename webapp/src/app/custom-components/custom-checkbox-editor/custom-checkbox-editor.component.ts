import { Component, OnInit, } from '@angular/core';
import { DefaultEditor } from 'ng2-smart-table';


@Component({
  selector: 'ngx-edit-table-boolean-checkbox',
  templateUrl: './custom-checkbox-editor.component.html',
  styleUrls: ['./custom-checkbox-editor.component.scss']
})

export class EditCheckBoxComponent extends DefaultEditor implements OnInit {
  
  inputValue: boolean;
  checkboxType: boolean;

  constructor() {
    super();
  }

  ngOnInit(): void {
    this.inputValue = false;
    if (this.cell.getValue()) { 
      this.inputValue = true;
    } 
    this.checkboxType = this.inputValue;
    this.cell.newValue = this.inputValue;
  }

  toggle(event: any) {
    this.checkboxType = !this.checkboxType;
    this.cell.newValue = !this.inputValue;
  }
}

