import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../auth/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  error = '';

  form = this.fb.group({
    username: ['', Validators.required],
    password: ['', Validators.required],
  });

  constructor(private fb: FormBuilder, private auth: AuthService, private router: Router) {}

  submit() {
    if (this.form.invalid) return;

    const { username, password } = this.form.value;
    this.auth.csrf().subscribe(() => {
      this.auth.login(username!, password!).subscribe({
        next: () => this.router.navigate(['/protected']),
        error: () => this.error = 'Credenciales inválidas'
      });
    });
  }
}