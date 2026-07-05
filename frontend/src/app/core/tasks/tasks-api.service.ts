import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { apiBaseUrl } from '../config/api-base-url';
import { SaveTaskRequest, TaskItem } from './task.models';

@Injectable({ providedIn: 'root' })
export class TasksApiService {
  private readonly httpClient = inject(HttpClient);

  getTasks(): Observable<TaskItem[]> {
    return this.httpClient.get<TaskItem[]>(`${apiBaseUrl}/tasks`);
  }

  createTask(request: SaveTaskRequest): Observable<TaskItem> {
    return this.httpClient.post<TaskItem>(`${apiBaseUrl}/tasks`, request);
  }

  updateTask(id: string, request: SaveTaskRequest): Observable<TaskItem> {
    return this.httpClient.put<TaskItem>(`${apiBaseUrl}/tasks/${id}`, request);
  }

  deleteTask(id: string): Observable<void> {
    return this.httpClient.delete<void>(`${apiBaseUrl}/tasks/${id}`);
  }
}