import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CRMTerminalServices {
  private apiUrl = 'https://localhost:7224/api/CRMTerminal';
  private ticketsApiUrl = 'https://localhost:7224/api/tickets';

  constructor(private http: HttpClient) {}

  getTerminalById(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  getTicketsByTerminal(terminalId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.ticketsApiUrl}/${terminalId}`);
  }
  updateTerminal16DigitId(terminalId: number, newId: string) {
    return this.http.put(`${this.apiUrl}/${terminalId}/update16Id`, { newId });
  }
  
}
