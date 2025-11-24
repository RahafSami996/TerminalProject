import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { RegisterDto } from '../models/register.model';
//import { RegisterDto } from '../models/register.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  constructor(private http: HttpClient) {}

  login(request: { email: string; password: string }) {
    return this.http.post('https://localhost:7224/api/Auth/login', request);
  }
  register(dto: RegisterDto): Observable<any> {
    return this.http.post('https://localhost:7224/api/Auth/register', dto,{ responseType: 'text' });
  }
}