import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NbCardModule, NbDatepickerModule, NbCheckboxModule } from '@nebular/theme';
import { CustomDatepickerDateRenderComponent } from './custom-datepicker-renders/custom-datepicker-date-render.component';
import { CustomDatepickerDateTimeRenderComponent } from './custom-datepicker-renders/custom-datepicker-datetime-render.component';
import { CustomDatepickerComponent } from './custom-datepicker/custom-datepicker.component';
import { ViewCheckBoxComponent } from './custom-checkbox-render/custom-checkbox-render.component';
import { EditCheckBoxComponent } from './custom-checkbox-editor/custom-checkbox-editor.component';
import { AutoCompleterEditorComponent } from './custom-autocomplete-editor/custom-autocomplete-editor.component';
import { Ng2CompleterModule } from 'ng2-completer';
import { NbEvaIconsModule } from '@nebular/eva-icons';
import { NgxMultiselectModule } from '@ngx-lib/multiselect';
import { CustomMultiselectEditorComponent } from './custom-multiselect-editor/custom-multiselect-editor.component';
import { CustomMultiselectRenderComponent } from './custom-multiselect-render/custom-multiselect-render.component';
import { CustomAutocompleterRenderComponent } from './custom-autocompleter-render/custom-autocompleter-render.component';



@NgModule({
  imports: [
    FormsModule,
    NbDatepickerModule,
    NbCardModule,
    NbCheckboxModule,
    Ng2CompleterModule,
    ReactiveFormsModule,
    NbEvaIconsModule,
    CommonModule,
    NgxMultiselectModule
  ],
  declarations: [
    CustomDatepickerComponent,
    CustomDatepickerDateRenderComponent,
    CustomDatepickerDateTimeRenderComponent,
    ViewCheckBoxComponent,
    EditCheckBoxComponent,
    AutoCompleterEditorComponent,
    CustomAutocompleterRenderComponent,
    CustomMultiselectEditorComponent,
    CustomMultiselectRenderComponent,
  ],
  entryComponents: [
    CustomDatepickerComponent,
    CustomDatepickerDateRenderComponent,
    CustomDatepickerDateTimeRenderComponent,
    ViewCheckBoxComponent,
    EditCheckBoxComponent,
    AutoCompleterEditorComponent,
    CustomAutocompleterRenderComponent,
    CustomMultiselectEditorComponent,
    CustomMultiselectRenderComponent,
  ],
})

export class CustomComponentsModule {}