import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';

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

  constructor(private fb: FormBuilder) {
    this.form = this.fb.nonNullable.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      remember: [true]
    });
  }
  async onSubmit(): Promise<void> {
    
    if (this.form.invalid || this.loading()) return;
    this.loading.set(true);

    try {
      const { email, password, remember } = this.form.getRawValue();
      await new Promise(r => setTimeout(r, 800));
      console.log({ email, password: '•••', remember });
    } catch (err) {
      console.error(err);
    } finally {
      this.loading.set(false);
    }
  }

  togglePassword(): void {
    this.showPassword.set(!this.showPassword());
  }

  get f() { return this.form.controls; }
  isInvalid(ctrlName: 'email' | 'password'): boolean {
    const c = this.form.controls[ctrlName];
    return c.invalid && (c.dirty || c.touched);
  }
}
