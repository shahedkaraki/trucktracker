import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { UpdateProfile, User } from '../../Models/user-dto';
import { api } from '../api';

@Injectable({
  providedIn: 'root'
})
export class AccountService {
  private http = inject(HttpClient);

  changePassword(currentPassword: string, newPassword: string): Observable<unknown> {
    return this.http.post(api('auth/change-password'), {
      currentPassword,
      newPassword
    });
  }

  profile(): Observable<User> {
    return this.http.get<User>(api('profile'));
  }

  updateProfile(body: UpdateProfile): Observable<User> {
    return this.http.put<User>(api('profile'), body);
  }

  uploadPhoto(file: File): Observable<{ photoUrl: string }> {
    const data = new FormData();
    data.append('photo', file);
    return this.http.post<{ photoUrl: string }>(api('profile/photo'), data);
  }
}