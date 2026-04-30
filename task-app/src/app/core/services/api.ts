import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private http = inject(HttpClient);
  private baseUrl = 'https://localhost:7144/api';
  private getHeaders() {
    const token = localStorage.getItem('token');
    return {
        headers: new HttpHeaders({
        Authorization: `Bearer ${token}`
      })
    };
  }

  login(data: any) {
    return this.http.post(`${this.baseUrl}/Auth/login`, data);
  }

  register(data: any) {
    return this.http.post(`${this.baseUrl}/Auth/register`, data);
  }

  getProjects() {
    return this.http.get(`${this.baseUrl}/Projects`, this.getHeaders());
  }
  getProjectById(id: number) {
  return this.http.get(`${this.baseUrl}/Projects/${id}`, this.getHeaders());
}

getProjectTasks(id: number) {
  return this.http.get(`${this.baseUrl}/Projects/${id}/tasks`, this.getHeaders());
}

createProject(data: any) {
  return this.http.post(`${this.baseUrl}/Projects`, data, this.getHeaders());
}


getTasks(projectId?: number, status?: number) {

  let params = new HttpParams();

  if (projectId != null && projectId !== undefined) {
    params = params.set('projectId', projectId.toString());
  }

  if (status != null && status !== undefined) {
    params = params.set('status', status.toString());
  }

  return this.http.get(`${this.baseUrl}/Tasks`, {
    params,
    ...this.getHeaders()
  });
}

  createTask(data: any) {
  return this.http.post(`${this.baseUrl}/Tasks`, data, this.getHeaders());
}
deleteTask(id: number) {
  return this.http.delete(`${this.baseUrl}/Tasks/${id}`, this.getHeaders());
}
getTaskById(id: number) {
  return this.http.get(`${this.baseUrl}/Tasks/${id}`, this.getHeaders());
}

updateTask(data: any) {
  return this.http.put(`${this.baseUrl}/Tasks`, data, this.getHeaders());
}

}
