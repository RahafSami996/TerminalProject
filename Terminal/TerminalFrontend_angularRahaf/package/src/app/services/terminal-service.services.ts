import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { PaginatedTerminalsDTO } from '../models/terminal.model';

@Injectable({ providedIn: 'root' })
export class TerminalService {
  private apiUrl = 'https://localhost:7224/api/terminal';

  constructor(private http: HttpClient) {}

  getAllTerminals(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  getTerminalById(id: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  getTerminalsForUser(token: string, page: number, pageSize: number): Observable<PaginatedTerminalsDTO> {
    return this.http.get<PaginatedTerminalsDTO>(
      `${this.apiUrl}/user/terminals?page=${page}&pageSize=${pageSize}`,
      {
        headers: {
          'Authorization': `Bearer ${token}`
        }
      }
    );
  }

}

