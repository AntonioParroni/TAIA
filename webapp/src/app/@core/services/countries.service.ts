import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { environment } from "../../../environments/environment";
import { Country } from "../models/country.interface";
import { ApiService } from "./api.service";

@Injectable({
    providedIn: 'root',
  })

export class CountryService {
    apiUrl: string = `${environment.TaiaApiUrl}/Countries`;
    constructor(private apiService: ApiService) { }

    getAllCountries(): Observable<Country[]>{
        return this.apiService.get<Country[]>(`${this.apiUrl}`);
    }
}