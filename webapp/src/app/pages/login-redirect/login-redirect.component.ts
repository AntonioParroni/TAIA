import { AfterViewInit, Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { AuthenticationService } from '../../@core/services/auth.service';

@Component({
  selector: 'ngx-login-redirect',
  templateUrl: './login-redirect.component.html',
  styleUrls: ['./login-redirect.component.scss']
})
export class LoginRedirectComponent implements OnInit {

  constructor(private authService: AuthenticationService, private router: Router) { }
  isShown:boolean = true;

  ngOnInit(): void {
    const searchParams = new URL(location as any).searchParams;
    if (searchParams.get("code")) {
      this.authService.getTokens().pipe(
        tap((data) => {
          this.authService.setToken(data);
          this.router.navigate(['/'])
          this.isShown = false;
        })
      ).subscribe();
    }
    else{
      this.authService.redirectToLogin();
    }
  }

}
