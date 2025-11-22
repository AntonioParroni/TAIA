import { HttpErrorResponse } from '@angular/common/http';
import { ErrorHandler, Injectable, NgZone } from '@angular/core';
import { NbToastrService } from '@nebular/theme';

@Injectable()
export class GlobalErrorHandler implements ErrorHandler {
  constructor(
    private toasterService: NbToastrService,
    private zone: NgZone,
  ) {}

  async handleError(error: any) {
    if (!(error instanceof HttpErrorResponse)) {
      error = error.rejection;
    }

    this.zone.run( async () => {
      if(error.status !== 401){
        if (error.error instanceof Blob) {
          this.toasterService.danger(await error.error.text() || 'Undefined client error', 'Error');
        } else if (error?.error?.errors) {
          for (const prop of Object.keys(error?.error?.errors)) {
            error?.error?.errors[prop].forEach((value: string) => {
              this.toasterService.danger(value || 'Undefined client error', 'Error');
            });
          }
        } else if (error?.error?.title) {
          this.toasterService.danger(error?.error?.title || 'Undefined client error', 'Error');
        } else {
          this.toasterService.danger(error?.error?.Message || 'Undefined client error', 'Error');
        }
      }
      },
    ).catch(err => console.error('Error from global error handler', err));

    console.error('Error from global error handler', error);
  }

}
