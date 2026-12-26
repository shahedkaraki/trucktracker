import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../Core/Services/auth-service';
import { Icon } from '../../Shared/Components/icon/icon';

@Component({
  selector: 'app-forbidden',
  imports: [RouterLink, Icon],
  templateUrl: './forbidden.html',
  styleUrl: './forbidden.css',
})
export class Forbidden {
  readonly auth = inject(AuthService);
}