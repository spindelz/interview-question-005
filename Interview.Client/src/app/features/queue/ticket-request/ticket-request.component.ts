import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { QueueService } from '../../../services/queue.service';

@Component({
  selector: 'app-ticket-request',
  standalone: true,
  templateUrl: './ticket-request.component.html',
  styles: []
})
export class TicketRequestComponent {
  private readonly queueService = inject(QueueService);
  private readonly router = inject(Router);

  requestTicket(): void {
    this.queueService.requestNextTicket().subscribe({
      next: (ticket) => {
        this.router.navigate(['/ticket-detail'], { state: { ticket } });
      },
      error: (error) => console.error('Error getting ticket', error)
    });
  }

  navigateToResetPage(): void {
    this.router.navigate(['/ticket-reset']);
  }
}
