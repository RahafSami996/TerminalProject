import { Component } from '@angular/core';
import { CoreService } from 'src/app/services/core.service';
import { FormGroup, FormControl, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MaterialModule } from 'src/app/material.module';
import { AuthService } from 'src/app/services/AuthService.services';

@Component({
  selector: 'app-side-register',
  imports: [RouterModule, MaterialModule, FormsModule, ReactiveFormsModule],
  templateUrl: './side-register.component.html',
})
export class AppSideRegisterComponent {
  options = this.settings.getOptions();

  constructor( private settings: CoreService, private router: Router,private authService: AuthService) {}
  username: string = '';
  email: string = '';
  password: string = '';
  confirmPassword: string = '';
  errorMessage: string = '';
  successMessage: string = '';
  form = new FormGroup({
    uname: new FormControl('', [Validators.required, Validators.minLength(6)]),
    email: new FormControl('', [Validators.required]),
    password: new FormControl('', [Validators.required]),
  });

  get f() {
    return this.form.controls;
  }

  register() {
    // استدعاء API
    this.authService.register({ username: this.username, email: this.email, password: this.password })
  .subscribe({
    next: (res) => {
      console.log(res);
      this.successMessage = res;
      this.errorMessage = '';

      // تحويل للصفحة Login بعد ثانيتين
      setTimeout(() => {
        this.router.navigate(['/authentication/login']);
      }, 2000);
    },
    error: (err) => {
      console.error(err); 
    this.errorMessage = err.error || 'Registration failed!';
    this.successMessage = '';
    }
  });
  }
}
