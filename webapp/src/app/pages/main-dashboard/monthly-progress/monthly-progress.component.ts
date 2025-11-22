import { Component, OnDestroy } from '@angular/core';
import { takeWhile } from 'rxjs/operators';
import { MonthlyProgressModel } from '../../../@core/models/dashboard-models/monthly-progress-model';
import { DashboardService } from '../../../@core/services/dashboard.service';

@Component({
  selector: 'ngx-monthly-progress',
  templateUrl: './monthly-progress.component.html',
  styleUrls: ['./monthly-progress.component.scss'],
})
export class MonthlyProgressComponent implements OnDestroy {

  private alive = true;
  month: string;
  year: number;

  progressInfoData: any[];

  constructor(private dashboardProgress: DashboardService) {
    this.dashboardProgress.getProgressInfo()
        .pipe(takeWhile(() => this.alive))
        .subscribe((data: MonthlyProgressModel) => {
            this.progressInfoData = this.getData(data);
        });

    const dateMonthBefore = new Date(Date.now());
    dateMonthBefore.setMonth(dateMonthBefore.getMonth() - 1);
    this.month = dateMonthBefore.toLocaleDateString('en-us', { month: 'long' });
    this.year = new Date(Date.now()).getFullYear();
  }


  getData(data: MonthlyProgressModel) {
    return [{
      title: 'Hours',
      value: data.totalHoursCurrentMonth,
      activeProgress: data.hoursProgress,
      description: data.hoursProgress >= 0 ? `Better than month before (${data.hoursProgress}%)` : `Worse than month before (${data.hoursProgress}%)`,
    },
    {
      title: 'People',
      value: data.totalPeopleCurrentMonth,
      activeProgress: data.peopleProgress,
      description: data.peopleProgress >= 0 ? `Better than month before (${data.peopleProgress}%)` : `Worse than month before (${data.peopleProgress}%)`,
    },
    {
      title: 'Projects',
      value: data.totalProjectsCurrentMonth,
      activeProgress: data.projectsProgress,
      description: data.projectsProgress >= 0 ? `Better than month before (${data.projectsProgress}%)` : `Worse than month before (${data.projectsProgress}%)`,
    }];
  }

  ngOnDestroy() {
    this.alive = true;
  }

}
