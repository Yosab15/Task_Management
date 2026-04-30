import { Component, OnInit, signal } from '@angular/core';
import { ApiService } from '../../../core/services/api';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-project-list',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './project-list.html',
  styleUrl: './project-list.css',
})
export class ProjectList implements OnInit {

  projects = signal<any[]>([]);

  project =signal({
  name: '',
  description: ''
});

  constructor(private api: ApiService,private toastr: ToastrService ) {}

  ngOnInit() {
    this.loadProjects();
  }

  loadProjects() {
    this.api.getProjects().subscribe({
      next: (data: any) => {
        this.projects.set(data);
      },
      error: err => console.log(err)
    });
  }

  addProject() {
  this.api.createProject(this.project()).subscribe({
    next: () => {
      this.project.set({ name: '', description: '' });
      this.loadProjects();
      this.toastr.success('Project created');
    },
    error: err => this.toastr.error(err.error?.message || 'Error')
  });
}
}
