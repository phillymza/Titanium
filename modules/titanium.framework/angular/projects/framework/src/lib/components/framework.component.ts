import { Component, inject } from '@angular/core';
import { FrameworkService } from '../services/framework.service';

@Component({
  selector: 'lib-framework',
  template: ` <p>framework works!</p> `,
})
export class FrameworkComponent {
  protected readonly service = inject(FrameworkService);

  constructor() {
    this.service.sample().subscribe(console.log);
  }
}
