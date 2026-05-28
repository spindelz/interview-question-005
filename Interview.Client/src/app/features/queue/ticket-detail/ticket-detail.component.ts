import { Component, inject, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { QueueTicket } from '../../../services/queue.service';

@Component({
  selector: 'app-ticket-detail',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './ticket-detail.component.html',
  styles: []
})
export class TicketDetailComponent implements OnInit {
  private readonly router = inject(Router);
  ticket: QueueTicket | null = null;
  readonly currentDateTime = new Date();

  ngOnInit(): void {
    this.ticket = (window.history.state?.ticket as QueueTicket | undefined) ?? null;
    
    if (!this.ticket) {
      this.router.navigate(['/']);
    }
  }

  navigateToRequestPage(): void {
    this.router.navigate(['/']);
  }
}
