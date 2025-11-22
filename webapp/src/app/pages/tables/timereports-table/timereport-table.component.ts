import { Component, OnInit } from '@angular/core';
import { FileItem } from '@wkoza/ngx-upload';
import { LocalDataSource } from 'ng2-smart-table';
import { Observable, of } from 'rxjs';
import { TimeReportService } from '../../../@core/services/timereport.service';
import { CustomDatepickerDateTimeRenderComponent } from '../../../custom-components/custom-datepicker-renders/custom-datepicker-datetime-render.component';
import * as FilterFunctions from '../../../@core/utils/filter-functions/customFilterFunctions';

@Component({
  selector: 'ngx-timereport-table',
  templateUrl: './timereport-table.component.html',
  styleUrls: ['./timereport-table.component.scss'],
})

export class TimeReportTableComponent implements OnInit {

  settings = {
    actions: {
      add: false,
      edit: false,
    },
    delete: {
      deleteButtonContent: '<i class="nb-trash"></i>',
      confirmDelete: true,
    },
    columns: {
      timeReportID: {
        title: 'ID',
        editable: false,
        hide: true,
      },
      fileName: {
        title: 'File Name',
      },
      formatType: {
        title: 'Format Type',
      },
      uploadDate: {
        title: 'Uploaded Date',
        type: 'custom',
        sort: true,
        sortDirection: 'desc',
        renderComponent: CustomDatepickerDateTimeRenderComponent,
        filterFunction: FilterFunctions.DateTimeFilterFunction
      },
      uploadedBy: {
        title: 'Uploaded By',
      },
    },
  };

  files: Observable<FileItem []>;
  source: LocalDataSource = new LocalDataSource();

  constructor(private service: TimeReportService) { }

  ngOnInit(): void {
    this.refreshTable(this.source);
    this.service.getUploader().onSuccess$.subscribe(
      (data: any) => {
        this.refreshTable(this.source);
      },
    );
  }
  uploadFiles() {
    this.service.uploadFilesFromUploader();
  }

  onDeleteConfirm($event): void { // HTTP DELETE
    if (window.confirm('Are you sure you want to delete?')) {
      this.service.removeTimeReportById($event.data.timeReportID).subscribe(() =>
      this.refreshTable(this.source),
      $event.confirm.resolve($event.data));
    } else {
      $event.confirm.reject();
    }
  }

  selectFiles() {
    this.service.getUploader().queue.length = 0;
    this.service.getUploader().onAddToQueue$.subscribe(() => {
      this.service.getUploader().queue.length = 1;
      this.files = of(this.service.getUploader().queue);
    });
  }

  private refreshTable(source: LocalDataSource) {
      this.service.getData().subscribe((data) => {
        source.load(data);
    });
    }
}
