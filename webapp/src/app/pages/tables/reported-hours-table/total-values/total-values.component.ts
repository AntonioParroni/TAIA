import { Component, Input, OnChanges, OnDestroy, OnInit } from '@angular/core';

@Component({
  selector: 'ngx-total-values',
  templateUrl: './total-values.component.html',
  styleUrls: ['./total-values.component.scss']
})
export class TotalValuesComponent implements OnChanges{

  @Input() data: any;
  infoData: any[];

  constructor() {}


  ngOnChanges(){
    this.infoData = this.getData(this.data);
  }



  getData(data): any {
    return [{
      title: 'Hours',
      value: data.totalHours ? data.totalHours : 0,
    },
    {
      title: 'People',
      value: data.totalPeople ? data.totalPeople : 0,
    },
    {
      title: 'Projects',
      value: data.totalProjects ? data.totalProjects : 0,
    }];
  }


}
