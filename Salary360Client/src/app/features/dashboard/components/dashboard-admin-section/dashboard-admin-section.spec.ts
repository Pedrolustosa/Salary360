import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideTranslateService } from '@ngx-translate/core';
import { of } from 'rxjs';
import { AuthService } from '../../../../core/auth/auth.service';
import { UserStatus } from '../../../../core/auth/enums/user-status.enum';
import { LanguageService } from '../../../../core/i18n/language.service';
import { NotificationService } from '../../../../core/notifications/notification.service';
import { DashboardAdminSection } from './dashboard-admin-section';

describe('DashboardAdminSection', () => {
  let fixture: ComponentFixture<DashboardAdminSection>;

  const auth = {
    hasPermission: vi.fn(() => true),
    session: vi.fn(() => ({ userId: 'me' })),
    listUsers: vi.fn(),
    setUserStatus: vi.fn(),
  };

  const notifications = { sendTest: vi.fn() };

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    vi.clearAllMocks();
    auth.hasPermission.mockReturnValue(true);
    auth.listUsers.mockReturnValue(
      of([
        {
          userId: 'u1',
          email: 'a@test.com',
          displayName: 'Alice',
          dateOfBirth: null,
          phoneNumber: null,
          status: UserStatus.Active,
          termsAcceptedAt: null,
          privacyPolicyAcceptedAt: null,
          profilePictureUrl: null,
          address: null,
          createdAtUtc: '2026-01-01T00:00:00Z',
          updatedAtUtc: null,
          roles: ['Admin'],
        },
      ]),
    );
    notifications.sendTest.mockReturnValue(of(undefined));

    await TestBed.configureTestingModule({
      imports: [DashboardAdminSection],
      providers: [
        provideTranslateService({ fallbackLang: 'pt-BR' }),
        provideRouter([]),
        LanguageService,
        { provide: AuthService, useValue: auth },
        { provide: NotificationService, useValue: notifications },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(DashboardAdminSection);
  });

  it('should list users', async () => {
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
    expect(auth.listUsers).toHaveBeenCalled();
    expect(root().textContent).toContain('Alice');
    expect(root().textContent).toContain('home.totalUsers');
  });

  it('should send a test notification', async () => {
    fixture.detectChanges();
    const button = root().querySelector('button') as HTMLButtonElement;
    button.click();
    await fixture.whenStable();
    expect(notifications.sendTest).toHaveBeenCalled();
  });

  it('skips the user list when Users.View is denied', async () => {
    vi.clearAllMocks();
    auth.hasPermission.mockReturnValue(false);
    fixture = TestBed.createComponent(DashboardAdminSection);
    fixture.detectChanges();
    await fixture.whenStable();
    expect(auth.listUsers).not.toHaveBeenCalled();
  });

  it('returns zero percent when there are no users', () => {
    const internals = fixture.componentInstance as unknown as {
      percentOfTotal: (count: number) => number;
      users: { set: (value: unknown[]) => void };
    };
    internals.users.set([]);
    fixture.detectChanges();
    expect(internals.percentOfTotal(1)).toBe(0);
  });
});