import { Routes } from '@angular/router';
import { TicketRequestComponent } from './features/queue/ticket-request/ticket-request.component';
import { TicketDetailComponent } from './features/queue/ticket-detail/ticket-detail.component';
import { TicketResetComponent } from './features/queue/ticket-reset/ticket-reset.component';

export const routes: Routes = [
  { path: '', component: TicketRequestComponent },
  { path: 'ticket-detail', component: TicketDetailComponent },
  { path: 'ticket-reset', component: TicketResetComponent },
  { path: '**', redirectTo: '' }
];
