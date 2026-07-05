import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { AuthApiService } from './auth-api.service';

describe('AuthApiService', () => {
  let httpTestingController: HttpTestingController;
  let service: AuthApiService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });

    httpTestingController = TestBed.inject(HttpTestingController);
    service = TestBed.inject(AuthApiService);
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  it('should post login credentials to the auth endpoint', () => {
    let responseEmail = '';

    service.login({ email: 'demo@bla.local', password: 'DemoPass123!' }).subscribe((response) => {
      responseEmail = response.email;
    });

    const request = httpTestingController.expectOne('http://localhost:5161/api/auth/login');
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ email: 'demo@bla.local', password: 'DemoPass123!' });
    request.flush({ userId: '1', name: 'Demo User', email: 'demo@bla.local', token: 'token' });

    expect(responseEmail).toBe('demo@bla.local');
  });
});