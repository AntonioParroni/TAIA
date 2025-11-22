import { Component, OnInit } from '@angular/core';
import { constants } from 'buffer';
import { LocalDataSource } from 'ng2-smart-table';
import { CustomMultiselectData } from '../../../@core/models/custom-multiselect-data.interface';
import { PersonAndProject } from '../../../@core/models/personAndProject.interface';
import { Position } from '../../../@core/models/position.interface';
import { PersonInfo } from '../../../@core/models/ui-models/person-info';
import { ProjectInfo } from '../../../@core/models/ui-models/project-info';
import { ValueTitleData } from '../../../@core/models/value-title-data.interface';
import { CustomMultiselectService } from '../../../@core/services/custom-multiselect.service';
import { PersonService } from '../../../@core/services/person.service';
import { PositionService } from '../../../@core/services/position.service';
import { ProjectService } from '../../../@core/services/project.service';
import { AutoCompleterEditorComponent } from '../../../custom-components/custom-autocomplete-editor/custom-autocomplete-editor.component';
import { CustomMultiselectEditorComponent } from '../../../custom-components/custom-multiselect-editor/custom-multiselect-editor.component';
import { CustomMultiselectRenderComponent } from '../../../custom-components/custom-multiselect-render/custom-multiselect-render.component';
import * as FilterFunctions from '../../../@core/utils/filter-functions/customFilterFunctions';
import { CustomAutocompleterRenderComponent } from '../../../custom-components/custom-autocompleter-render/custom-autocompleter-render.component';
import { Person } from '../../../@core/models/person.interface';

@Component({
  selector: 'ngx-people-table',
  templateUrl: './people-table.component.html',
  styleUrls: ['./people-table.component.scss']
})
export class PeopleTableComponent implements OnInit {

  constructor(private personService: PersonService,
              private customMultiselectService: CustomMultiselectService,
              private projectService: ProjectService,
              private positionService: PositionService) { }
  projects: ProjectInfo[] = [];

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
        editable: false,
        addable: false,
        hide: true,
      },
      personName: {
        title: 'Person name',
      },
      position: {
        title: 'Position name',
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
      },
      projects: {
        title: 'Project',
        type: 'custom',
        renderComponent: CustomMultiselectRenderComponent,
        editor: {
          type: 'custom',
          component: CustomMultiselectEditorComponent,
        },
        filter: {
          type: 'list',
          config: {
            selectText: 'All',
            list: [],
          },
        },
        filterFunction: FilterFunctions.PeopleTableFilterFunction,
      }
    },
  };

  source: LocalDataSource = new LocalDataSource();

  ngOnInit(): void {
    this.getDataForMultiSelect();
    this.getPositionsDataAndArrange();
    this.refreshTable(this.source);
  }

  private refreshTable(source: LocalDataSource) {
    this.personService.getAllPeople().subscribe((data) => {
        source.load(this.getDataForTable(data));
    });
  }

  private getDataForMultiSelect(){
    this.projectService.getData().subscribe(res => {
      this.projects = res;
      const multiselectData: CustomMultiselectData [] = [];
      res.forEach((item: ProjectInfo) => {
        const selectItem: CustomMultiselectData = {
          id: item.id,
          name: item.agreementType
        }
        multiselectData.push(selectItem);
      })
      this.customMultiselectService.setData(multiselectData)
    })
  }

  private getDataForTable(data: PersonInfo[]): any []{
    const outputDate: any [] = [];
    //map data for table
    data.forEach((item: PersonInfo) => {
      const projectsValue: CustomMultiselectData[] = [];
      item.projects.forEach(project => {
        const projectValue: CustomMultiselectData = {
          id: project.id,
          name: project.agreementType
        }
        projectsValue.push(projectValue);
      });
    
      const value = {
        id: item.id,
        personName: item.personName,
        position: {value: item.positionID, title: item.positionName},
        projects: projectsValue
      }
      outputDate.push(value);
    })
    //get data for filter
    const projectsForFilter: ValueTitleData[] = [];
    this.projects.forEach((project:ProjectInfo) => {
      projectsForFilter.push({
        value: project.agreementType,
        title: project.agreementType
      })
    })
    this.settings.columns.projects.filter.config.list = projectsForFilter;
    this.settings = Object.assign({}, this.settings);

    return outputDate;
  }

  private getPositionsDataAndArrange() {
    this.positionService.getAllPositions().subscribe(
      data => {
        const positionsForCompleter: ValueTitleData[] = [];
      data.forEach( (position : Position) => {
        positionsForCompleter.push(
          {value: position.id, title: position.positionName});
      });
      this.settings.columns.position.filter.config.list = positionsForCompleter;
      this.settings.columns.position.editor.config.completer.data = positionsForCompleter;
      this.settings = Object.assign({}, this.settings);
      },
    );
  }


  onDeleteConfirm($event): void { // HTTP DELETE
    if (window.confirm('Are you sure you want to delete?')) {
      this.personService.removeById($event.data.id).subscribe(() => {
        this.refreshTable(this.source);
      });
      $event.confirm.resolve();
    } else {
      $event.confirm.reject();
    }
  }

  onCreateConfirm($event): void { // HTTP POST
    const newPersonData = this.createPerson($event.newData);
    this.personService.add(newPersonData).subscribe(data => {
      $event.newData.id = data;
      this.personService.updatePersonProjects(data, this.createPersonAndProject($event.newData))
        .subscribe(() => {
          this.refreshTable(this.source);
          $event.confirm.resolve();
        })
      },
    );
  }

  onSaveConfirm($event): void { // HTTP PUT
    const newPersonData = this.createPerson($event.newData);
    this.personService.update(newPersonData).subscribe(() => {
      this.personService.updatePersonProjects($event.newData.id ,this.createPersonAndProject($event.newData))
          .subscribe(() => {
            this.refreshTable(this.source)
      })
    });
  }

  private createPerson(data): Person{
    const person = {
      'id': data.id || 0,
      'personName': data.personName,
      'positionID' : data.position.value
    };

    return person;
  }

  private createPersonAndProject(data): PersonAndProject[]{
    const personsAndProjects: PersonAndProject[] = [];
    data.projects.forEach((project: CustomMultiselectData) => {
      if(project.id != 0){
        const personAndProject: PersonAndProject = {
          id: 0,
          personID: data.id,
          projectID: project.id,
        }
        personsAndProjects.push(personAndProject);
      }
    });

    return personsAndProjects;
  }

}
