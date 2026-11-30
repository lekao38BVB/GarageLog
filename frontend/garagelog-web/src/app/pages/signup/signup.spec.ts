import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { Signup } from './signup';
import { SnackbarService } from '../../services/snackbar.service';

describe('Signup', () => {
  let fixture: ComponentFixture<Signup>;
  let component: Signup;
  let http: HttpTestingController;
  let router: Router;
  let snackbar: SnackbarService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [Signup],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([])
      ]
    });

    fixture = TestBed.createComponent(Signup);
    component = fixture.componentInstance;
    http = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
    snackbar = TestBed.inject(SnackbarService);
  });

  afterEach(() => {
    http.verify();
  });

  it('does not submit an invalid form', () => {
    component.form.setValue({
      email: 'invalid',
      password: 'short'
    });

    component.submit();

    http.expectNone('/api/identity/register');
    expect(component.form.controls.email.touched).toBe(true);
    expect(component.form.controls.password.touched).toBe(true);
  });

  it('registers successfully, shows a snackbar, and navigates to login', () => {
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    component.form.setValue({
      email: 'new@example.com',
      password: 'password123'
    });

    component.submit();

    const request = http.expectOne('/api/identity/register');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      email: 'new@example.com',
      password: 'password123'
    });

    request.flush({
      email: 'new@example.com',
      message: 'User created.'
    });

    expect(snackbar.message()).toBe('Account created successfully. Please sign in.');
    expect(router.navigate).toHaveBeenCalledWith(['/login']);
  });
});
