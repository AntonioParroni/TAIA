import { CompleterService } from 'ng2-completer';
import { DefaultEditor } from 'ng2-smart-table';
import { OnInit } from '@angular/core';
import { Component } from '@angular/core';


@Component({
  selector: 'ngx-autocompleter-editor',
  templateUrl: './custom-autocomplete-editor.component.html',
  styleUrls: ['./custom-autocomplete-editor.component.scss']
})

  export class AutoCompleterEditorComponent extends DefaultEditor implements OnInit {
    completerStr: string = '';
    isError = false;
    public completerConfig: any;
    constructor(private completerService: CompleterService) {
      super();
    }
    ngOnInit() {
      if (this.cell.getColumn().editor) {
        this.completerConfig = this.cell.getColumn().getConfig().completer;
        this.completerConfig.dataService = this.completerService.local(this.completerConfig.data, this.completerConfig.searchFields, this.completerConfig.titleField);

        this.completerStr = this.cell.getValue().title;
        if (this.cell.getValue().value) {
          const newValueData = this.completerConfig.data.find((searchData) => searchData.value === this.cell.getValue().value);
          this.cell.newValue = newValueData;
        }
      }
    }
    onEditedCompleter(event: { title: '', originalObject: any }): boolean {
      this.cell.newValue = event?.originalObject;
      return false;
    }
    onEditedTyped(event: any): boolean {
      if (this.completerStr === '') {
        this.cell.newValue = null;
        this.isError = true;
      }
      return false;
    }
  }
