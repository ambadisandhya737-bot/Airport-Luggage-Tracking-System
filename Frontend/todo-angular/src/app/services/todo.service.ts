import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateTodoRequest, TodoItem, UpdateTodoRequest } from '../models/todo.model';

@Injectable({
  providedIn: 'root',
})
export class TodoService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5200/api/todos';

  getAll(): Observable<TodoItem[]> {
    return this.http.get<TodoItem[]>(this.apiUrl);
  }

  create(payload: CreateTodoRequest): Observable<TodoItem> {
    return this.http.post<TodoItem>(this.apiUrl, payload);
  }

  update(id: number, payload: UpdateTodoRequest): Observable<TodoItem> {
    return this.http.put<TodoItem>(`${this.apiUrl}/${id}`, payload);
  }

  toggle(id: number): Observable<TodoItem> {
    return this.http.patch<TodoItem>(`${this.apiUrl}/${id}/toggle`, {});
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  clearCompleted(): Observable<{ removed: number }> {
    return this.http.delete<{ removed: number }>(`${this.apiUrl}/completed`);
  }
}
