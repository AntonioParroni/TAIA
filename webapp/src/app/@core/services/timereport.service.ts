import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { TimeReport } from '../models/timereport.interface';
import {HttpClientUploadService} from '@wkoza/ngx-upload';
import { NbToastrService } from '@nebular/theme';
import { ApiService } from './api.service';

@Injectable({
    providedIn: 'root',
})

export class TimeReportService {

  apiUrl: string = `${environment.TaiaApiUrl}/TimeReports`;

  constructor(private apiService: ApiService, private uploader: HttpClientUploadService,
              private toasterService: NbToastrService) { }

  getData(): Observable<TimeReport[]> {
    return this.apiService.get<TimeReport[]>(this.apiUrl);
  }

  removeTimeReportById(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${id}`);
  }

  uploadFilesFromUploader(): void {
    this.uploader.uploadAll({method: 'POST', url: this.apiUrl});
    this.uploader.onError$.subscribe(error => {
      this.toasterService.danger(error.body.resultMessage, 'Error');
    });
    this.uploader.onSuccess$.subscribe(() => this.uploader.queue.length = 0);
  }

  getUploader(): HttpClientUploadService {
    return this.uploader;
  }
}



