import { Injectable, inject } from '@angular/core';
import { HubConnection, HubConnectionBuilder, HubConnectionState, LogLevel } from '@microsoft/signalr';
import { Subject } from 'rxjs';

import { environment } from '../../../environments/environment';
import { TokenService } from '../auth/services/token.service';

export type HubEvent = { method: string; payload: unknown };

@Injectable({ providedIn: 'root' })
export class SignalRService {
  private readonly tokenService = inject(TokenService);
  private connection: HubConnection | null = null;
  private readonly events$ = new Subject<HubEvent>();

  readonly events = this.events$.asObservable();

  async connect(hubName = 'rfid'): Promise<void> {
    if (this.connection && this.connection.state === HubConnectionState.Connected) {
      return;
    }

    this.connection = new HubConnectionBuilder()
      .withUrl(`${environment.signalRUrl}/${hubName}`, {
        accessTokenFactory: () => this.tokenService.getAccessToken() ?? '',
      })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build();

    this.attachHandlers();
    await this.connection.start();
  }

  async disconnect(): Promise<void> {
    if (this.connection) {
      await this.connection.stop();
      this.connection = null;
    }
  }

  send(method: string, ...args: unknown[]): Promise<void> {
    if (!this.connection) {
      return Promise.reject(new Error('SignalR connection not started'));
    }
    return this.connection.send(method, ...args);
  }

  private attachHandlers(): void {
    if (!this.connection) return;
    const methods = [
      'TagRead',
      'BookInProgress',
      'BookOutProgress',
      'TransferProgress',
      'CountProgress',
      'Alert',
      'DashboardUpdate',
      'ReaderStatus',
    ];
    for (const method of methods) {
      this.connection.on(method, (payload: unknown) => {
        this.events$.next({ method, payload });
      });
    }
  }
}
