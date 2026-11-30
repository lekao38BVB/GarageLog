import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AuthService } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        AuthService,
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([])
      ]
    });
    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
    sessionStorage.clear();
  });

  it('stores the access token after login', () => {
    service.login({
      email: 'demo@garagelog.local',
      password: 'GarageLog123!'
    }).subscribe();

    const request = http.expectOne('/api/identity/login');
    request.flush({
      accessToken: 'token',
      expiresAt: new Date(Date.now() + 60_000).toISOString()
    });

    expect(sessionStorage.getItem('garagelog.accessToken')).toBe('token');
    expect(service.isAuthenticated()).toBe(true);
  });
});
