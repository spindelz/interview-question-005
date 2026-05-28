import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

export interface QueueTicket {
  id?: number;
  currentIndex: number;
  queueNumber: string;
  createdAt: string;
}

export interface ApiResponse<T> {
  success: boolean;
  message?: string;
  data: T;
  statusCode: number;
}

type ApiEnvelope<T> = ApiResponse<T> & {
  Data?: T;
};

@Injectable({
  providedIn: 'root'
})
export class QueueService {
  private readonly httpClient = inject(HttpClient);
  private readonly baseApiUrl = 'https://localhost:7059/api/queue';

  requestNextTicket(): Observable<QueueTicket> {
    return this.httpClient
      .get<ApiEnvelope<QueueTicket>>(`${this.baseApiUrl}/next`)
      .pipe(map((response) => this.extractData(response)));
  }

  fetchCurrentTicket(): Observable<QueueTicket> {
    return this.httpClient
      .get<ApiEnvelope<QueueTicket>>(`${this.baseApiUrl}/current`)
      .pipe(map((response) => this.extractData(response)));
  }

  clearQueue(): Observable<ApiResponse<unknown>> {
    return this.httpClient.post<ApiResponse<unknown>>(`${this.baseApiUrl}/reset`, {});
  }

  private extractData<T>(response: ApiEnvelope<T>): T {
    return response.data ?? response.Data as T;
  }
}
