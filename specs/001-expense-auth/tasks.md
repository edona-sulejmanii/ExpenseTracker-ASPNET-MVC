# Tasks: Autentikimi për shpenzimet

**Input**: Dokumentet e dizajnit nga `/specs/001-expense-auth/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [research.md](./research.md), [data-model.md](./data-model.md), [contracts/mvc-routes.md](./contracts/mvc-routes.md), [quickstart.md](./quickstart.md)

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Përgatitja e projektit dhe e strukturës së testeve

- [ ] T001 Verify .NET 10/ASP.NET Core dependencies and SQLite setup in ExpenseTrackerApp.csproj
- [ ] T002 Create xUnit test project under tests/ExpenseTrackerApp.Tests with project reference to ExpenseTrackerApp.csproj
- [ ] T003 Add test infrastructure dependencies and solution/project discovery configuration in tests/ExpenseTrackerApp.Tests/ExpenseTrackerApp.Tests.csproj

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Infrastrukturë autentikimi, migrimesh dhe autorizimi që duhet të përfundojë para rrjedhave të përdoruesve

**⚠️ CRITICAL**: Asnjë story nuk duhet të fillojë përpara përfundimit të kësaj faze

- [ ] T004 Configure Identity, roles, password policy, lockout, and cookie session in Program.cs
- [ ] T005 Extend ApplicationDbContext to IdentityDbContext<IdentityUser> and map Expenses in Data/ApplicationDbContext.cs
- [ ] T006 Add nullable OwnerId navigation to Expense and Identity owner navigation according to data-model.md Shpenzimi.OwnerId in Models/Expense.cs
- [ ] T007 Add EF Core migration for the existing Expenses schema, Identity tables, and nullable data-model.md Shpenzimi.OwnerId in Migrations/
- [ ] T008 Replace EnsureCreated startup logic with legacy-schema detection and Database.Migrate() in Program.cs
- [ ] T009 Implement startup services for roles and secure initial-admin seeding in Services/AdminSeedService.cs
- [ ] T010 Implement startup transfer of NULL owner expenses to the initial admin and account-deletion transfer helper in Services/ExpenseOwnershipService.cs
- [ ] T011 Register authentication, ownership, and admin-seed services through dependency injection in Program.cs
- [ ] T012 Add shared antiforgery and unauthorized request handling configuration in Program.cs

**Checkpoint**: Infrastrukturë gati — story-të mund të zbatohen në mënyrë të pavarur

---

## Phase 3: User Story 1 - Vizitori shikon listën e shpenzimeve (Priority: P1) 🎯 MVP

**Goal**: Vizitori mund të lexojë listën publikisht dhe nuk mund të përdorë veprime të mbrojtura

**Independent Test**: Hapet `/Expenses/Index` pa hyrje, nuk shfaqet krijuesi dhe `/Expenses/Create`, Edit/Delete kërkojnë identifikim

### Tests for User Story 1

- [ ] T013 [P] [US1] Create public-list integration tests in tests/ExpenseTrackerApp.Tests/Controllers/ExpensesPublicTests.cs
- [ ] T014 [P] [US1] Create authorization tests proving Create/Edit/Delete require authentication in tests/ExpenseTrackerApp.Tests/Controllers/ExpensesAuthorizationTests.cs

### Implementation for User Story 1

- [ ] T015 [US1] Add [Authorize] to protected Expense Create/Edit/Delete actions in Controllers/ExpensesController.cs
- [ ] T016 [US1] Hide Create/Edit/Delete controls and creator data for unauthenticated users in Views/Expenses/Index.cshtml
- [ ] T017 [US1] Ensure Index remains public and returns no creator fields in Controllers/ExpensesController.cs
- [ ] T018 [US1] Add login/register links and authenticated-user controls to Views/Shared/_Layout.cshtml

**Checkpoint**: User Story 1 funksionon pavarësisht dhe vizitori është i kufizuar vetëm në lexim

---

## Phase 4: User Story 2 - Përdoruesi regjistrohet dhe menaxhon shpenzimet e veta (Priority: P1)

**Goal**: Përdoruesi i identifikuar regjistrohet, hyn/del dhe menaxhon vetëm shpenzimet e veta

**Independent Test**: Përdoruesi regjistrohet si User, krijon shpenzim me OwnerId, dhe vetëm ai ose Admin mund ta ndryshojë/fshijë

### Tests for User Story 2

- [ ] T019 [P] [US2] Create registration, login, logout, password-policy, account-deletion transfer of all user expenses to the initial admin, and post-deletion action rejection tests in tests/ExpenseTrackerApp.Tests/Controllers/AccountTests.cs
- [ ] T020 [P] [US2] Create owner authorization tests for Expense Edit/Delete in tests/ExpenseTrackerApp.Tests/Controllers/ExpenseOwnershipTests.cs
- [ ] T021 [P] [US2] Create lockout and 30-minute idle-cookie tests in tests/ExpenseTrackerApp.Tests/Authentication/SessionPolicyTests.cs

### Implementation for User Story 2

- [ ] T022 [US2] Add Register/Login request models and validation in Models/AccountViewModels.cs
- [ ] T023 [US2] Implement Account Register/Login/Logout/Get/Delete actions and public User-only role assignment in Controllers/AccountController.cs
- [ ] T024 [US2] Create registration view with Data Annotations and server-validation feedback in Views/Account/Register.cshtml
- [ ] T025 [US2] Create login view with lockout and antiforgery handling in Views/Account/Login.cshtml
- [ ] T026 [US2] Assign the current Identity user to data-model.md Shpenzimi.OwnerId in protected Create actions in Controllers/ExpensesController.cs
- [ ] T027 [US2] Restrict server-side Edit/Delete to OwnerId of the current user or an Admin in Controllers/ExpensesController.cs
- [ ] T028 [US2] Hide Edit/Delete controls in Views/Expenses/Index.cshtml when the current user does not own the expense or lack Admin
- [ ] T029 [US2] Implement account deletion that transfers expenses to the initial admin per data-model.md Përdoruesi/Fshirja and Shpenzimi.OwnerId in Controllers/AccountController.cs
- [ ] T030 [US2] Add account deletion confirmation and logout UI in Views/Account/Delete.cshtml and Views/Shared/_Layout.cshtml

**Checkpoint**: Përdoruesi mund të regjistrohet dhe të kryejë vetëm veprimet e pronës së tij

---

## Phase 5: User Story 3 - Administratori menaxhon shpenzimet e të gjithëve (Priority: P2)

**Goal**: Roli Admin mund të ndryshojë dhe fshijë çdo shpenzim

**Independent Test**: Një admin identifikohet dhe ndryshon/fshin shpenzime të User të ndryshëm, ndërsa User i zakonshëm refuzohet

### Tests for User Story 3

- [ ] T031 [P] [US3] Create role and cross-owner authorization tests in tests/ExpenseTrackerApp.Tests/Controllers/AdminExpenseTests.cs
- [ ] T032 [P] [US3] Create role-assignment tests proving public registration cannot create Admin users in tests/ExpenseTrackerApp.Tests/Controllers/PublicRegistrationRoleTests.cs

### Implementation for User Story 3

- [ ] T033 [US3] Add Admin-role checks to server-side Expense Edit/Delete actions in Controllers/ExpensesController.cs
- [ ] T034 [US3] Show Edit/Delete controls to Admin users for every expense in Views/Expenses/Index.cshtml
- [ ] T035 [US3] Add consistent Forbidden/NotFound handling for cross-owner unauthorized actions in Controllers/ExpensesController.cs

**Checkpoint**: Admini menaxhon çdo shpenzim, ndërsa përdoruesi i zakonshëm mbetet i kufizuar te shpenzimet e veta

---

## Phase 6: User Story 4 - Sistemi ka një administrator fillestar të sigurt (Priority: P2)

**Goal**: Administratori fillestar krijohet vetëm nga konfigurimi i sigurt dhe transferon shpenzimet pa pronar

**Independent Test**: Nisja me AdminSeed të vlefshëm krijon Admin dhe transferon OwnerId NULL; konfigurimi i mangët nuk ndalon nisjen

### Tests for User Story 4

- [ ] T036 [P] [US4] Create initial-admin seed tests for valid configuration, missing configuration, and an existing Admin account in tests/ExpenseTrackerApp.Tests/Services/AdminSeedServiceTests.cs
- [ ] T037 [P] [US4] Create legacy/NULL-owner migration and transfer tests in tests/ExpenseTrackerApp.Tests/Services/ExpenseOwnershipServiceTests.cs
- [ ] T038 [P] [US4] Add source scan test that fails if an administrator password appears in source, appsettings, or documentation in tests/ExpenseTrackerApp.Tests/Configuration/SecretSourceTests.cs

### Implementation for User Story 4

- [ ] T039 [US4] Bind AdminSeed:Email and AdminSeed:Password only from external configuration in Services/AdminSeedService.cs
- [ ] T040 [US4] Validate initial-admin password against the 12-character complexity policy before creating the account in Services/AdminSeedService.cs
- [ ] T041 [US4] Make seed idempotent by creating the initial Admin only from valid AdminSeed configuration and only when no Admin exists, while keeping public registration User-only in Services/AdminSeedService.cs
- [ ] T042 [US4] Execute NULL-owner expense transfer to the initial admin after successful migration and seed according to data-model.md Shpenzimi.OwnerId in Program.cs and Services/ExpenseOwnershipService.cs
- [ ] T043 [US4] Document local user-secrets and Azure App Settings without password values in README.md

**Checkpoint**: Administratori krijohet në mënyrë të sigurt, idempotente dhe pa sekret të versionuar

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Përmirësime të përbashkëta, siguri dhe verifikim i plotë

- [ ] T044 Add or update validation summaries and antiforgery UI behavior in Views/Account/*.cshtml and Views/Expenses/*.cshtml
- [ ] T045 [P] Add test coverage for invalid expense fields and server-side model validation in tests/ExpenseTrackerApp.Tests/Models/ExpenseValidationTests.cs
- [ ] T046 [P] Verify no authenticated action exposes another user's data beyond public list behavior in tests/ExpenseTrackerApp.Tests/Controllers/ExpensePrivacyTests.cs
- [ ] T047 [P] Review Azure SQLite startup and storage configuration in azure.yaml and infra/ without versioning secrets
- [ ] T048 Run the Quickstart end-to-end validation steps and document actual results in specs/001-expense-auth/quickstart.md
- [ ] T049 Run dotnet test tests/ExpenseTrackerApp.Tests and dotnet build for final validation

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: Mund të fillojë menjëherë
- **Foundational (Phase 2)**: Varet nga Setup dhe bllokon të gjitha user stories
- **User Stories (Phase 3+)**: Varet nga Foundational dhe mund të ekzekutohet pasi përfundon faza
- **Polish (Phase 7)**: Varet nga të gjitha story-të e zgjedhura

### User Story Dependencies

- **US1 (P1)**: Bazohet vetëm në auth/foundational, pa varësi të tjera story
- **US2 (P1)**: Bazohet në foundational; përdor Account dhe OwnerId
- **US3 (P2)**: Bazohet në US2 dhe në role seed/authorization
- **US4 (P2)**: Bazohet në foundational; mund të zgjerojë US2/US3 për transferim

### Within Each User Story

- Testet shkruhen dhe verifikohen përpara implementimit përkatës
- Modelet dhe DbContext para services
- Services para route/endpoint-ve
- Autorization kontrollohet në server, jo vetëm në UI
- Story kompletohet dhe testohet përpara kalimit te story tjetër

---

## Parallel Opportunities

- T003/T002 mund të ekzekutohen si forma të pavarura të setup-it testues
- T005/T006/T007 mund të zhvillohen paralelisht pasi përcaktohen modellimet
- Testet T013/T014, T019/T020/T021, T031/T032 dhe T036/T037/T038 mund të ekzekutohen paralelisht
- T015/T016/T017/T018 mund të ndahet paralelisht pas konfigurimit të [Authorize]
- T022/T024/T025 mund të zhvillohen paralelisht pasi request models përkojshmëria
- T045/T046/T047 mund të ekzekutohen paralelisht gjatë fazës së polish

---

## Parallel Example: User Story 1

```text
T013 - test public list
T014 - test protected actions
T016 - hide public actions
T018 - add layout auth links
```

---

## Parallel Example: User Story 2

```text
T019 - account tests
T020 - ownership tests
T022 - account view models
T024 - registration view
T025 - login view
```

---

## Parallel Example: User Story 4

```text
T036 - seed tests
T037 - ownership transfer tests
T038 - secret source test
T039 - external config binding
T040 - password validation
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Përfundo Phase 1: Setup
2. Përfundo Phase 2: Foundational
3. Përfundo Phase 3: User Story 1
4. Ndalo dhe verifiko që lista është publike dhe veprimet e mbrojtura refuzohen

### Incremental Delivery

1. Setup + Foundational → baza dhe migration-et gati
2. Shto US1 → verifiko listën publike
3. Shto US2 → verifiko regjistrimin dhe pronësinë
4. Shto US3 → verifiko administrimin
5. Shto US4 → verifiko seed-in dhe transferimet

### Parallel Team Strategy

1. Ekipi përfundon së bashku Setup dhe Foundational
2. Pas Foundational:
   - Developer A: US1
   - Developer B: US2
   - Developer C: US3 dhe US4
3. Të gjitha story-të testohet dhe integrohet përpara polish

---

## Notes

- [P] = file të ndryshëm, pa varësi nga task-i i papërfunduar
- [Story] përdoret vetëm në fazat e user stories
- Çdo task përmban checkbox, ID të radhës dhe file path
- Testet duhet të kalojnë model/route/authorization pa përdorur simulime jo-realiste
- POST-et përdorin [ValidateAntiForgeryToken]
