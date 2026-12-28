import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedResult } from '../../Models/common-dto';
import { AppNotification } from '../../Models/user-dto';
import { api } from '../api';

@Service()
export class NotificationService {
  private http = inject(HttpClient);

  list(): Observable<PagedResult<AppNotification>> {
    return this.http.get<PagedResult<AppNotification>>(
      api('notifications?page=1&pageSize=10'),
    );
  }

  unreadCount(): Observable<number> {
    return this.http.get<number>(api('notifications/unread-count'));
  }

  read(id: number): Observable<unknown> {
    return this.http.post(api(`notifications/${id}/read`), {});
  }

  readAll(): Observable<unknown> {
    return this.http.post(api('notifications/read-all'), {});
  }
}