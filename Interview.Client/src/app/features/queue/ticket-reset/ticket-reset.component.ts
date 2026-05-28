import { Component, inject, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { QueueService } from '../../../services/queue.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-ticket-reset',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './ticket-reset.component.html',
  styles: []
})
export class TicketResetComponent implements OnInit {
  private readonly queueService = inject(QueueService);
  private readonly router = inject(Router);
  readonly displayedQueueNumber = signal('--');

  ngOnInit(): void {
    this.loadCurrentQueue();
  }

  loadCurrentQueue(): void {
    this.queueService.fetchCurrentTicket().subscribe({
      next: (ticket) => {
        this.displayedQueueNumber.set(ticket?.queueNumber ?? '00');
      },
      error: (error) => console.error('Error fetching current queue', error)
    });
  }

  clearQueue(): void {
    this.queueService.clearQueue().subscribe({
      next: () => {
        this.loadCurrentQueue();
      },
      error: (error) => console.error('Error resetting queue', error)
    });
  }

  navigateToRequestPage(): void {
    this.router.navigate(['/']);
  }
}
