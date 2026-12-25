import { Component, OnDestroy, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { LiveService } from '../../../Core/Services/live-service';
import { Icon } from '../../Components/icon/icon';
import { NotificationBell } from '../../Components/notification-bell/notification-bell';

@Component({
  selector: 'app-driver-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, Icon, NotificationBell],
  templateUrl: './driver-layout.html',
  styleUrl: './driver-layout.css',
})
export class DriverLayout implements OnDestroy {
  constructor() {
    document.body.dataset['shell'] = 'driver';
    inject(LiveService).start();
  }

  ngOnDestroy(): void {
    delete document.body.dataset['shell'];
  }
}
