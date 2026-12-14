# Implementation Plan: Autentikimi për shpenzimet

**Branch**: `001-expense-auth` | **Date**: 2026-12-14 | **Spec**: [spec.md](./spec.md)

## Summary

Shtohet ASP.NET Core Identity me cookie authentication dhe rolet Admin dhe User në të njëjtën bazë SQLite. Shpenzimet lidhen me OwnerId; listimi mbetet publik, ndërsa krijimi, ndryshimi dhe fshirja kontrollohen në server. EF Core përdor migrime për skemën dhe transferon shpenzimet pa pronar te administratori fillestar.

## Technical Context

**Language/Version**: C# / ASP.NET Core 10

**Primary Dependencies**: ASP.NET Core Identity, EF Core SQLite, Bootstrap

**Storage**: SQLite në expenses.db; një DbContext për Identity dhe shpenzimet

**Testing**: Projekt xUnit i veçantë nën tests/

**Target Platform**: Web MVC lokal dhe Azure App Service

**Project Type**: ASP.NET Core MVC monolitik

**Performance Goals**: Veprime standarde pa degradim të dukshëm

**Constraints**: Sekrete nga user-secrets/App Settings/environment variables; cookie punon në HTTP lokal

**Scale/Scope**: Përdorues personalë dhe administratorët e nevojshëm

### Migrimet dhe kalimi nga baza ekzistuese

- `EnsureCreated()` hiqet dhe zëvendësohet me EF Core migrime.
- Baza që ekziston nga një startup i vjetër ka tabelën `Expenses` por mund të mos ketë
  `__EFMigrationsHistory`. Në nisje kontrollohet kjo gjendje para `Database.Migrate()`.
- Kur baza ekzistuese nuk ka historik migrimesh, krijohet tabela standarde e historisë EF dhe
  migrimi bazë i skemës ekzistuese shënohet si i aplikuar pa ri-ekzekutuar krijimin e tabelës
  `Expenses`. Pastaj migrimet e reja shtojnë Identity dhe kolona nullable `OwnerId` pa humbur rreshta.
- Për bazë të re, migrimi bazë krijon tabelën ekzistuese të shpenzimeve dhe migrimi i mëpasshëm
  shton Identity dhe `OwnerId NULL`.
- Pas migrimit, nëse administratorit fillestar i krijohet nga konfigurimi i vlefshëm, të gjitha
  shpenzimet me `OwnerId IS NULL` transferohen te identiteti i tij. Ky hap riekzekutohet në startup
  pa humbur të dhëna.
- Në Azure, të njëjta logjikë vjen mbi bazën SQLite të qëndrueshme në disk/storage të lidhur,
  duke kontrolluar së pari praninë e tabelës së shpenzimeve dhe historikut të migrimeve.

### Konfigurimi i administratorit fillestar

- Email-i dhe fjalëkalimi lexohen vetëm nga konfigurimi i nisjes; lokalisht nga user-secrets,
  dhe në Azure nga App Settings/environment variables.
- Administratori fillestar krijohet vetëm nëse konfigurimi është i vlefshëm dhe nuk ekziston ende
  një llogari me rolin `Admin`. Nëse admini ekziston, seed-i nuk krijon llogari të dytë.
- Nëse njëri mungon, `AdminSeed` nuk vlerësohet si gabim fatal: aplikacioni vazhdon normalisht,
  pa krijuar administrator.
- Fjalëkalimi nuk ruhet në kod, appsettings.json, dokumentacion ose log. Ruajtja verifikon minimumi
  12 karaktere dhe kërkon shkronjë të madhe, të vogël, numër dhe simbol; fjalëkalimi i invaliduar
  nuk shkruhet dhe nuk krijohet administrator.
- Kur konfigurimi bëhet i vlefshëm në nisjen pasuese, krijohen rolet nëse mungojnë, krijohet ose
  përdoret llogaria me email-in e caktuar dhe i caktohet roli `Admin`; më pas transferohen OwnerId NULL.

## Constitution Check

*GATE: Pass before Phase 0 research. Re-check after Phase 1 design.*

- Pass: përdoren paketat ekzistuese dhe platformat .NET/EF Core.
- Pass: funksionet e reja planifikohen me teste xUnit.
- Pass: validimi dhe pronësia ekzekutohen në server.
- Pass: sekretet nuk vendosen në kod, appsettings.json ose repo.
- Pass: POST-et mbrohen me `[ValidateAntiForgeryToken]`.
- Pass: strukturat MVC ekzistuese mbahen; shtohen vetëm komponentë të nevojshëm.
- Pass: zhvillimi duhet të ndjekë degë dhe Pull Request.

## Project Structure

### Documentation (this feature)

```text
specs/001-expense-auth/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
└── contracts/
    └── mvc-routes.md
```

### Source Code (repository root)

```text
Controllers/
Data/
Models/
Views/
tests/
```

**Structure Decision**: Ruhet një projekt ASP.NET Core MVC. Identity dhe shpenzimet përdorin të njëjtën bazë dhe DbContext. Shtohet projekt i veçantë xUnit nën tests/.

## Complexity Tracking

Nuk parashikohen devijime nga kushtetuta.
