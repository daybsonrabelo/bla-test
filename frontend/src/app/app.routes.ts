import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';
import { LoginPageComponent } from './features/login/login-page.component';
import { TasksPageComponent } from './features/tasks/tasks-page.component';

export const routes: Routes = [
	{ path: '', pathMatch: 'full', redirectTo: 'login' },
	{ path: 'login', component: LoginPageComponent },
	{ path: 'tasks', component: TasksPageComponent, canActivate: [authGuard] },
	{ path: '**', redirectTo: 'login' }
];
