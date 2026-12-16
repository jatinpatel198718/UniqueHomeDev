import { Component, ChangeDetectorRef } from '@angular/core';
import { FormBuilder, Validators, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth/auth.service'
import { CommonModule } from '@angular/common';
@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './login.html'
})
export class LoginComponent {

  loading = false;
  errorMessage = '';
  loginForm!: FormGroup;
  submitted = false;


  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {
    this.loginForm = this.fb.group({
      userName: ['', Validators.required],
      password: ['', Validators.required]
    });
  }




  onSubmit(): void {
    this.submitted = true;

    if (this.loginForm.invalid)
      return;
    console.log(this.loginForm.value);

    this.loading = true;

    this.authService.login(this.loginForm.value as any)
      .subscribe({
        next: (response) => {

          this.authService.saveToken(response.token);
          this.router.navigate(['/dashboard']);
        },
        error: (err) => {
          console.log(err);
          if (err.status === 401) {
            this.errorMessage = 'Invalid username or password';
          }
          else {
            this.errorMessage =
              'Invalid username or password';
          }

          this.loading = false;
          this.cdr.detectChanges();
        }
      });
  }
}
