import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';


export interface Notice {
  id?: number;
  msgEng: string;
}
@Injectable({
  providedIn: 'root'
})
export class SiriLogServive {
  private apiUrl = 'https://localhost:7224/api/SeriLog'; 

  constructor(private http: HttpClient) {}

  createNotice(notice: Notice): Observable<string> {
    return this.http.post(this.apiUrl + '/CreateNotice', notice, { responseType: 'text' });
  }
  
}
