import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import {ApiService} from './api.service';
import {Observable} from 'rxjs';
import { Position } from '../models/position.interface';

@Injectable({
  providedIn: 'root',
})
export class PositionService {

  apiUrl: string = `${environment.TaiaApiUrl}/Positions`;
  constructor(private apiService: ApiService) { }

  getAllPositions(): Observable<Position[]> {
    return this.apiService.get<Position[]>(this.apiUrl);
  }

  removeById(id: number): Observable<void> {
    return this.apiService.delete<void>(`${this.apiUrl}/${id}`);
  }

  add(position: Position): Observable<void> {
    position.id = 0;
    return this.apiService.post(`${this.apiUrl}`, position);
  }

  update(position: Position): Observable<void> {
    return this.apiService.put(`${this.apiUrl}/${position.id}`, position);
  }
}
