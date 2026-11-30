import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { httpErrorInterceptor } from './http-error.interceptor';
import { SnackbarService } from './services/snackbar.service';

describe('httpErrorInterceptor', () => {
  let httpClient: HttpClient;
  let http: HttpTestingController;
  let snackbar: SnackbarService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([httpErrorInterceptor])),
        provideHttpClientTesting()
      ]
    });
    httpClient = TestBed.inject(HttpClient);
    http = TestBed.inject(HttpTestingController);
    snackbar = TestBed.inject(SnackbarService);
  });

  afterEach(() => {
    http.verify();
  });

  it('displays the backend message when the response contains one', () => {
    httpClient.get('/api/vehicles').subscribe({
      error: () => undefined
    });

    const request = http.expectOne('/api/vehicles');
    request.flush(
      { message: 'Vehicle mileage cannot decrease.' },
      { status: 500, statusText: 'Server Error' }
    );

    expect(snackbar.message()).toBe('Vehicle mileage cannot decrease.');
    expect(snackbar.visible()).toBe(true);
  });

  it('uses a generic message when the response has no message', () => {
    httpClient.get('/api/vehicles').subscribe({
      error: () => undefined
    });

    const request = http.expectOne('/api/vehicles');
    request.flush(
      { errors: { request: ['Invalid request.'] } },
      { status: 400, statusText: 'Bad Request' }
    );

    expect(snackbar.message()).toBe('Something went wrong. Please try again.');
  });
});
