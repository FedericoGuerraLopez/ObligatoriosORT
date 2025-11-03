import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import {AuthService} from '../../services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  loading = signal(false);
  showPassword = signal(false);
  form;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.form = this.fb.nonNullable.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
    });
  }

 async onSubmit(): Promise<void> {
    if (this.form.invalid || this.loading()) return;
    this.loading.set(true);

    try {
      const { email, password } = this.form.getRawValue();
      const ok = await this.authService.login(email, password);

      if (ok) {
        await this.router.navigate(['/home']);
      } else {
        console.warn('Credenciales inválidas');
      }
    } catch (err) {
      console.error(err);
    } finally {
      this.loading.set(false);
    }
  }

  togglePassword(): void {
    this.showPassword.set(!this.showPassword());
  }

  isInvalid(ctrlName: 'email' | 'password'): boolean {
    const c = this.form.controls[ctrlName];
    return c.invalid && (c.dirty || c.touched);
  }
}
