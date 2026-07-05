import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, ElementRef, OnInit, ViewChild, computed, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthStoreService } from '../../core/auth/auth-store.service';
import { TaskItem, SaveTaskRequest } from '../../core/tasks/task.models';
import { TasksApiService } from '../../core/tasks/tasks-api.service';

@Component({
  selector: 'app-tasks-page',
  imports: [DatePipe, ReactiveFormsModule],
  templateUrl: './tasks-page.component.html',
  styleUrl: './tasks-page.component.css'
})
export class TasksPageComponent implements OnInit {
  private readonly authStore = inject(AuthStoreService);
  private readonly router = inject(Router);
  private readonly tasksApi = inject(TasksApiService);

  @ViewChild('taskFormContainer')
  private taskFormContainer?: ElementRef<HTMLElement>;

  @ViewChild('taskFormTitleInput')
  private taskFormTitleInput?: ElementRef<HTMLInputElement>;

  protected readonly tasks = signal<TaskItem[]>([]);
  protected readonly errorMessage = signal('');
  protected readonly isLoading = signal(true);
  protected readonly isSaving = signal(false);
  protected readonly editingTaskId = signal<string | null>(null);
  protected readonly pendingDeleteTask = signal<TaskItem | null>(null);
  protected readonly statusOptions = ['Planned', 'InProgress', 'Done'];
  protected readonly taskSummary = computed(() => {
    const tasks = this.tasks();

    return [
      { label: 'Planned', value: tasks.filter((task) => task.status === 'Planned').length },
      { label: 'In progress', value: tasks.filter((task) => task.status === 'InProgress').length },
      { label: 'Completed', value: tasks.filter((task) => task.status === 'Done').length }
    ];
  });

  protected readonly taskForm = new FormGroup({
    title: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(200)] }),
    description: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(2000)] }),
    status: new FormControl('Planned', { nonNullable: true, validators: [Validators.required] }),
    dueDate: new FormControl('', { nonNullable: true, validators: [Validators.required] })
  });

  ngOnInit(): void {
    if (!this.authStore.isAuthenticated()) {
      void this.router.navigate(['/login']);
      return;
    }

    this.loadTasks();
  }

  protected submit(): void {
    if (this.taskForm.invalid) {
      this.taskForm.markAllAsTouched();
      return;
    }

    this.errorMessage.set('');
    this.isSaving.set(true);

    const payload = this.taskForm.getRawValue() as SaveTaskRequest;
    const currentTaskId = this.editingTaskId();
    const request = currentTaskId
      ? this.tasksApi.updateTask(currentTaskId, payload)
      : this.tasksApi.createTask(payload);

    request.subscribe({
      next: () => {
        this.resetForm();
        this.isSaving.set(false);
        this.reloadTasks();
      },
      error: (error: HttpErrorResponse) => {
        this.isSaving.set(false);
        this.errorMessage.set(error.error?.title ?? 'Unable to save the task right now.');
      }
    });
  }

  protected beginEdit(task: TaskItem): void {
    this.editingTaskId.set(task.id);
    this.taskForm.setValue({
      title: task.title,
      description: task.description,
      status: task.status,
      dueDate: task.dueDate.slice(0, 10)
    });

    this.focusTaskForm();
  }

  protected markAsDone(task: TaskItem): void {
    this.updateTask(task, { ...task, status: 'Done' });
  }

  protected openDeleteModal(task: TaskItem): void {
    this.pendingDeleteTask.set(task);
  }

  protected closeDeleteModal(): void {
    this.pendingDeleteTask.set(null);
  }

  protected confirmDelete(): void {
    const task = this.pendingDeleteTask();

    if (!task) {
      return;
    }

    this.tasksApi.deleteTask(task.id).subscribe({
      next: () => {
        this.pendingDeleteTask.set(null);
        this.reloadTasks();
      },
      error: () => {
        this.errorMessage.set('Unable to delete the selected task.');
        this.pendingDeleteTask.set(null);
      }
    });
  }

  protected logout(): void {
    this.authStore.clearSession();
    void this.router.navigate(['/login']);
  }

  protected cancelEdit(): void {
    this.resetForm();
  }

  private loadTasks(): void {
    this.errorMessage.set('');
    this.isLoading.set(true);

    this.tasksApi.getTasks().subscribe({
      next: (tasks) => {
        this.tasks.set(tasks);
        this.isLoading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        if (error.status === 401) {
          this.authStore.clearSession();
          void this.router.navigate(['/login']);
          return;
        }

        this.errorMessage.set(error.error?.title ?? 'Unable to load tasks from the API.');
        this.isLoading.set(false);
      }
    });
  }

  private resetForm(): void {
    this.editingTaskId.set(null);
    this.taskForm.reset({
      title: '',
      description: '',
      status: 'Planned',
      dueDate: ''
    });
  }

  private updateTask(task: TaskItem, updatedTask: TaskItem): void {
    const payload: SaveTaskRequest = {
      title: updatedTask.title,
      description: updatedTask.description,
      status: updatedTask.status,
      dueDate: updatedTask.dueDate
    };

    this.tasksApi.updateTask(task.id, payload).subscribe({
      next: () => {
        this.reloadTasks();
      },
      error: () => {
        this.errorMessage.set('Unable to update the selected task.');
      }
    });
  }

  private reloadTasks(): void {
    this.tasksApi.getTasks().subscribe({
      next: (tasks) => {
        this.tasks.set(tasks);
      },
      error: (error: HttpErrorResponse) => {
        if (error.status === 401) {
          this.authStore.clearSession();
          void this.router.navigate(['/login']);
          return;
        }

        this.errorMessage.set(error.error?.title ?? 'Unable to refresh tasks from the API.');
      }
    });
  }

  private focusTaskForm(): void {
    this.taskFormContainer?.nativeElement.scrollIntoView({ behavior: 'smooth', block: 'start' });

    setTimeout(() => {
      this.taskFormTitleInput?.nativeElement.focus();
      this.taskFormTitleInput?.nativeElement.select();
    }, 0);
  }
}