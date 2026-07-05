import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { AuthStoreService } from '../../core/auth/auth-store.service';
import { TasksApiService } from '../../core/tasks/tasks-api.service';
import { TasksPageComponent } from './tasks-page.component';

describe('TasksPageComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TasksPageComponent],
      providers: [
        provideRouter([]),
        {
          provide: AuthStoreService,
          useValue: {
            isAuthenticated: () => true,
            clearSession: vi.fn()
          }
        },
        {
          provide: TasksApiService,
          useValue: {
            getTasks: () => of([
              { id: '1', title: 'Seeded task', description: 'Description', status: 'Planned', dueDate: '2026-07-07T12:00:00Z', userId: 'user-1' }
            ]),
            createTask: vi.fn(),
            updateTask: vi.fn(),
            deleteTask: vi.fn()
          }
        }
      ]
    }).compileComponents();
  });

  it('should create the tasks page', () => {
    const fixture = TestBed.createComponent(TasksPageComponent);
    const component = fixture.componentInstance;

    expect(component).toBeTruthy();
  });

  it('should render the task board title', () => {
    const fixture = TestBed.createComponent(TasksPageComponent);
    fixture.detectChanges();

    const element = fixture.nativeElement as HTMLElement;
    expect(element.textContent).toContain('Your task board');
    expect(element.textContent).toContain('Seeded task');
  });
});