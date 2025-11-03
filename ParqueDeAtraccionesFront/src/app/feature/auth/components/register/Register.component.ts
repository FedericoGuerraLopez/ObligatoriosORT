import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css']
})
export class RegisterComponent {
  loading = signal(false);
  showPassword = signal(false);
  showConfirmPassword = signal(false);
  form;

  constructor(private fb: FormBuilder) {
    this.form = this.fb.nonNullable.group({
      fullName: ['', [Validators.required, Validators.minLength(3)]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      confirmPassword: ['', [Validators.required]],
      birthDate: [''],
      acceptTerms: [false, [Validators.requiredTrue]]
    }, {
      validators: this.passwordMatchValidator
    });
  }

  passwordMatchValidator(control: AbstractControl): ValidationErrors | null {
    const password = control.get('password');
    const confirmPassword = control.get('confirmPassword');

    if (!password || !confirmPassword) {
      return null;
    }

    return password.value === confirmPassword.value ? null : { passwordMismatch: true };
  }

  togglePassword(): void {
    this.showPassword.set(!this.showPassword());
  }

  toggleConfirmPassword(): void {
    this.showConfirmPassword.set(!this.showConfirmPassword());
  }

  async onSubmit(): Promise<void> {
    if (this.form.invalid || this.loading()) return;
    this.loading.set(true);

    try {
      const formData = this.form.getRawValue();
      await new Promise(r => setTimeout(r, 1000));
      console.log('Registro exitoso:', { ...formData, password: '•••', confirmPassword: '•••' });
    } catch (err) {
      console.error(err);
    } finally {
      this.loading.set(false);
    }
  }

  get f() { return this.form.controls; }
  
  isInvalid(ctrlName: 'fullName' | 'email' | 'password' | 'confirmPassword' | 'birthDate'): boolean {
    const c = this.form.controls[ctrlName];
    return c.invalid && (c.dirty || c.touched);
  }

  get passwordsDoNotMatch(): boolean {
    return this.form.hasError('passwordMismatch') && 
           (this.form.controls.confirmPassword.dirty || this.form.controls.confirmPassword.touched);
  }
}