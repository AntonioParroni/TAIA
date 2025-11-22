import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Person } from '../models/person.interface';
import { PersonAndProject } from '../models/personAndProject.interface';
import { PersonInfo } from '../models/ui-models/person-info';
import { ApiService } from './api.service';

@Injectable({
  providedIn: 'root'
})
export class PersonService {

  apiUrl: string = `${environment.TaiaApiUrl}/People`;
  constructor(private apiService: ApiService) { }

  getAllPeople(): Observable<PersonInfo[]> {
    return this.apiService.get<PersonInfo[]>(`${this.apiUrl}/GetAllData`);
  }

  removeById(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${id}`);
  }

  add(person: Person): Observable<number> {
    person.id = 0;
    return this.apiService.post(`${this.apiUrl}`, person);
  }

  update(person: Person): Observable<void> {
    return this.apiService.put(`${this.apiUrl}/${person.id}`, person);
  }
  
  updatePersonProjects(id: number, personAndProject: PersonAndProject[]): Observable<void> {
    return this.apiService.put(`${this.apiUrl}/ManagePersonProjects/${id}`, personAndProject);
  }
}
