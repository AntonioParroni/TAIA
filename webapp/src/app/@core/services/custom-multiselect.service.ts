import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, Subject } from 'rxjs';
import { CustomMultiselectData } from '../models/custom-multiselect-data.interface';

@Injectable({
  providedIn: 'root'
})
export class CustomMultiselectService {

  constructor() { }
  data: BehaviorSubject<CustomMultiselectData[]> = new BehaviorSubject<CustomMultiselectData[]>([]);

  setData(newData:  CustomMultiselectData[]): void {
    this.data.next(newData);
  }

  getData(): Observable<CustomMultiselectData[]>{
    return this.data.asObservable();
  }
}
