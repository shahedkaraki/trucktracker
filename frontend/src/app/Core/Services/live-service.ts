import { Service, inject, signal } from '@angular/core';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { Subject } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LiveAlert, LiveNotification, LivePing } from '../../Models/live-dto';
import { AuthService } from './auth-service';

@Service()
export class LiveService {
  private auth = inject(AuthService);
  private connection: HubConnection | null = null;

  readonly connected = signal(false);
  readonly pings = new Subject<LivePing>();
  readonly alerts = new Subject<LiveAlert>();
  readonly notifications = new Subject<LiveNotification>();

  start(): void {
    if (this.connection) return;
    const connection = new HubConnectionBuilder()
      .withUrl(`${environment.apiUrl}/hubs/tracking`, { accessTokenFactory: () => this.auth.token() ?? '' })
      .withAutomaticReconnect()
      .build();

    connection.on('ping', (p: LivePing) => this.pings.next(p));
    connection.on('alert', (a: LiveAlert) => this.alerts.next(a));
    connection.on('notification', (n: LiveNotification) => this.notifications.next(n));
    connection.onreconnecting(() => this.connected.set(false));
    connection.onreconnected(() => this.connected.set(true));
    connection.onclose(() => this.connected.set(false));

    this.connection = connection;
    connection.start().then(() => this.connected.set(true)).catch(() => this.connected.set(false));
  }

  stop(): void {
    this.connection?.stop();
    this.connection = null;
    this.connected.set(false);
  }
}
