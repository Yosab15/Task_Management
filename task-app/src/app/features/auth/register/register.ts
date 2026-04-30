import { Component } from '@angular/core';
import { ApiService } from '../../../core/services/api';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ToastrService } from 'ngx-toastr';


@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule,RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register {

  username = '';
  password = '';

  constructor(private api: ApiService, private router: Router,private toastr: ToastrService) {}

  register() {
    this.api.register({
      username: this.username,
      password: this.password
    }).subscribe({
      next: () => {
        this.toastr.success('Registration successful');
        this.router.navigate(['/']);
      },
      error: (err) => {
        this.toastr.error(err.error?.message || 'Error');
      }
    });
  }
}
