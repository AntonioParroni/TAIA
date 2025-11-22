import { Component } from '@angular/core';

@Component({
  selector: 'ngx-footer',
  styleUrls: ['./footer.component.scss'],
  template: `
    <span class="created-by">
      Created with ♥ by
      <b><a href="https://greenm.io/" target="_blank">GreenM</a></b>
      {{ dateYear }}
    </span>
  `,
})
export class FooterComponent {
  dateYear = new Date().getUTCFullYear();
}
