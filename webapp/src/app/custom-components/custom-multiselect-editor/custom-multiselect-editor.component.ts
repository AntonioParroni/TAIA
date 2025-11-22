import { Component, OnInit } from '@angular/core';
import { DefaultEditor } from 'ng2-smart-table';
import { CustomMultiselectData } from '../../@core/models/custom-multiselect-data.interface';
import { CustomMultiselectService } from '../../@core/services/custom-multiselect.service';

@Component({
  selector: 'ngx-custom-multiselect-editor',
  templateUrl: './custom-multiselect-editor.component.html',
  styleUrls: ['./custom-multiselect-editor.component.scss']
})
export class CustomMultiselectEditorComponent extends DefaultEditor implements OnInit {

  constructor(private customMultiselectService: CustomMultiselectService) {
    super();
  }

  dataCollection;
  selectedValue;

  ngOnInit(): void {
    this.customMultiselectService.getData().subscribe(res => {
      this.dataCollection = res
    })
    
    this.selectedValue = this.cell.getValue();
  }

  onEditedCompleter($event){
    let newValues: CustomMultiselectData [] = [];
    this.selectedValue.forEach(item => {
        let data: CustomMultiselectData = {
          id: item.id,
          name: item.name
        }
        newValues.push(data);
    });
    this.cell.newValue = newValues;
  }
}
