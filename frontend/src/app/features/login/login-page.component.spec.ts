import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { AuthApiService } from '../../core/auth/auth-api.service';
import { AuthStoreService } from '../../core/auth/auth-store.service';
import { LoginPageComponent } from './login-page.component';

describe('LoginPageComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LoginPageComponent],
      providers: [
        provideRouter([]),
        {
          provide: AuthApiService,
          useValue: {
            login: () => of({ userId: '1', name: 'Demo User', email: 'demo@bla.local', token: 'token' })
          }
        },
        {
          provide: AuthStoreService,
          useValue: {
            setSession: vi.fn()
          }
        }
      ]
    }).compileComponents();
  });

  it('should create the login page', () => {
    const fixture = TestBed.createComponent(LoginPageComponent);
    const component = fixture.componentInstance;

    expect(component).toBeTruthy();
  });

  it('should render the login section', () => {
    const fixture = TestBed.createComponent(LoginPageComponent);
    fixture.detectChanges();

    const element = fixture.nativeElement as HTMLElement;
    expect(element.textContent).toContain('Sign in to your workspace');
    expect(element.textContent).not.toContain('Demo account');
  });
});