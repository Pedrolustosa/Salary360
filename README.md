# Salary360

<p align="center">
  <img src="https://img.shields.io/badge/version-v0.10.0-blue?style=for-the-badge" alt="Version v0.10.0" />
  <img src="https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET" />
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C%23" />
  <img src="https://img.shields.io/badge/Angular-DD0031?style=for-the-badge&logo=angular&logoColor=white" alt="Angular" />
  <img src="https://img.shields.io/badge/TypeScript-3178C6?style=for-the-badge&logo=typescript&logoColor=white" alt="TypeScript" />
  <img src="https://img.shields.io/badge/ESLint-4B32C3?style=for-the-badge&logo=eslint&logoColor=white" alt="ESLint" />
  <img src="https://img.shields.io/badge/Tailwind%20CSS-06B6D4?style=for-the-badge&logo=tailwindcss&logoColor=white" alt="Tailwind%20CSS" />
  <img src="https://img.shields.io/badge/Sass-CC6699?style=for-the-badge&logo=sass&logoColor=white" alt="Sass" />
  <img src="https://img.shields.io/badge/Chart%20js-FF6384?style=for-the-badge&logo=chartdotjs&logoColor=white" alt="Chart%20js" />
  <img src="https://img.shields.io/badge/Sqlite-003B57?style=for-the-badge&logo=sqlite&logoColor=white" alt="Sqlite" />
  <img src="https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white" alt="JWT" />
  <img src="https://img.shields.io/badge/SignalR-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="SignalR" />
  <img src="https://img.shields.io/badge/Heroicons-8B5CF6?style=for-the-badge&logo=tailwindcss&logoColor=white" alt="Heroicons" />
  <img src="https://img.shields.io/badge/Node.js-339933?style=for-the-badge&logo=nodedotjs&logoColor=white" alt="Node.js" />
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Clean%20Architecture-informational?style=for-the-badge" alt="Clean Architecture" />
  <img src="https://img.shields.io/badge/CQRS-informational?style=for-the-badge" alt="CQRS" />
  <img src="https://img.shields.io/badge/i18n-pt--BR%20%7C%20en--US%20%7C%20es--ES-success?style=for-the-badge" alt="i18n" />
  <img src="https://img.shields.io/badge/Theme-Light%20%7C%20Dark-lightgrey?style=for-the-badge" alt="Light and dark theme" />
</p>

## Purpose of this repository

**Salary360** is a mature full-stack product (**.NET 10** + **Angular 22**) that gives every paycheck a plan: organize the month (gross → benefits/deductions → net), compare evolution and purchasing power, track expenses against that net, allocate reserves and investments, follow savings **goals**, manage a manual **investments** portfolio, and plan **financing** (simulate SAC × Price, compare bank proposals, contract and sync installments as fixed expenses).

At **v0.10.0** the product adds a declared **Financial profile** (`/financial-profile`) on top of **Alerts** and the financial **Dashboard** on `/`. Alerts remain persisted reminders with a lifecycle, a daily evaluation, in-app notifications and an optional daily e-mail.

- **Alerts** — `/alerts` center (list, filters, preferences) backed by `/api/alerts`. Attention rules stay in the dashboard `IAttentionProvider`s; alerts only persist, reconcile and deliver them;
- **Financial profile** — `/financial-profile` stores one declared profile per user (reserve months, savings rate, 50/30/20 or custom split, category groups, payday, projection defaults, privacy). Modules only read it; the app does not infer an investor profile;
- **Dashboard** — authenticated `/` with Month / Patrimony / Administration tabs; parallel `/api/dashboard/*` section endpoints; no `Dashboard.*` permission (each section uses the source module’s `View`); attention via Strategy providers (computed on read for the panel, persisted when evaluated as alerts);
- **Salaries** — monthly CRUD, live net with banker's rounding, evolution charts;
- **Expenses** — personal/system categories, fixed/variable items with recurrence, month summary vs net, copy between competences;
- **Allocations** — reserve/investment lines per competence, optional link from reserves to active goals and from investment lines to active investments;
- **Goals** — targets, contributions, pace/projection via `TimeProvider`, archive rules;
- **Investments** — manual portfolio (contributions/withdrawals, valuations, Modified Dietz returns, composition, projection), Destinação `InvestmentId` linking;
- **Financing** — SAC/Price simulator, multi-bank proposals, CET estimate, contract tracking, expense sync into `debts`;
- **Salary intelligence** — summary, series, IBGE/IPCA purchasing power, deterministic insights, OLS projection;
- **Platform** — Identity (confirm e-mail + resend), JWT + role permissions, SignalR notifications, profile/address, admin matrix, light/dark theme, i18n (pt-BR | en-US | es-ES);
- **Quality** — Clean Architecture + CQRS, ProblemDetails, FluentValidation, ESLint, `TreatWarningsAsErrors`, xUnit + Vitest, secrets outside the repo.

## What is included

| Area | Included |
| --- | --- |
| Architecture | Clean Architecture, DDD building blocks, CQRS (own lightweight dispatcher, no MediatR), IoC composition root, `TimeProvider` for clocks, centralized exception handling, structured JSON logging |
| Code organization | One type per file; interfaces in `Interfaces/` / `interfaces/`, enums in `Enums/` / `enums/`; HTTP contracts under `Contracts/Requests|Responses` |
| Domains | Dashboard (composed reads), Alerts (lifecycle, daily evaluation, preferences), Financial profile (declared targets and preferences), Salaries, Expenses (+ categories), Allocations, Goals (+ contributions), Investments (+ movements/valuations), Financing (plans/proposals/schedules), Salary intelligence (IPCA), Auth/Profile, Users/Roles, Notifications |
| Authentication | ASP.NET Core Identity, JWT Bearer, sign-up with **e-mail confirmation**, **resend**, lockout, rate limiting; failed confirmation delivery returns `503 email_delivery_failed` |
| Authorization | Roles `Admin` / `User` and **permissions** (`Resource.Action`) as role claims in the JWT, one policy per permission |
| User data | Display name, date of birth, phone, status (Active/Inactive), terms/privacy timestamps, profile picture URL, optional `UserAddress`, created/updated timestamps; profile screen and admin user list |
| Data | EF Core 10 + SQLite, migrations applied at startup, idempotent identity seed + Development sample data (salaries, expenses, allocations, goals, investments, financing, alerts, financial profile) |
| E-mail | `IEmailSender` (SMTP MailKit / Log), shared HTML confirmation template, optional daily alert digest in pt-BR / en-US / es-ES |
| Real time | SignalR hub `/hubs/notifications` (JWT query string), `INotificationPublisher`, Angular client with reconnect |
| Frontend | Angular 22 standalone (`.ts` / `.html` / `.scss`), signals + OnPush, Tailwind, Chart.js, custom form controls (no native date/select), ngx-toastr, ngx-translate, light/dark theme |
| Quality gates | `TreatWarningsAsErrors`, ESLint (`npm run lint`), Prettier, nullable + latest analysis level |
| Tests | xUnit unit + `WebApplicationFactory` integration tests (**110** `*Tests.cs` files); Angular Vitest (**84** `*.spec.ts` files) for services, guards, interceptors, dashboard and pages |
| Errors and security | RFC 9457 `ProblemDetails` with stable snake_case `code`s, FluentValidation on every command, rate limiting + Identity lockout, secrets in user-secrets |

