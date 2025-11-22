import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { BehaviorSubject, Observable, of, Subject } from "rxjs";
import { environment } from "../../../environments/environment";
import { IToken } from "../models/token.interface";

@Injectable({
    providedIn: 'root',
  })
  export class AuthenticationService {
    
    constructor(private http: HttpClient) { }
    private userEmail$ = new BehaviorSubject<string>('');
    private tokenRefreshed$ = new Subject<boolean>();

    getEmail(): Observable<string>{
        return this.userEmail$.asObservable();
    }

    setEmail(email: string): void{
        this.userEmail$.next(email);
    }

    redirectToLogin(): void {
        this.clearLocalStorage();
        const loginUrl = `${environment.CognitoUrl}/login?response_type=code&client_id=${environment.cognitoAppClientId}&redirect_uri=${window.location.origin}/login`
        window.location.replace(loginUrl);
    }

    getToken(): string {
        const token = localStorage.getItem('taia_id_token');
        return token ? token : '';
    }
    
    logOut(): void {
        this.clearLocalStorage();
        (window as any).location = `${environment.CognitoUrl}/logout?response_type=code&client_id=${environment.cognitoAppClientId}&redirect_uri=${window.location.origin}/login`;
    }
    
    isAuthenticated(): boolean {
        return !this.isTokenExpired();
    }
    
    isNotLoggedOut(): boolean {
        if (!this.getToken()) {
            this.redirectToLogin();
            return false;
        }
        return true;
    }
    
    getExpiresOn(): number {
        return localStorage.getItem('expires_on') ? Number.parseInt(localStorage.getItem('expires_on')) : 0;
    }
    
    updateToken(): Observable<boolean> {
        this.refreshTokens()
        .subscribe((res: IToken) => {
            this.setToken(res);
            this.tokenRefreshed$.next(this.isAuthenticated());
        });
    
       return this.tokenRefreshed$.asObservable();
    }
    
    setToken(token: IToken): void {
        localStorage.setItem('taia_id_token', token.id_token);
        if(token.refresh_token){
            localStorage.setItem("taia_refresh_token", token.refresh_token);
        }
        const decodedToken = this.decodeToken(token.id_token);
        localStorage.setItem('expires_on', (decodedToken.exp * 1000).toString());
        this.setEmail(decodedToken.email);
    }
    
    private isTokenExpired(): boolean {
        return this.getExpiresOn() <= Date.now();
    }
    
    private clearLocalStorage(): void {
        try {
          localStorage.removeItem('taia_id_token');
          localStorage.removeItem('taia_refresh_token');
          localStorage.removeItem('expires_on');
        } catch (err) {
          console.error('Errror clearing local storage:' + err.message);
          console.error(err);
        }
    }
    
    decodeToken(token: string){
        let base64Url = token.split('.')[1];
        let base64 = base64Url?.replace(/-/g, '+')?.replace(/_/g, '/');
        let jsonPayload = decodeURIComponent(atob(base64).split('').map(function(c) {
            return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
        }).join(''));
    
        return JSON.parse(jsonPayload);
    }

    refreshTokens(): Observable<IToken>{
        const str = btoa(`${environment.cognitoAppClientId}:${environment.cognitoAppClientSecret}`)
        const refresh_token = localStorage.getItem("taia_refresh_token");
        const url = `${environment.CognitoUrl}/oauth2/token`;
        const body = Object.entries({
            "grant_type": "refresh_token",
            "redirect_uri": window.location.origin,
            "refresh_token": refresh_token,
        }).map(([k, v]) => `${k}=${v}`).join("&")
        const headers = {"content-type": "application/x-www-form-urlencoded", "Authorization": `Basic ${str}`}
        return this.http.post<IToken>(url, body, {headers: headers});
    }
    
    getTokens(){
        const searchParams = new URL(location as any).searchParams;
        if (searchParams.get("code")) {
            const code = searchParams.get("code");
            const str = btoa(`${environment.cognitoAppClientId}:${environment.cognitoAppClientSecret}`)
            const url = `${environment.CognitoUrl}/oauth2/token`;
            const body = Object.entries({
                        "grant_type": "authorization_code",
                        "redirect_uri": `${window.location.origin}/login`,
                        "code": code,
            }).map(([k, v]) => `${k}=${v}`).join("&")
            const headers = {"content-type": "application/x-www-form-urlencoded", "Authorization": `Basic ${str}`}
            return this.http.post<IToken>(url, body, {headers: headers});
        }
    }

}

  