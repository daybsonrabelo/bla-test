import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { TasksApiService } from './tasks-api.service';

describe('TasksApiService', () => {
  let httpTestingController: HttpTestingController;
  let service: TasksApiService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });

    httpTestingController = TestBed.inject(HttpTestingController);
    service = TestBed.inject(TasksApiService);
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  it('should load tasks from the tasks endpoint', () => {
    let taskCount = 0;

    service.getTasks().subscribe((tasks) => {
      taskCount = tasks.length;
    });

    const request = httpTestingController.expectOne('http://localhost:5161/api/tasks');
    expect(request.request.method).toBe('GET');
    request.flush([{ id: '1', title: 'Task', description: 'Description', status: 'Planned', dueDate: '2026-07-07T12:00:00Z', userId: 'user-1' }]);

    expect(taskCount).toBe(1);
  });
});