import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { LuggageItem } from '../models/luggage.model';

@Injectable({
  providedIn: 'root',
})
export class LuggageService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5300/api/luggage';

  getAll(): Observable<LuggageItem[]> {
    return this.http.get<LuggageItem[]>(this.apiUrl);
  }

  add(item: LuggageItem): Observable<LuggageItem> {
    return this.http.post<LuggageItem>(this.apiUrl, item);
  }

  update(id: number, item: LuggageItem): Observable<LuggageItem> {
    return this.http.put<LuggageItem>(`${this.apiUrl}/${id}`, item);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
