import { Component, OnInit } from '@angular/core';
import * as _ from 'lodash';
import { LocalDataSource } from 'ng2-smart-table';
import { ReportedHoursService } from '../../../@core/services/reported-hours.service';
import { CustomDatepickerDateRenderComponent } from '../../../custom-components/custom-datepicker-renders/custom-datepicker-date-render.component';
import * as FilterFunctions from '../../../@core/utils/filter-functions/customFilterFunctions';
import { FormControl, FormGroup } from '@angular/forms';

@Component({
  selector: 'ngx-reported-hours-table',
  templateUrl: './reported-hours-table.component.html',
  styleUrls: ['./reported-hours-table.component.scss']
})
export class ReportedHoursTableComponent implements OnInit {

  constructor(private reportedHoursService: ReportedHoursService) {}
  form: FormGroup = new FormGroup({
    startDate: new FormControl(new Date(new Date().getFullYear(), new Date().getMonth() - 1, 1)),
    endDate: new FormControl(new Date(new Date().getFullYear(), new Date().getMonth(), 0)),
  });

  ngOnInit(): void {

    this.source.onChanged().subscribe(async (change)=> {
      if (change.action === 'filter') {
        this.countStatistic();
      }
    });

    this.refreshTable(this.source);
  }

  totalValues = {
    totalPeople : 0,
    totalHours : 0,
    totalProjects : 0,
  }

  settings = {
    actions: false,
    columns: {
      id: {
        title: 'id',
        editable: false,
        addable: false,
        hide: true,
      },
      customer: {
        title: 'Customer',
        sort: true,
        sortDirection: 'asc',
      },
      agreementType: {
        title: 'AgreementType',
      },
      timeReport: {
        title: 'TimeReport',
      },
      person: {
        title: "Person",
      },
      hours: {
        title: 'Hours',
      },
      date: {
        title: 'Date',
        type: 'custom',
        renderComponent: CustomDatepickerDateRenderComponent,
        filterFunction: FilterFunctions.DateFilterFunction      
      },
    },
  };

  source: LocalDataSource = new LocalDataSource();

  private refreshTable(source: LocalDataSource) {

    const dates = this.getDateForFilter();
    this.reportedHoursService.getAllReportedHours(dates.start, dates.end).subscribe((data) => {
      this.source.load(data) 
      this.countStatistic();
     });
  }

  private async countStatistic(){
    const filteredData = await this.source.getFilteredAndSorted();

    const newValues = filteredData.reduce((res, val) => {
     if(!res.totalPeople.includes(val.person)) res.totalPeople.push(val.person);
     if(!res.totalProjects.includes(val.agreementType)) res.totalProjects.push(val.agreementType);
     res.totalHours += val.hours;
     return res;
    }, {totalPeople:[], totalHours: 0, totalProjects: []});

    this.totalValues = {
     totalPeople : newValues.totalPeople.length,
     totalHours :  newValues.totalHours,
     totalProjects : newValues.totalProjects.length,
    }
  }

  filterForDate(){
    const dates = this.getDateForFilter();
    this.reportedHoursService.getAllReportedHours(dates.start, dates.end)
                             .subscribe((data) => {
      this.source.load(data) 
      this.countStatistic();
     });

  }
  
  private getDateForFilter(){
    let start;
    let end;

    if(this.form.controls["startDate"].value){
      const startDate = new Date (this.form.controls["startDate"].value);
      start = `${startDate.getFullYear()}-${startDate.getMonth() + 1}-${startDate.getDate()}`;
    }
    else{
      start = null;
    }

    if(this.form.controls["endDate"].value){
      const endDate = new Date (this.form.controls["endDate"].value);
      end = `${endDate.getFullYear()}-${endDate.getMonth() + 1}-${endDate.getDate()}`;
    }
    else{
      end = null;
    }

    return {start, end};
  }
}
