import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Project } from '../models/project.interface';
import { ApiService } from './api.service';
import { ProjectInfo } from '../models/ui-models/project-info';

@Injectable({
    providedIn: 'root',
})

export class ProjectService {

  apiUrl: string = `${environment.TaiaApiUrl}/Projects`;
  constructor(private _apiService: ApiService) {}

  getData(): Observable<ProjectInfo[]> {
    return this._apiService.get<ProjectInfo[]>(`${this.apiUrl}/GetAllData`);
  }
  removeProjectById(id: number): Observable<void> {
    return this._apiService.delete<void>(`${this.apiUrl}/${id}`);
  }
  addProject(newProject: Project): Observable<void> {
    return this._apiService.post<void>(this.apiUrl, newProject);
  }
  updateProject(updatedProject: Project): Observable<void> {
      return this._apiService.put<void>(`${this.apiUrl}/${updatedProject.id}`, updatedProject);
  }
}
