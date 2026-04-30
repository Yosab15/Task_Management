import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { ProjectList } from './features/projects/project-list/project-list';
import { TaskList } from './features/tasks/task-list/task-list';
import { TaskForm } from './features/tasks/task-form/task-form';
import { ProjectDetails } from './features/projects/project-details/project-details';


export const routes: Routes = [
  { path: '', component: Login },
  { path: 'register', component: Register },
  { path: 'projects', component: ProjectList },
  { path: 'projects', loadComponent: () => import('./features/projects/project-list/project-list').then(m => m.ProjectList) },
  { path: 'projects/:id', component: ProjectDetails },
  { path: 'tasks', component: TaskList },
  { path: 'tasks/add', component: TaskForm },
  { path: 'tasks/edit/:id', component: TaskForm}
];
