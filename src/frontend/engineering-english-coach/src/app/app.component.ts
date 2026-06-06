import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';

interface NavItem {
  label: string;
  route: string;
  icon: string;
}

@Component({
  selector: 'app-root',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    MatSidenavModule,
    MatToolbarModule,
    MatListModule,
    MatIconModule,
    MatButtonModule,
  ],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss',
})
export class AppComponent {
  title = 'Engineering English Coach';

  readonly navItems: NavItem[] = [
    { label: 'Dashboard', route: '/dashboard', icon: 'dashboard' },
    { label: 'Vocabulary', route: '/vocabulary', icon: 'menu_book' },
    { label: 'Daily Review', route: '/review', icon: 'today' },
    { label: 'AI Examples', route: '/ai-examples', icon: 'auto_awesome' },
    { label: 'Meeting Sim', route: '/meeting-sim', icon: 'groups' },
    { label: 'Phrase Library', route: '/phrases', icon: 'format_quote' },
    { label: 'Wrong Words', route: '/wrong-words', icon: 'error_outline' },
  ];
}
