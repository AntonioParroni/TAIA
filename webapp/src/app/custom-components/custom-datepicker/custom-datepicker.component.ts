import { DatePipe, formatDate } from '@angular/common';
import { Component, Input, OnChanges, OnInit, SimpleChanges } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { DefaultEditor } from 'ng2-smart-table';

@Component({
  selector: 'ngx-custom-datepicker',
  templateUrl: './custom-datepicker.component.html',
  styleUrls: ['./custom-datepicker.component.scss']
})
export class CustomDatepickerComponent extends DefaultEditor implements OnInit {

  constructor(){
    super();
  }

  form: FormGroup = new FormGroup({
    timePicker: new FormControl(),
  });

  ngOnInit(): void {
    if(this.cell.getValue()){
      this.form.controls["timePicker"].setValue(new Date (this.cell.getValue()));
    }
    else{
      this.form.controls["timePicker"].setValue(new Date(new Date().getFullYear(), new Date().getMonth(), new Date().getDate()));
    }
  }

  date: Date;

  onChange(e){
    if(this.form.value) {
      let date: Date = new Date(this.form.get('timePicker').value);
      this.cell.setValue(new Date(Date.UTC(date.getFullYear(), date.getMonth(), date.getDate())));
    }
  }
}
