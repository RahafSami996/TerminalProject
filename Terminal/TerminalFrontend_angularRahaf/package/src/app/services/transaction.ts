import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class Transaction {
  
  private apiUrl = 'https://localhost:7224/api/transaction';  

  constructor(private http: HttpClient) { }

  // دالة لاسترجاع الـ Top 10 Transactions للمستخدم
  getTopTransactionsForUser(token: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/GetTopTransactionsForUser`, {
      headers: {
        'Authorization': `Bearer ${token}`
      }
    });
  }
  
  }


