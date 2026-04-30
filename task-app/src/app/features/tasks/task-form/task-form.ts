import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { ApiService } from '../../../core/services/api';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-task-form',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './task-form.html',
  styleUrl: './task-form.css',
})
export class TaskForm {
  task = signal<any>({
    id: 0,
    title: '',
    description: '',
    projectId: 0,
    status: 0,
    dueDate: ''
  });

  projects: any[] = [];
  isEdit = false;

  constructor(
    private api: ApiService,
    private route: ActivatedRoute,
    private toastr: ToastrService,
  ) {}

  ngOnInit() {
    this.loadProjects();
    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      if (id) {
        this.isEdit = true;
        this.loadTask(+id);
      }
    });

    this.route.queryParamMap.subscribe(params => {
      const projectId = params.get('projectId');
      if (projectId) {
        this.task.update(t => ({ ...t, projectId: +projectId }));
      }
    });
  }

  loadProjects() {
    this.api.getProjects().subscribe({
      next: (res: any) => this.projects = res,
      error: err => console.log(err)
    });
  }

  loadTask(id: number) {
    this.api.getTaskById(id).subscribe({
      next: (res: any) => {
        this.task.set({
          ...res,
          dueDate: res.dueDate ? res.dueDate.split('T')[0] : ''
        });
      },
      error: err => this.toastr.error(err.error?.message || 'Error')
    });
  }

  saveTask() {
    const t = this.task();

    if (!t.projectId || t.projectId <= 0) {
      this.toastr.error('Select a project first');
      return;
    }

    const payload = {
      id: t.id,
      title: t.title,
      description: t.description,
      projectId: Number(t.projectId),
      status: Number(t.status),
      dueDate: t.dueDate
        ? new Date(t.dueDate).toISOString()
        : new Date().toISOString()
    };

    if (this.isEdit) {
      this.api.updateTask(payload).subscribe({
        next: () => this.toastr.success('Task Updated'),
        error: err => this.toastr.error(err.error?.message || 'Error')
      });
    } else {
      this.api.createTask(payload).subscribe({
        next: () => this.toastr.success('Task Created'),
        error: err => this.toastr.error(err.error?.message || 'Error')
      });
    }
  }
}