## Repository layout

```text
Salary360/
├── Salary360Client/                 Angular 22 application
│   ├── public/i18n/                 pt-BR.json, en-US.json, es-ES.json
│   └── src/app/
│       ├── core/                    auth, API helpers, interceptors, language and theme services (each with interfaces/, enums/, constants/)
│       ├── layout/                  shell, sidebar, navbar, notification bell
│       ├── features/                auth, dashboard, alerts, financial-profile, home, admin, profile, salaries, evolution,
│       │                            salary-intelligence, expenses, allocations, goals, investments, financing
│       └── shared/                  icon (Heroicons), charts, allocation-bar, form controls (incl. amount-percent, duration, rate, tabs), modal, theme toggle, progress-bar, icon-picker
└── Salary360Server/
    ├── src/
    │   ├── Salary360.API/           controllers, JWT setup, CORS, rate limiting, exception handler
    │   ├── Salary360.Application/   commands, queries, handlers, validators, Interfaces/, Settings/
    │   ├── Salary360.Domain/        Entity, AggregateRoot, DomainException, Interfaces/
    │   ├── Salary360.Infrastructure/ EF Core + SQLite, Identity, JWT, e-mail, seed, Interfaces/, Enums/
    │   └── Salary360.IoC/           composition root (dependency registration)
    ├── scripts/                     setup-secrets.sh / setup-secrets.ps1 (user-secrets)
    ├── tests/
    │   ├── Salary360.UnitTests/
    │   └── Salary360.IntegrationTests/
    └── Salary360.slnx
```

Dependencies between layers: `API → Application, IoC` · `IoC → Application, Infrastructure, Domain` · `Infrastructure → Application, Domain` · `Application → Domain` · `Domain → (nothing)`.

Frontend and backend are independent and can be versioned and deployed separately.

## Requirements

- .NET SDK 10
- Node.js 22+ and npm

## Default users (development only)

After the backend starts, the seed creates two confirmed accounts (when their passwords are configured):

