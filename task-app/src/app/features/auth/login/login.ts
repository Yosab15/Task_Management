import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/services/api';
import { Router, RouterLink } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule,RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {

  username = '';
  password = '';

  constructor(private api: ApiService,private router: Router ,private toastr: ToastrService ) {}

  login() {
    this.api.login({
      username: this.username,
      password: this.password
    }).subscribe({
      next: (res: any) => {
        localStorage.setItem('token', res.token);
        this.toastr.success('Login successful');
        this.router.navigate(['/projects']);
      },
      error: (err) => {
        this.toastr.error(err.error?.message || 'Error');
      }
    });
  }
}
