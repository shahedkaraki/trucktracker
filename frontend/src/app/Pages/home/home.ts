import { Component, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Icon } from '../../Shared/Components/icon/icon';

@Component({
  selector: 'app-home',
  imports: [RouterLink, Icon],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  readonly dark = signal(document.documentElement.getAttribute('data-bs-theme') === 'dark');

  toggleTheme(): void {
    this.dark.update((d) => !d);
    const theme = this.dark() ? 'dark' : 'light';
    document.documentElement.setAttribute('data-bs-theme', theme);
    localStorage.setItem('roadsight-theme', theme);
  }
}
