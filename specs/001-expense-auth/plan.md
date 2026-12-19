# Implementation Plan: Autentikimi për shpenzimet

**Branch**: `001-expense-auth` | **Date**: 2026-12-14 | **Spec**: [spec.md](./spec.md)

## Summary

Shtohet ASP.NET Core Identity me cookie authentication dhe rolet Admin dhe User në të njëjtën bazë SQLite. Shpenzimet lidhen me OwnerId; listimi mbetet publik, ndërsa krijimi, ndryshimi dhe fshirja kontrollohen në server. EF Core përdor migrime për skemën. Pas një seed-i fillestar të suksesshëm, shpenzimet pa pronar të startup-it transferohen te administratori fillestar. Fshirja e llogarisë përdor rregullin I2 për të gjetur marrësin e vlefshëm.

## Technical Context

**Language/Version**: C# / ASP.NET Core 10

**Primary Dependencies**: ASP.NET Core Identity 10.0.0, Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.0, Microsoft.EntityFrameworkCore.Sqlite 10.0.0, Microsoft.EntityFrameworkCore.Design 10.0.0, EF Core 10.0.0 tooling dhe Bootstrap

**Storage**: SQLite në expenses.db; një DbContext për Identity dhe shpenzimet

**Testing**: Projekt xUnit i veçantë nën tests/

**Target Platform**: Web MVC lokal dhe Azure App Service

**Project Type**: ASP.NET Core MVC monolitik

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
- Seed-i përdor `InitialAdmin:Email` dhe `InitialAdmin:Password`.
- Passwordi validohet para krijimit me të njëjtin `PasswordOptions` që përdor ASP.NET Core Identity:
  minimumi 12 karaktere, me shkronjë të madhe, të vogël, numër dhe simbol.
- Administratori fillestar krijohet vetëm nga kjo konfigurimi i nisjes; nuk krijohet nga
  regjistrimi publik. Nëse mungon email-i ose fjalëkalimi, aplikacioni vazhdon pa krijuar administrator.
- Konfigurimi i munguar ose i pavlefshëm logon një paralajmërim të qartë pa email, password ose të dhëna sekrete.
- Nëse `InitialAdmin:Email` i përket një llogarie ekzistuese me rol User, llogaria nuk promovohet
  automatikisht në Admin dhe shpenzimet pa pronar mbeten pa pronar.
- Seed-i është idempotent: një administrator ekzistues nuk krijon llogari të dytë.
- Fjalëkalimi nuk ruhet në kod, appsettings.json, dokumentacion ose log. Ruajtja verifikon minimumi
  12 karaktere dhe kërkon shkronjë të madhe, të vogël, numër dhe simbol; fjalëkalimi i invaliduar
  nuk shkruhet dhe nuk krijohet administrator.
- Kur konfigurimi është i vlefshëm, krijohen rolet nëse mungojnë dhe llogaria me email-in e caktuar
  caktohet roli `Admin`; ky seed nuk krijon asnjë administrator të dytë kur ekziston tashmë një llogari
  me rolin `Admin`. Regjistrimi publik gjithmonë krijon llogari me rolin `User`.
- Pas seed-it të vlefshëm, transferohen te administratori fillestar shpenzimet me `OwnerId NULL`.

### Siguria e migrimit të SQLite

Para migrimit:
- ndalo aplikacionin ose ndërprit të gjitha shkrimet;
- krijo një kopje të verifikuar të expenses.db në një vendndodhje të timestampuar jashtë bazës aktive;
- mos ndrysho ose mos fshi expenses.db.bak;
- verifiko integritetin SQLite të bazës dhe backup-it;
- regjistro numrin e rreshtave në tabelën Expenses;
- ekzekuto migrimin vetëm pasi backup-i të verifikohet;
- pas migrimit verifiko përsëri integritetin dhe numrin e rreshtave;
- në rast gabimi, ndalo aplikacionin dhe rikthe backup-un e verifikuar;
- mos sugjero ose ekzekuto fshirje të expenses.db ose expenses.db.bak.

### Transferimi gjatë nisjes

Transferimi i shpenzimeve pa pronar gjatë nisjes është një proces i veçantë nga fshirja e llogarisë.
Ai kryhet vetëm pasi konfigurimi i `InitialAdmin:*` është i vlefshëm, passwordi ka kaluar validimin,
seed-i ka përfunduar me sukses dhe llogaria marrëse ka rolin `Admin`.
Nëse konfigurimi mungon, është i pavlefshëm, email-i i përket një llogarie User ose seed-i dështon,
shpenzimet pa pronar mbeten pa pronar dhe nuk ndryshohen.

### Transferimi gjatë fshirjes së llogarisë

Fshirja e llogarisë përdor rregullin I2, jo logjikën e startup-seed-it:

- nëse `InitialAdmin:Email` është i konfiguruar, marrës i vlefshëm është vetëm administratori aktiv me atë email;
- nëse email-i i konfiguruar nuk përputhet me asnjë admin aktiv, fshirja refuzohet;
- nëse `InitialAdmin:Email` nuk është i konfiguruar, transferimi lejohet vetëm te administratori i vetëm aktiv;
- nëse ka disa administratorë pa një email të konfiguruar, transferimi refuzohet;
- administratori i fundit aktiv nuk mund ta fshijë llogarinë e vet;
- rolet e përdoruesve nuk ndryshohen gjatë transferimit;
- sistemi fillon një transaksion EF Core;
- përcaktohet marrësi I2 dhe refuzohet operacioni nëse nuk është i vlefshëm;
- për çdo shpenzim të llogarisë përditësohet `OwnerId`;
- fshihet llogaria;
- transaksioni kryhet vetëm pasi të gjitha operacionet të kenë përfunduar me sukses;
- nëse validimi, ndonjë përditësim i `OwnerId` ose fshirja e llogarisë dështon,
  i gjithë transaksioni rikthehet dhe as ndryshimi i pronësisë dhe as fshirja e llogarisë
  nuk ruhet.

Nëse nuk zgjidhet një administrator marrës i vlefshëm, fshirja refuzohet para çdo ndryshimi në të dhëna.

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