| Role | E-mail | Password |
| --- | --- | --- |
| Admin | `admin@salary360.local` | defined by you (see [Secrets](#secrets)) |
| User | `user@salary360.local` | defined by you (see [Secrets](#secrets)) |

No password is stored in the repository. The e-mails and profile data of the seed accounts live in `Salary360.API/appsettings.json` (`Seed:Admin` / `Seed:User`); the passwords come from user-secrets or environment variables. Without a password the seed skips that account and logs a warning.

## Sample data seed (Development only)

After identity seed, Development can load idempotent fictional sample data so every screen (lists, charts, salary intelligence) is usable without manual entry.

| Flow / entity | Seeded? | Notes |
| --- | --- | --- |
| Roles + permissions | Yes (`IdentitySeeder`) | Always at startup when roles are missing |
| Admin / User accounts | Yes (`IdentitySeeder`) | Requires configured passwords |
| User addresses | Yes (with identity users) | From `Seed:*:Address` |
| Salaries (`SalaryRecord` / `SalaryItem`) | Yes (`SalarySampleDataSeeder`) | Medium/large: continuous history from **2010-01** (user) / **2018-01** (admin) to current competence, with a few intentional gap months; small keeps ~12 months |
| Expenses (`ExpenseCategory` / `Expense`) | Yes (`ExpensesSampleDataSeeder`) | Same month span as salaries; default categories; fixed series (rent/streaming); variables; paid mix; over-net month; gap month without salary; max amount + max notes; education series; never future competences |
| Allocations (`SalaryAllocation` / `AllocationLine`) | Yes (`AllocationsSampleDataSeeder`) | One allocation per seeded salary month (user full span; admin up to 24); reserve + investment lines that grow over the years; runs before goals |
| Goals (`Goal` / `GoalContribution`) | Yes (`GoalsSampleDataSeeder`) | Long-running emergency/property goals with monthly deposits from ~2010/2012; travel/completed/archived/overdue/empty variants; withdrawal; links into recent Destinação reserves |
| Investments (`Investment` / movements / valuations) | Yes (`InvestmentsSampleDataSeeder`, order 45) | ~6 holdings with histories from ~2010–2018 through current competence; monthly contributions/valuations; withdrawals; archived crypto; Destinação `InvestmentId` links |
| Financing (`FinancingPlan` / proposals / extras) | Yes (`FinancingSampleDataSeeder`, order 50) | Simulation plans + contracted home loan from **2018** and vehicle loan from **2015** (extras + synced installment expenses), stress/linked plans; smaller admin set |
| Salary intelligence | Computed | Fed by the long salary sample history; IPCA comes from IBGE at runtime |
| Alerts (`UserAlert` / `AlertPreference`) | Yes (`AlertsSampleDataSeeder`, order 60) | Evaluates the sample user once and adds fixed read/snoozed/dismissed/resolved rows; no SignalR and no e-mail |
| Financial profile (`FinancialProfile` / `CategoryBudgetGroup`) | Yes (`FinancialProfileSampleDataSeeder`, order 70) | Test user only: 50/30/20, 6 reserve months, 20% savings, some default categories grouped and some left unclassified. Admin stays without a row so the default state remains visible |
| Notifications | No | Ephemeral SignalR messages |

Configuration under `Seed:SampleData`:

| Key | Default | Purpose |
| --- | --- | --- |
| `Enabled` | `false` in `appsettings.json`; `true` in `appsettings.Development.json` | Master switch |
| `Volume` | `medium` | `small` (~12 months); `medium`/`large` fill from **2010** (user) / **2018** (admin) through the current competence across salaries, expenses and allocations |

Rules:

- Runs only in **Development** and only when `Seed:SampleData:Enabled` is true. Never in Production or Testing (integration tests create their own salaries).
- Idempotent by natural key `(UserId, Year, Month)`: a second startup creates nothing new.
- Deterministic (`Random` with a fixed seed; competences relative to the current UTC month, never in the future).
- Creates data through domain constructors (same validations as the API). Does not seed IPCA or other external data.
- Logs only counts (created / skipped), never personal or sensitive values.

### Adding sample data for a new flow

1. Create `<Flow>SampleDataSeeder` implementing `ISampleDataSeeder` (`Order`, `SeedAsync`) under `Salary360.Infrastructure/Seed/`.
2. Register it in `DependencyInjection` next to `SalarySampleDataSeeder`.
3. Update the inventory table in this section and keep the seeder Development-gated via the orchestrator.

## Secrets

Nothing sensitive is committed: `Jwt:Secret`, `Seed:Admin:Password`, `Seed:User:Password` and `Email:Password` are empty in every `appsettings*.json`. The API has a `UserSecretsId`, so in `Development` they are read from the .NET user-secrets store on your machine.

```bash
cd Salary360Server
./scripts/setup-secrets.sh          # Windows: ./scripts/setup-secrets.ps1
```

The script generates a random `Jwt:Secret` and asks for the two seed passwords (empty input generates a random one that is printed once). The equivalent manual commands:

```bash
dotnet user-secrets set "Jwt:Secret" "<random 32+ characters>" --project src/Salary360.API
dotnet user-secrets set "Seed:Admin:Password" "<password>" --project src/Salary360.API
dotnet user-secrets set "Seed:User:Password" "<password>" --project src/Salary360.API
dotnet user-secrets list --project src/Salary360.API
```

Outside `Development`, use environment variables with the same names (`Jwt__Secret`, `Seed__Admin__Password`, `Email__Password`, ...); `Salary360Server/.env.example` lists them without values. The application refuses to start without a valid `Jwt:Secret`. The `.gitignore` already excludes `.env*`, `secrets.json`, `*.db` and certificates. If the API runs behind a trusted reverse proxy, set `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` so the rate limiter sees the real client IP. The Angular app holds no secrets, only the public API URL.

## Getting started

### Backend

Configure the [secrets](#secrets) once, then:

```bash
cd Salary360Server
dotnet restore
dotnet build
dotnet run --project src/Salary360.API      # http://localhost:5080  (opens Swagger UI at /swagger)
```

In `Development`, Swagger UI is available at `http://localhost:5080/swagger`. To call protected endpoints, sign in with `POST /api/auth/login` using one of the [seed accounts](#default-users-development-only), click **Authorize** and paste the returned `accessToken`.

In `Development`, the e-mail provider is `Log`: the confirmation e-mail (with its link) is written to the console instead of being sent, so the whole flow works without an SMTP server. The seed accounts are listed in [Default users](#default-users-development-only).

### Frontend

```bash
cd Salary360Client
npm install
npm start          # http://localhost:4200
npm run build
npm run lint
```

## Theme and internationalization

- **Theme:** `ThemeService` toggles the `dark` class on `<html>` (Tailwind `dark:` variant). The choice is stored in `localStorage`; on the first visit the operating system preference is used. The toggle is in the toolbar of every screen and the Chart.js legend follows the theme.
- **Languages:** `pt-BR`, `en-US`, `es-ES` in `Salary360Client/public/i18n/`. The app waits for the selected language to load before rendering, so translation keys are never shown. Every visible text, validation message and API error (including ASP.NET Identity errors, mapped by code under `errors.identity.*`) comes from these files. The product description key is `app.description`.

## Application shell and real-time notifications

- **Layout:** after sign-in every page renders inside `Shell`: a **sidebar** (navigation, role-aware, **expandable/collapsible** to an icon-only rail on desktop with the choice persisted, drawer on mobile) and a **navbar** (sidebar toggle button, notification bell, theme toggle, language selector, user and sign-out). Auth screens stay outside the shell. Add menu entries in `layout/sidebar.ts` (`NAV_ITEMS`).
- **Icons:** [Heroicons](https://heroicons.com) (the Tailwind CSS icon set, outline 24) through the `<app-icon name="bell" />` component. Add an icon by copying its SVG path(s) into `shared/icon-paths.ts`.
- **Notifications (SignalR):** the backend publishes through `INotificationPublisher` (`SendToUserAsync`, `BroadcastAsync`); the API implements it with `IHubContext<NotificationsHub>`. Users are targeted by the JWT `sub` claim. The browser cannot set headers on WebSockets, so the hub accepts the JWT as the `access_token` query string. The Angular `NotificationService` connects when the shell opens, disconnects when it closes, keeps the list and the unread counter as signals, and the bell shows them. Notification texts are translated by `type` (`notifications.types.<type>.title|message`), falling back to the text sent by the server. On the Dashboard **Administration** tab, **Send test notification** exercises the whole path.

## Permissions per role

Permissions follow the `Resource.Action` format and live in `AppPermissions` (Application layer). The seed creates the roles and keeps their permissions in sync (adds missing ones, removes obsolete ones).

| Resource | Action | Admin | User |
| --- | --- | :---: | :---: |
| Profile | View, Update | ✔ | ✔ |
| Users | View, Create, Update, Delete | ✔ | ✘ |
| Roles | View, Create, Update, Delete | ✔ | ✘ |
| Salaries | View, Create, Update, Delete | ✔ | ✔ |
| Expenses | View, Create, Update, Delete | ✔ | ✔ |
| Allocations | View, Create, Update, Delete | ✔ | ✔ |
| Goals | View, Create, Update, Delete | ✔ | ✔ |
| Investments | View, Create, Update, Delete | ✔ | ✔ |
| Financing | View, Create, Update, Delete | ✔ | ✔ |
| Alerts | View, Update | ✔ | ✔ |
| FinancialProfile | View, Update | ✔ | ✔ |

At login the API returns `roles` and `permissions`, and the JWT carries one `permission` claim for each. Controllers use `[Authorize(Policy = AppPermissions.Users.View)]`; the Angular app uses `permissionGuard` and `AuthService.hasPermission(...)`. The admin screen (`/admin`) shows the roles/permissions matrix, editable only by users with `Roles.Update` (the `Admin` role is locked; changes apply at the next login). **`IdentitySeeder` keeps role permission claims in sync on every startup** (adds missing ones, removes obsolete ones). After pulling new permissions, restart the API and sign in again so the JWT picks them up. There is **no `Dashboard.*` permission**: `/` requires authentication only; each financial section is omitted in the UI and returns `403` on its API when the source module’s `View` is missing. The Administration tab on `/` (user cards, user list, test notification) still requires `Users.View`. The app uses a custom thin scrollbar in both themes. To add a resource, add its constants and the role mapping in `AppPermissions`, then protect your endpoints with the matching policy.

## User experience features

- **Remember me:** the login checkbox keeps the session in `localStorage` and remembers the e-mail (never the password). Unchecked, the session lives in `sessionStorage`.
- **Inactive accounts:** an inactive user cannot sign in (`403` with code `user_inactive`, shown as a toast). Each request also checks that the token's user still exists and is active, so deactivated or deleted users are rejected (401) and the client signs out.
- **Dashboard (`/`):** financial month panel with competence navigation (`?tab=&year=&month=`). **Month** tab: KPIs (net, expenses + committed %, planned savings, free with Balanced/Surplus/Deficit seal), Destinação bar, cash flow for the profile window (3, 6 or 12 months, default 6; gaps as `null`), expenses by category (top 5 + Other), upcoming dues, attention points, and a profile-targets card when `FinancialProfile.View` is present. **Patrimony & goals** tab: closest goals, contracted financing, investments (estimated labels when valued from cost), informative net-worth estimate (`investments current + goals saved − financing outstanding`; financed assets are not included). **Administration** tab (`Users.View`): user stat cards, user list, send test notification. Without a salary for the selected month, a **Getting started** wizard replaces empty charts (Salaries → Expenses → Allocations → Goals), each step gated by module permission. Sections load in parallel with isolated skeleton/error/empty/success; failed sections do not break others. Attention items on the panel are computed on read by `IAttentionProvider` implementations (Strategy), capped at 8. The same providers feed persisted alerts when `AttentionPurpose` is `Alerts` (wait-day gates apply only then). The attention card links to `/alerts`. Upcoming dues: unpaid expenses with `DueDay` clamped via `Expense.ResolveDueDay` between today and today+days (default 15), plus overdue unpaid in the current competence; contracted financing installments for the current competence appear without a day (model stores competence only). All `/api/dashboard/*` responses send `Cache-Control: private, no-store`.
- **Alerts:** `/alerts` (`Alerts.View` to open, `Alerts.Update` to change state or preferences). Tabs: alerts and preferences. Status is derived from dates (`ReadAtUtc`, `SnoozedUntilUtc`, `DismissedAtUtc`, `ResolvedAtUtc`), not a stored enum. Reconciliation is by `ReferenceKey` (unique per user): a new condition creates an alert, a continuing one updates params and severity, a gone one is resolved, a return after resolve reopens the same row and notifies only after `ReopenCooldownHours` (24). A dismissed key is not recreated until the key changes (monthly keys come back next month). Snooze is 1, 3, 7 or 30 days. `POST /api/alerts/evaluate` is limited to one call per `EvaluateNowCooldownSeconds` (60) and returns `429` `evaluate_too_soon` with `retryAfterSeconds`. The sidebar badge uses `GET /api/alerts/summary`. SignalR types `alert.created` and `alert.summary` refresh the badge and raise a toast that opens `/alerts`. In-app notifications are only for new Warning/Critical items, at most `MaxNotificationsPerRun` (5) per run; above that a single summary is sent. The daily `AlertEvaluationWorker` wakes hourly and runs once per UTC day at `Alerts:EvaluationHourUtc` (default 11). It is off when `Alerts:Enabled` is false and in the `Testing` environment. One user failure does not stop the batch. Optional e-mail is at most one digest per user per day, with category counts only (no amounts, no institution names) and a link to preferences. Closed alerts older than `RetentionDays` (90) are deleted. Sample data: `AlertsSampleDataSeeder` (Development, after the other seeds) evaluates the sample user once and adds fixed read/snoozed/dismissed/resolved rows; it does not publish SignalR or send e-mail.
- **Profile:** `/profile` is a single tabbed card (Personal data, Address, Account). Personal data and Address are editable; Account shows e-mail-bound info, roles, status and dates. Read-only fields are rendered as disabled (dashed, greyed) inputs.
- **Financial profile:** `/financial-profile` (`FinancialProfile.View` to open, `FinancialProfile.Update` to save). One row per user. A GET with no row returns defaults and `isDefault: true` without writing. PUT creates or updates; DELETE removes the row and the category groups and is idempotent. Targets are emergency-reserve months, an optional emergency goal, a savings rate and either the fixed 50/30/20 model or custom percents that must sum to 100. Categories are grouped as needs or wants; future is the planned reserve plus investment from Destinação, not a category group. Preferences cover payday (the existing missing-salary alert waits until that day, clamped to the month length), the investment projection horizon and optional annual rate, the dashboard cash-flow window, a privacy switch and private notes. Indicators (reserve months, savings rate, model adherence) are calculated on read and omitted when the caller cannot view the source module. A ±2 percentage-point band marks adherence. The screen states that these are declared targets and the app does not recommend products. Privacy replaces displayed money with `••••` across the financial modules. Destinação shows the reference band beside the summary. The investment projection opens with the profile horizon and rate when a rate is saved.
- **Form components (Tailwind, no native pickers):** `app-date-picker` (typed mask by language, `dd/mm/yyyy` or `mm/dd/yyyy`, plus a calendar with month and year navigation and min/max), `app-month-year-picker` (competence `{ year, month }`, blocks future months), `app-money-input` (BRL numeric value with locale-aware display), `app-amount-percent-input` (absolute or % of a base), `app-duration-input` (years/months), `app-rate-input` (monthly/annual %), `app-tabs`, `app-select` (searchable dropdown with optional flags, also used for the language switcher and the address country), and `app-phone-input`. Every input has a placeholder and a `maxlength`; required labels show a red asterisk and optional ones an "(optional)" tag.
- **Salaries:** `/salaries` lists monthly records; `/salaries/new` and `/salaries/:id` create or edit gross amount, optional notes and up to 50 benefit/deduction items; live net summary uses banker's rounding to 2 decimals (same as the API). Net may be negative (UI warns; API accepts). Unique competence per user (`UserId` + year + month); duplicate create returns `409`.
- **Evolution:** `/evolution` charts net and gross over time (`mode=month` for the same month across years, `mode=year` for yearly aggregates). Years without data are chart gaps (`null`, not zero). Stat cards show max net, min net and percent change between the first and last point with data.
- **Salary intelligence:** `/salary-intelligence` turns the authenticated user's `SalaryRecord` history into indicators, IPCA purchasing-power comparison, deterministic insights and OLS projection estimates. Five independent API sections load in parallel (summary, series, purchasing power, insights, projection) with skeleton / error / empty / insufficient-data states. Filters use competence range (`yyyy-MM`) and basis (`Net` default or `Gross`). Nothing is persisted: the API recalculates on every request; the client reloads after salary create/update/delete via `SalaryService.changed$`.
- **Expenses:** `/expenses` manages the competence month (prev/next + month-year picker): summary cards (net, total expenses, committed %, available — available turns red when negative), doughnut by category, stacked fixed×variable bars (last 12 months from `/api/expenses/series`), filters, and a compact scrollable list. Without a salary for the competence, net/available show "—" with a link to create one. `/expenses/categories` manages personal and system categories (`SystemKey`: housing, food, transport, health, education, leisure, subscriptions, taxes, debts, other); empty state can call `POST /api/expense-categories/defaults`. Expenses support unique or monthly recurrence (`SeriesId`); updates/deletes take `scope=This|ThisAndFollowing|All` (competence changes only with `This`). `POST /api/expenses/copy` copies from another month (optional fixed-only), skipping same name+category. Month summary (`GET /api/expenses/summary`) uses the existing `SalaryRecord.NetAmount` for the same year/month — it does not recalculate net with another rule. Max 100 categories/user, 200 expenses/user/month; future competence up to 60 months ahead.
- **Allocations (Destinação):** `/allocations` edits the monthly salary allocation (`GET/PUT /api/allocations`, `POST /api/allocations/copy`). Lines are `Reserve` or `Investment` (`decimal(18,2)`). Optional `GoalId` on **Reserve** lines links to an active, non-completed goal; optional `InvestmentId` on **Investment** lines links to an active (non-archived) investment of the same user. Cross-type links are rejected (`link_requires_reserve` / `link_requires_investment`). Summary returns both ids and names. Copy keeps still-valid links and drops the rest. Deleting a goal or investment clears the matching FK (`DeleteBehavior.SetNull`) and returns `unlinkedAllocationLines`.
- **Goals:** `/goals` and `/goals/:id` (`/api/goals`). Saved amount is **derived** (`InitialAmount + deposits − withdrawals`), never persisted. Progress, months remaining (inclusive, min 1), required per month (`Money.Round` / banker's rounding), pace (`Completed` / `Overdue` / `Ahead` / `OnTrack` / `Behind` with a single 2% target tolerance), and completion projection (estimate from the last ≤3 months with net movement) are calculated in Application services using `TimeProvider` for the current competence. Contributions are per competence, not future; archived goals reject new launches (`409 goal_archived`); withdrawals cannot leave saved below zero (`422 insufficient_saved`). Max 100 goals/user and 1.000 contributions/goal. List items expose planned/contributed/pending for the current month from linked allocation reserve lines. Permissions: contributions use `Goals.Update`.
- **Investments:** `/investments` and `/investments/:id` (`/api/investments`). Manual portfolio without live quotes: register holdings, contributions and withdrawals, and monthly market valuations. Net invested, current value, result and return are derived; without a valuation the current value equals net invested (`isEstimatedFromCost`). Monthly return uses a **Modified Dietz** approximation (mid-period flows). Portfolio overview covers composition by class/type, holdings shares, insights (`portfolio_concentration`, `single_class_portfolio`, `no_contribution_this_month`, `contribution_below_planned`, `contribution_streak`, `negative_month_return`), series, and optional **real return** in the result card when IBGE IPCA is available (UI shows a discreet notice when `inflationAvailable` is false; the rest of the page still loads). Projection reuses `IRateCalculator` (annual → monthly) and is always labelled as an estimate — not a recommendation. List/detail expose planned/contributed/pending from linked Destinação investment lines. Archived holdings reject movements/valuations (`409 investment_archived`); withdrawals cannot exceed known balance (`422 insufficient_balance`). Max 100 investments/user. Permissions: movements and valuations use `Investments.Update`.
- **Financing:** `/financing` (overview + plans), `/financing/simulator`, `/financing/plans/:id` (`/api/financing`). Simulate SAC and/or Price with insurance, fixed fee, costs and extra amortizations (`ReduceTerm` / `ReduceInstallment`). Estimated CET is the annualized IRR of the cash flow (liberated amount vs total installments) and is always labelled as an estimate that may differ from the bank’s official CET — the app never invents market rates. Plans hold user-entered bank proposals (ranked by CET and total cost), optional down-payment goal link, contract (immutable terms; name/notes only), schedule, performed extras, and idempotent sync of upcoming fixed expenses into the `debts` system category (up to 60 months ahead; past and already-paid expenses are not changed). Installments with competence ≤ current (`TimeProvider`) are treated as paid (documented on the tracking tab). Limits and suggested cost keys come from non-secret `FinancingSettings` in `appsettings.json`.
- **Masks and limits:**
 postal codes are masked per selected country (e.g. `00000-000` for BR, `00000-0000` for US, `A0A 0A0` for CA) and validated for completeness; the phone mask and the maximum number of digits follow the selected country.
- **International phone input:** a country selector (flag, name, dialing code, searchable) applies the correct mask per country with `libphonenumber-js`; the value is stored in E.164 (e.g. `+5581999990001`). Flags come from `flag-icons` (4x3 SVGs copied as assets).
- **Error pages:** `/error/403`, `/error/404`, `/error/500` (and a generic one). Unknown routes go to 404, missing permission to 403, and server failures to 500.
- **Loading:** `app-spinner` is used in a global route-loading overlay, inside submit buttons, in pages that fetch data, and in the `index.html` boot screen.
- **Birthday:** on the user's birthday, a confetti and cake animation is shown once per day and a cake icon stays in the navbar (click it to replay). To try it, set your date of birth to today on the profile screen.

> **Database note:** the schema is applied with EF Core migrations (`DatabaseInitializer` → `MigrateAsync`). After pulling new migrations (for example `AddInvestments` / Destinação `InvestmentId`), restart the API so they apply. **`IdentitySeeder` syncs Investments (and Financing) permissions on startup**; sign in again so the JWT picks them up. For a full reseed of sample data, delete `salary360.db` or use the admin matrix for permissions only.

## Running the tests

```bash
cd Salary360Server && dotnet test        # unit + integration tests (incl. alerts reconciliation, worker, AlertsFlowTests)
cd Salary360Client && npm test           # Angular Vitest specs (incl. alerts center, routes, notifications)
cd Salary360Client && npm run lint       # ESLint (angular-eslint)
```

Backend builds treat warnings as errors (`TreatWarningsAsErrors`). Integration tests start the API in `Testing` with a temporary SQLite file, a fake e-mail sender and in-memory secrets, so they never read your user-secrets or hit real SMTP/IBGE. The counts above are file inventories from the repository; they are not a claim that a particular test run passed.

## Errors, validation and rate limiting

Every error response is an RFC 9457 `ProblemDetails` JSON with `status`, `title`, a stable snake_case `code`, `traceId` and, for validation, `errors` (field to list of codes). The API never sends texts meant for end users: the Angular `errorInterceptor` translates the `code` into the user's language and picks the proper feedback.

| Status | `code` | Frontend feedback |
| --- | --- | --- |
| 400 | `validation_failed` | Messages under each invalid input plus one warning toast |
| 401 | `invalid_credentials` | Message in the form and an error toast; a 401 in an authenticated call logs out with an info toast |
| 403 | `email_not_confirmed` | Offer to resend the confirmation link |
| 403 | `user_inactive`, `account_locked` | Error toast (locked accounts show the time to wait) |
| 403 | `forbidden` | `/error/403` on navigation, warning toast on actions |
| 404 | `not_found` | `/error/404` on navigation, warning toast on actions |
| 409 | `conflict` | Warning toast (e.g. e-mail already registered) |
| 422 | e.g. `cannot_deactivate_self` | Warning toast |
| 429 | `too_many_requests` | Warning toast, login button disabled with a countdown (`Retry-After`) |
| 503 | `email_delivery_failed` | Account may already exist; offer to resend the confirmation link |
| 5xx | `internal_error` | Generic error toast (and `/error/500` on navigation); details only in the logs |

**Validation:** the Angular forms validate for convenience, but FluentValidation validates every command and DTO on the server before its handler runs, so requests that bypass the UI are rejected with the same limits (lengths, e-mail, password policy, E.164 phone, http(s) picture URL, birth date, consents, country code).

**Rate limiting** (`RateLimiting` section): login allows **3 attempts per 5 minutes per IP + e-mail** (the 4th gets `429` with `Retry-After`) and 20 per 5 minutes per IP; sign-up, confirmation and resend allow 5 per 10 minutes per IP; every other call is limited to 100 per minute per user or IP. `POST /api/alerts/evaluate` has its own window: 1 request per `Alerts:EvaluateNowCooldownSeconds` (default 60) per user, with code `evaluate_too_soon`. Identity also locks an account for 5 minutes after 3 wrong passwords (`403 account_locked`).

## Authentication flow

1. `POST /api/auth/register` creates the account with the `User` role and an **unconfirmed** e-mail, then sends the confirmation e-mail. It does not return a token.
2. The e-mail link points to the Angular app (`{Client:BaseUrl}/confirm-email?userId=…&token=…`), which calls `POST /api/auth/confirm-email`.
3. `POST /api/auth/login` works only for confirmed e-mails. Otherwise it answers `403` with `code: "email_not_confirmed"` and the login screen offers to resend the link.
4. `POST /api/auth/resend-confirmation` sends a new link. It **always answers `202`**, whether or not the e-mail exists or is already confirmed, so it cannot be used to discover registered users. A minimum interval between resends and IP rate limiting apply.

The confirmation token is valid for 24 hours.

| Method | Route | Access | Description |
| --- | --- | --- | --- |
| POST | `/api/auth/register` | Public | Sign-up and confirmation e-mail (`201`) |
| POST | `/api/auth/confirm-email` | Public | Activates the account (`userId`, `token`) |
| POST | `/api/auth/resend-confirmation` | Public | Sends a new link (always `202`) |
| POST | `/api/auth/login` | Public | Returns a JWT with the user roles |
| GET | `/api/auth/me` | Bearer + `Profile.View` | Profile of the authenticated user |
| PUT | `/api/auth/me` | Bearer + `Profile.Update` | Updates name, date of birth, phone, profile picture URL and address (`null` removes the address) |
| GET | `/api/users` | Bearer + `Users.View` | Lists users |
| GET | `/api/roles` | Bearer + `Roles.View` | Lists roles with their permissions |
| PUT | `/api/users/{id}/status` | Bearer + `Users.Update` | Activates or deactivates a user (you cannot deactivate yourself) |
| PUT | `/api/roles/{name}/permissions` | Bearer + `Roles.Update` | Replaces the permissions of a role (the `Admin` role is locked) |
| POST | `/api/notifications/test` | Bearer | Pushes a test notification to the caller through SignalR |
| GET | `/api/dashboard/availability` | Bearer | Which sections the user can see + `hasSalary` for the competence |
| GET | `/api/dashboard/summary` | Bearer + `Salaries.View` | Month KPIs; other modules embedded only with their `View` |
| GET | `/api/dashboard/cash-flow` | Bearer + `Salaries.View` | Up to 24 months of net / expenses / planned savings / free (`null` gaps) |
| GET | `/api/dashboard/expenses-by-category` | Bearer + `Expenses.View` | Top N categories + Other |
| GET | `/api/dashboard/goals` | Bearer + `Goals.View` | Active goals nearest deadline (limit 1–10) |
| GET | `/api/dashboard/financing` | Bearer + `Financing.View` | Contracted plans: outstanding, month installment, % of net, estimated end |
| GET | `/api/dashboard/investments` | Bearer + `Investments.View` | Portfolio totals, result, composition by class |
| GET | `/api/dashboard/upcoming` | Bearer + `Expenses.View` | Upcoming/overdue dues (+ financing installments when `Financing.View`) |
| GET | `/api/dashboard/attention` | Bearer | Attention items from providers (each provider checks its module permission) |
| GET/POST | `/api/expense-categories` | Bearer + `Expenses.*` | List/create categories; `POST .../defaults` seeds system keys |
| PUT/DELETE | `/api/expense-categories/{id}` | Bearer + `Expenses.Update\|Delete` | Update or delete a category |
| GET/POST | `/api/expenses` | Bearer + `Expenses.*` | List (filters + paging) / create; `GET .../summary`, `GET .../series`, `POST .../copy` |
| GET/PUT/DELETE | `/api/expenses/{id}` | Bearer + `Expenses.*` | Own expense; PATCH paid; delete/update with `scope` for series |
| GET/PUT | `/api/allocations` | Bearer + `Allocations.*` | Monthly allocation; `POST .../copy` |
| GET/POST | `/api/goals` | Bearer + `Goals.*` | List/create goals; detail, archive, contributions under `/api/goals/{id}/...` |
| GET | `/api/investments` | Bearer + `Investments.View` | Paged list (`status`, `type`, `class`, paging) |
| GET | `/api/investments/overview` | Bearer + `Investments.View` | Portfolio totals, composition, holdings, insights, optional real return |
| GET | `/api/investments/series` | Bearer + `Investments.View` | Portfolio value series by competence range |
| GET | `/api/investments/projection` | Bearer + `Investments.View` | Forward projection (estimate; not a recommendation) |
| GET/POST | `/api/investments/{id}` | Bearer + `Investments.*` | Detail / create; PUT/DELETE update/delete (`unlinkedAllocationLines`) |
| PATCH | `/api/investments/{id}/archived` | Bearer + `Investments.Update` | Archive / unarchive |
| GET/POST/PUT/DELETE | `/api/investments/{id}/movements[...]` | Bearer + `Investments.View\|Update` | Contributions and withdrawals |
| GET/PUT/DELETE | `/api/investments/{id}/valuations[...]` | Bearer + `Investments.View\|Update` | Monthly market valuations (replace same competence) |
| POST | `/api/financing/simulate` | Bearer + `Financing.View` | SAC/Price simulation, CET estimate, comparison, insights (no persistence) |
| GET | `/api/financing/asset-profiles` | Bearer + `Financing.View` | Term limits and suggested cost keys per asset type |
| GET | `/api/financing/overview` | Bearer + `Financing.View` | Outstanding balance, next installments, % of net |
| GET/POST | `/api/financing/plans` | Bearer + `Financing.*` | List/create plans |
| GET/PUT/DELETE | `/api/financing/plans/{id}` | Bearer + `Financing.*` | Plan detail/update/delete (`200` with `unlinkedExpenses`; FK `SetNull` on linked expenses) |
| POST/PUT/DELETE | `/api/financing/plans/{id}/proposals[...]` | Bearer + `Financing.Update` | Bank proposals (`409 plan_contracted` when contracted) |
| GET | `/api/financing/plans/{id}/comparison` | Bearer + `Financing.View` | Ranking by CET/total cost, down-payment scenarios |
| GET | `/api/financing/plans/{id}/down-payment-funding` | Bearer + `Financing.View` | Goal saved/gap/pace for planned down payment |
| POST/DELETE | `/api/financing/plans/{id}/contract` | Bearer + `Financing.Update` | Contract / cancel (`422 proposal_required`) |
| GET | `/api/financing/plans/{id}/schedule` | Bearer + `Financing.View` | Paged amortization schedule (page size ≤ 120) |
| GET | `/api/financing/plans/{id}/status` | Bearer + `Financing.View` | Contracted tracking (`409` if not contracted) |
| POST/DELETE | `/api/financing/plans/{id}/extra-payments[...]` | Bearer + `Financing.Update` | Performed extra amortizations |
| POST | `/api/financing/plans/{id}/sync-expenses` | Bearer + `Financing.Update` | Idempotent fixed `debts` expenses for upcoming instalments |
| POST | `/api/salaries` | Bearer + `Salaries.Create` | Creates a salary for a competence (`201` + Location); `409` if the month already exists |
| GET | `/api/salaries` | Bearer + `Salaries.View` | Paged list (`year`, `page`, `pageSize` ≤ 50), newest competence first |
| GET | `/api/salaries/evolution` | Bearer + `Salaries.View` | Chart series (`mode=Month\|Year`, `month`, `fromYear`, `toYear`; gaps as `null`) |
| GET | `/api/salaries/{id}` | Bearer + `Salaries.View` | Own salary only (`404` for another user's id) |
| PUT | `/api/salaries/{id}` | Bearer + `Salaries.Update` | Replaces details and items (`409` on competence conflict) |
| DELETE | `/api/salaries/{id}` | Bearer + `Salaries.Delete` | Deletes own salary (`204`) |
| GET | `/api/salary-intelligence/summary` | Bearer + `Salaries.View` | Current totals and period variation (`from`, `to`, `basis`); `hasEnoughData` needs ≥ 2 records |
| GET | `/api/salary-intelligence/series` | Bearer + `Salaries.View` | Month-by-month points with MoM variation (gaps omitted from the series) |
| GET | `/api/salary-intelligence/purchasing-power` | Bearer + `Salaries.View` | Nominal vs IPCA / real gain; `inflationAvailable`, `isStale`, `inflationCoverage` |
| GET | `/api/salary-intelligence/insights` | Bearer + `Salaries.View` | Up to 8 insight codes + params (translated on the client) |
| GET | `/api/salary-intelligence/projection` | Bearer + `Salaries.View` | Estimated scenarios (`horizon` 3\|6\|12); needs ≥ 6 records; `disclaimerCode=projection_estimate` |
| GET | `/api/alerts` | Bearer + `Alerts.View` | Paged alert list (status/category/severity filters) |
| GET | `/api/alerts/summary` | Bearer + `Alerts.View` | Unread / active counts for the sidebar badge |
| GET | `/api/alerts/preferences` | Bearer + `Alerts.View` | In-app and e-mail preference flags |
| PUT | `/api/alerts/preferences` | Bearer + `Alerts.Update` | Updates alert preferences |
| POST | `/api/alerts/{id}/read` | Bearer + `Alerts.Update` | Marks one alert as read |
| POST | `/api/alerts/read-all` | Bearer + `Alerts.Update` | Marks all open alerts as read |
| POST | `/api/alerts/{id}/dismiss` | Bearer + `Alerts.Update` | Dismisses an alert |
| POST | `/api/alerts/{id}/restore` | Bearer + `Alerts.Update` | Restores a dismissed alert |
| POST | `/api/alerts/{id}/snooze` | Bearer + `Alerts.Update` | Snoozes for 1, 3, 7 or 30 days |
| POST | `/api/alerts/evaluate` | Bearer + `Alerts.Update` | On-demand evaluation (`429 evaluate_too_soon` when within cooldown; rate limit `alerts-evaluate`) |
| GET | `/api/profile` | Bearer + `FinancialProfile.View` | Declared financial profile (`isDefault: true` when no row) |
| PUT | `/api/profile` | Bearer + `FinancialProfile.Update` | Creates or updates the financial profile |
| DELETE | `/api/profile` | Bearer + `FinancialProfile.Update` | Removes the profile and category groups (idempotent) |
| GET | `/api/profile/indicators` | Bearer + `FinancialProfile.View` | Reserve / savings / model-adherence indicators (omits modules the caller cannot view) |
| WS | `/hubs/notifications` | Bearer | SignalR hub; clients receive `ReceiveNotification` |
| GET | `/health` | Public | Health check |
| GET | `/swagger` | Public (Development) | Swagger UI, with an **Authorize** button for the JWT |
| GET | `/openapi/v1.json` | Public (Development) | OpenAPI document |

## Configuration

Main settings in `Salary360.API/appsettings.json`:

| Section | Purpose |
| --- | --- |
| `Project` | Project name and description (used in the OpenAPI document) |
| `ConnectionStrings:DefaultConnection` | SQLite database |
| `Jwt` | `Issuer`, `Audience`, `ExpirationMinutes`; `Secret` (minimum 32 characters) comes from user-secrets |
| `RateLimiting` | `LoginPermitLimit`, `LoginWindowMinutes`, `LoginIpPermitLimit`, `RegisterPermitLimit`, `RegisterWindowMinutes`, `ApiPermitLimit` |
| `Client:BaseUrl` | URL of the Angular app, used to build the e-mail links |
| `Email` | `Provider` (`Log` or `Smtp`), `Host`, `Port`, `Username`, `FromAddress`, `FromName`, `ResendIntervalSeconds` |
| `Seed` | E-mail, display name, password, date of birth, phone (E.164), profile picture URL and address (`Address` section) of the Admin and User accounts; both are created active with terms and privacy policy accepted. `SampleData:Enabled` / `SampleData:Volume` control Development-only fictional domain data (see [Sample data seed](#sample-data-seed-development-only)) |
| `Cors:AllowedOrigins` | Origins allowed to call the API |
| `Ibge` | Official IPCA SIDRA client: `BaseUrl`, `Table` (`1737`), `Variable` (`2266`), `CacheHours` (12), `StaleCacheHours` (168), `TimeoutSeconds` (10). Not secret. |
| `Alerts` | `Enabled`, `EvaluationHourUtc`, `BatchSize`, `MaxNotificationsPerRun`, `RetentionDays`, `ReopenCooldownHours`, `EvaluateNowCooldownSeconds`, `MaxActivePerUser`, `MaxRunMinutes`. Not secret; the daily worker is off when `Enabled` is false or the environment is `Testing`. |
| `Financing` | Per asset type (`Property` / `Vehicle` / `Other`): `MaxTermMonths`, `SuggestedCostKeys`; plus limits (`MaxPlansPerUser`, `MaxProposalsPerPlan`, `MaxCostsPerProposal`, extras caps, rate/insurance ceilings, `RecommendedIncomeCommitmentPercent`, `MaxScenarioPoints`). Not secret; validated on startup. |

**Secrets never go in source control.** Provide `Jwt__Secret`, `Email__Password`, `Seed__Admin__Password` and `Seed__User__Password` through environment variables or user-secrets. Outside `Development`, the application does not start without a JWT secret, and a seed account is skipped when its password is empty.

### Investments calculations

- **Net invested:** contributions − withdrawals (`Money.Round`). **Current value:** latest valuation market value, or net invested when none exists (`isEstimatedFromCost`). **Result** = current − net; **accumulated return %** = result / net × 100 when net &gt; 0, otherwise `null`.
- **Modified Dietz (approx.):** `(V1 − V0 − F) / (V0 + F/2)` where `F` is net external flow in the month. Mid-period flow assumption — labelled as an approximation in the UI. Denominator ≤ 0 → return `null`. Reference: V0=1000, F=100, V1=1120 → 1.90%.
- **Portfolio series:** for each competence, sum of `KnownValueAt` (last valuation on/before the month, else cumulative net invested). Points without valuations are flagged estimated-from-cost.
- **Projection:** FV with monthly rate from `IRateCalculator.ToMonthlyRate` (annual → monthly). `FV = V0·(1+i)^n + C·((1+i)^n − 1)/i` (when `i = 0`, `V0 + C·n`). Scenarios use ±2 pp annual spread. Always an estimate — never a product or rate recommendation.
- **Real return:** when IPCA is available, `(1 + nominal%) / (1 + inflation%) − 1`; if inflation is unavailable the overview still returns `200` with `inflationAvailable=false` and `realReturnPercent=null`. The portfolio page shows nominal · real on the result card when available, or an IPCA-unavailable notice otherwise.
- **Insights (max 6):** `portfolio_concentration` (>50% one holding), `single_class_portfolio` (>90% one class), `no_contribution_this_month`, `contribution_below_planned`, `contribution_streak`, `negative_month_return`.
- **Destinação link:** optional `InvestmentId` on Investment lines drives planned/pending on list and detail; delete clears links.

### Financing calculations

- **Monthly rate:** annual effective → monthly via `i = (1 + a)^(1/12) − 1` (double only inside `IRateCalculator`, result as `decimal` with 12 places). Integer powers `(1 + i)^n` use repeated decimal multiplication elsewhere.
- **Price:** `PMT = P · i / (1 − (1 + i)^−n)`; if `i = 0`, `PMT = P / n`.
- **SAC:** constant amortization `P / n`; interest = opening balance × `i`.
- **Installment components:** interest, insurance (`balance × insurance%`) and fixed fee are `Money.Round` (2 decimals, banker's rounding). The last row absorbs rounding so the closing balance is zero; sum of amortizations equals the financed amount.
- **Financed amount:** asset value − down payment + financed costs (down payment from 0 up to less than asset value; financed amount &gt; 0).
- **Estimated CET:** monthly IRR of the cash flow (liberated amount = asset − down payment − upfront costs that count toward CET, against total installments), annualized as `(1 + r)^12 − 1`. Informative only; UI always states it may differ from the bank’s official CET.
- **Extra amortization:** `ReduceTerm` keeps base installment and ends earlier; `ReduceInstallment` keeps term and recalculates base PMT/amortization. Cannot exceed outstanding balance.
- **Paid installments (contracted):** competences ≤ current month from `TimeProvider` are treated as paid (documented in the UI).
- **Expense sync:** creates/updates fixed expenses in system category `debts` for future competences (≤ `Expense.MaxFutureMonths` = 60), keyed by optional `Expense.FinancingPlanId` + `InstallmentNumber` (`DeleteBehavior.SetNull`). Idempotent; ignores past and already-paid rows.

### Salary intelligence calculations

- **Period:** optional `from` / `to` (`yyyy-MM`). When omitted, the API uses a 12-month window ending at the user's latest competence. Max span 120 months; no future competence.
- **Evolution:** absolute and percent change for gross and net between the first and last record in the period (ordered by competence), plus MoM series points. Percent is `null` when the base is zero. Money uses `Money.Round` (2 decimals, `MidpointRounding.ToEven`); percents use 2 decimals.
- **Purchasing power:** IPCA accumulated = `index(final) / index(initial) − 1`. Real gain = `(1 + nominal) / (1 + IPCA) − 1`. If the final competence index is missing, the latest available month is used and `inflationCoverage.isPartial` is set. IBGE failures never return 500: cached series may be served as `isStale`, otherwise `inflationAvailable=false` while other sections still work.
- **Insights:** deterministic rules with a 5% threshold (`salary_increase` / `salary_decrease`, `real_gain` / `real_loss`, benefits/deductions share, net/gross ratio, best/worst month, or `stable_period`).
- **Projection:** ordinary least squares on the last ≤ 12 points of the selected basis; conservative / likely / optimistic = projection ± 1 residual std-dev (floored at 0). Optional real likely value uses the average IPCA of the last 12 months as the future inflation criterion.

### IBGE IPCA cache

`IbgeInflationProvider` calls `GET {BaseUrl}/values/t/{Table}/n1/all/v/{Variable}/p/all?formato=json` through a named `IHttpClientFactory` client. The full series is stored in `IMemoryCache` (shared across users) for `CacheHours`, with a `SemaphoreSlim` to coalesce concurrent fetches. On timeout / 5xx / unexpected JSON, the last series is kept until `StaleCacheHours` and marked `isStale`. Integration and unit tests never hit the network (fake `HttpMessageHandler` / `IInflationProvider`).

### Database and migrations

Without migrations, the schema is created from the model on first run. To use migrations:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate -p src/Salary360.Infrastructure -s src/Salary360.API
```

From then on, startup applies pending migrations automatically.

### E-mail templates

HTML templates live in `src/Salary360.Infrastructure/Email/Templates/` (shared `email-confirmation.html`, embedded in the assembly). Placeholders: `{{ProjectName}}`, `{{UserName}}`, `{{ConfirmationLink}}`, `{{BodyMessage}}`, `{{FooterMessage}}` (HTML-encoded). Subjects and body/footer copy are chosen in `ConfirmationEmailService` per confirmation kind.

## Versioning

The repository follows [Conventional Commits](https://www.conventionalcommits.org/) and [SemVer 2.0](https://semver.org/). While the version is `0.x`, `feat` raises the minor (and resets the patch), `fix` / `perf` raise the patch, and a breaking change (`!` or `BREAKING CHANGE`) also raises the minor. `docs`, `test`, `refactor`, `style`, `build`, `ci`, `chore` and `revert` do not change the version.

The current version is **0.10.0**, declared in `Salary360Server/Directory.Build.props`, `Salary360Client/package.json` (and the lockfile root) and the README badge. Versions between **0.1.0** and **0.10.0** were not published individually (retroactive alignment from nine `feat` merges and one `fix` after the README first declared `0.1.0`).

## Roadmap

Not implemented in this repository (confirmed by code search; financing SAC/Price simulation and salary/investment projections already exist and are not listed here):

- Cross-module **“What-if?”** simulator (scenario planning across salary, expenses and cash flow beyond the financing simulator)
- **Reports and export** (CSV/PDF or dedicated report APIs / UI)

## Extending the product

The codebase is a finished Salary360 product, not an empty starter. To grow it:

1. Keep naming consistent (`Salary360` folders, `.csproj`, `.slnx`, namespaces, Angular package) or rename deliberately across all layers.
2. Adjust brand copy in `appsettings.json` (`Project`), `environments/*.ts` (`appName`), `public/i18n/*.json` (`app.description`) and this README.
3. Customize `email-confirmation.html` and confirmation subjects.
4. Add a new domain with feature folders in Domain → Application → Infrastructure → API, plus Angular routes under `features/` (mirror `Goals` or `Expenses`).

## Design notes

- **CQRS without MediatR:** `IDispatcher` resolves the handler, runs FluentValidation and logs execution. Request payloads are never logged (credentials).
- **Identity stays in Infrastructure.** Domain and Application only know `IIdentityService` and `ICurrentUser`; address persistence is isolated in `UserAddressStore`.
- **Clocks:** Domain entities take `DateTime` timestamps; Application/Infrastructure obtain them from `TimeProvider` (testable, no `DateTime.UtcNow` in Domain).
- **Errors:** one exception handler → RFC 9457 ProblemDetails; one Angular interceptor → translated toasts / error pages.
- **Shared MSBuild:** `Salary360Server/Directory.Build.props` sets `Version`, nullable, analysis level, `EnforceCodeStyleInBuild` and `TreatWarningsAsErrors`.
- NuGet packages use floating versions (`10.0.*`, `12.*`, …); pin them when the release process requires it.
- `ngx-toastr` still declares an Angular 21 peer dependency; `package.json` `overrides` align it with Angular 22.
- In production, **persist ASP.NET Core Data Protection keys** (volume or shared storage) so confirmation links survive restarts.
