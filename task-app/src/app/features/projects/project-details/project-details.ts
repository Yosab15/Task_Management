import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ApiService } from '../../../core/services/api';

@Component({
  selector: 'app-project-details',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './project-details.html',
  styleUrl: './project-details.css',
})
export class ProjectDetails {

  private route = inject(ActivatedRoute);
  private api = inject(ApiService);
  project: any;
  tasks = signal<any[]>([]);

  ngOnInit() {
    this.route.paramMap.subscribe(params => {
      const id = Number(params.get('id'));
      if (id) {
        this.loadProject(id);
        this.loadTasks(id);
      }
    });
  }

  loadProject(id: number) {
    this.api.getProjectById(id).subscribe({
      next: res => this.project = res,
      error: err => console.log(err)
    });
  }

  loadTasks(id: number) {
  this.api.getProjectTasks(id).subscribe({
    next: (res: any) => {
      console.log("TASKS API:", res);

      this.tasks.set(Array.isArray(res) ? res : res.tasks || []);
    },
    error: err => console.log(err)
  });
  
}

}
