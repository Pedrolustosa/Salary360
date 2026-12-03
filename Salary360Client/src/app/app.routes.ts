import { Routes } from '@angular/router';
import { Permission } from './core/auth/enums/permission.enum';
import { authGuard, guestGuard, permissionGuard } from './core/auth/auth.guard';
import { canDeactivateGuard } from './core/forms/can-deactivate.guard';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/login').then((m) => m.Login),
  },
  {
    path: 'register',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/register').then((m) => m.Register),
  },
  {
    path: 'check-email',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/check-email').then((m) => m.CheckEmail),
  },
  {
    path: 'confirm-email',
    loadComponent: () => import('./features/auth/confirm-email').then((m) => m.ConfirmEmail),
  },
  {
    path: 'resend-confirmation',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/resend-confirmation').then((m) => m.ResendConfirmation),
  },
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/shell').then((m) => m.Shell),
    children: [
      {
        path: '',
        pathMatch: 'full',
        loadComponent: () => import('./features/dashboard/dashboard-page/dashboard-page').then((m) => m.DashboardPage),
      },
      {
        path: 'profile',
        canActivate: [permissionGuard(Permission.ProfileView)],
        loadComponent: () => import('./features/profile/profile-page').then((m) => m.ProfilePage),
      },
      {
        path: 'financial-profile',
        canActivate: [permissionGuard(Permission.FinancialProfileView)],
        canDeactivate: [canDeactivateGuard],
        loadComponent: () =>
          import('./features/financial-profile/financial-profile-page/financial-profile-page').then(
            (m) => m.FinancialProfilePage,
          ),
      },
      {
        path: 'admin',
        canActivate: [permissionGuard(Permission.RolesView)],
        loadComponent: () => import('./features/admin/admin-page').then((m) => m.AdminPage),
      },
      {
        path: 'salaries',
        canActivate: [permissionGuard(Permission.SalariesView)],
        loadComponent: () => import('./features/salaries/salary-list/salary-list').then((m) => m.SalaryList),
      },
      {
        path: 'salaries/new',
        canActivate: [permissionGuard(Permission.SalariesCreate)],
        canDeactivate: [canDeactivateGuard],
        loadComponent: () => import('./features/salaries/salary-form/salary-form').then((m) => m.SalaryForm),
      },
      {
        path: 'salaries/:id',
        canActivate: [permissionGuard(Permission.SalariesUpdate)],
        canDeactivate: [canDeactivateGuard],
        loadComponent: () => import('./features/salaries/salary-form/salary-form').then((m) => m.SalaryForm),
      },
      {
        path: 'evolution',
        canActivate: [permissionGuard(Permission.SalariesView)],
        loadComponent: () => import('./features/evolution/evolution-page').then((m) => m.EvolutionPage),
      },
      {
        path: 'salary-intelligence',
        canActivate: [permissionGuard(Permission.SalariesView)],
        loadComponent: () =>
          import('./features/salary-intelligence/salary-intelligence/salary-intelligence').then(
            (m) => m.SalaryIntelligence,
          ),
      },
      {
        path: 'expenses/categories',
        canActivate: [permissionGuard(Permission.ExpensesView)],
        loadComponent: () =>
          import('./features/expenses/categories-page/categories-page').then((m) => m.CategoriesPage),
      },
      {
        path: 'expenses',
        canActivate: [permissionGuard(Permission.ExpensesView)],
        loadComponent: () => import('./features/expenses/expenses-page/expenses-page').then((m) => m.ExpensesPage),
      },
      {
        path: 'allocations',
        canActivate: [permissionGuard(Permission.AllocationsView)],
        loadComponent: () =>
          import('./features/allocations/allocations-page/allocations-page').then((m) => m.AllocationsPage),
      },
      {
        path: 'goals',
        canActivate: [permissionGuard(Permission.GoalsView)],
        loadComponent: () => import('./features/goals/goals-page/goals-page').then((m) => m.GoalsPage),
      },
      {
        path: 'goals/:id',
        canActivate: [permissionGuard(Permission.GoalsView)],
        loadComponent: () =>
          import('./features/goals/goal-detail-page/goal-detail-page').then((m) => m.GoalDetailPage),
      },
      {
        path: 'investments',
        canActivate: [permissionGuard(Permission.InvestmentsView)],
        loadComponent: () =>
          import('./features/investments/investments-page/investments-page').then((m) => m.InvestmentsPage),
      },
      {
        path: 'investments/:id',
        canActivate: [permissionGuard(Permission.InvestmentsView)],
        loadComponent: () =>
          import('./features/investments/investment-detail-page/investment-detail-page').then(
            (m) => m.InvestmentDetailPage,
          ),
      },
      {
        path: 'financing',
        canActivate: [permissionGuard(Permission.FinancingView)],
        loadComponent: () =>
          import('./features/financing/financing-page/financing-page').then((m) => m.FinancingPage),
      },
      {
        path: 'financing/simulator',
        canActivate: [permissionGuard(Permission.FinancingView)],
        loadComponent: () =>
          import('./features/financing/financing-simulator-page/financing-simulator-page').then(
            (m) => m.FinancingSimulatorPage,
          ),
      },
      {
        path: 'financing/plans/:id',
        canActivate: [permissionGuard(Permission.FinancingView)],
        loadComponent: () =>
          import('./features/financing/financing-plan-page/financing-plan-page').then(
            (m) => m.FinancingPlanPage,
          ),
      },
      {
        path: 'alerts',
        canActivate: [permissionGuard(Permission.AlertsView)],
        canDeactivate: [canDeactivateGuard],
        loadComponent: () => import('./features/alerts/alerts-page/alerts-page').then((m) => m.AlertsPage),
      },
    ],
  },
  {
    path: 'error/:code',
    loadComponent: () => import('./features/error/error-page').then((m) => m.ErrorPage),
  },
  { path: '**', redirectTo: 'error/404' },
];
