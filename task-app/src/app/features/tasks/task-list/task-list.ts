import { Component, OnInit, signal } from '@angular/core';
import { ApiService } from '../../../core/services/api';
import { CommonModule } from '@angular/common';
import { RouterLink } from "@angular/router";
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-task-list',
  imports: [CommonModule, RouterLink],
  templateUrl: './task-list.html',
  styleUrl: './task-list.css',
})
export class TaskList implements OnInit {

  tasks = signal<any[]>([]);
  selectedProjectId: number | null = null;
  selectedStatus: number | null = null;

  constructor(private api: ApiService,private toastr: ToastrService) {}

  ngOnInit() {
    this.loadTasks();
  }

  loadTasks() {
  this.api.getTasks(
    this.selectedProjectId ?? undefined,
    this.selectedStatus ?? undefined
  ).subscribe({
    next: (data: any) => {
      this.tasks.set(data);
    },
    error: (err) => {
        if (err.status === 404) {
        this.tasks.set([]); 
        console.log('No tasks found');
        return;
      }
      this.toastr.error(err.error?.message || 'Error');
    }
  });
}

onProjectChange(event: any) {
  const value = event.target.value;
  this.selectedProjectId = value === '' ? null : +value;
  this.loadTasks();
}
onStatusChange(event: any) {
  const value = event.target.value;
  this.selectedStatus = value === '' ? null : Number(value);
  this.loadTasks();
}

deleteTask(id: number) {
  if (!confirm("Are you sure you want to delete this task?")) return;

  this.api.deleteTask(id).subscribe({
    next: () => {
      this.tasks.set(this.tasks().filter(t => t.id !== id));
    }

  });
}

getStatusName(status: number): string {
  switch (status) {
    case 0: return 'ToDo';
    case 1: return 'InProgress';
    case 2: return 'Done';
    default: return 'Unknown';
  }
}

}
