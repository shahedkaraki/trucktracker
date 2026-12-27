import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedResult, Role } from '../../Models/common-dto';
import { CreateUser, User } from '../../Models/user-dto';
import { api, toParams } from '../api';

@Service()
export class UserService {
  private http = inject(HttpClient);

  list(query: { page: number; pageSize: number; search: string; role: string }): Observable<PagedResult<User>> {
    return this.http.get<PagedResult<User>>(api('users'), { params: toParams(query) });
  }

  create(body: CreateUser): Observable<User> {
    return this.http.post<User>(api('users'), body);
  }

  changeRole(id: number, role: Role): Observable<unknown> {
    return this.http.put(api(`users/${id}/role`), { role });
  }

  setActive(id: number, active: boolean): Observable<unknown> {
    return this.http.post(api(`users/${id}/${active ? 'activate' : 'deactivate'}`), {});
  }
}