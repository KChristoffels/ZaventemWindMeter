import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface WindReading {
  recordedAt: string;
  windSpeedKmh: number;
  windGustKmh: number;
  windDirectionDegrees: number;
}

@Injectable({
    providedIn: 'root'
})

export class Wind {
    private http = inject(HttpClient);
  private apiUrl = 'https://localhost:7180/api/wind';

  getLatest(): Observable<WindReading> {
    return this.http.get<WindReading>(`${this.apiUrl}/latest`);
  }

  getHistory(days: number): Observable<WindReading[]> {
    return this.http.get<WindReading[]>(`${this.apiUrl}/history?days=${days}`);
  }
}
