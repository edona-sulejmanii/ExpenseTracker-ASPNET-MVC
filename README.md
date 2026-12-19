# Expense Tracker

## Nisja lokalisht

```text
dotnet restore
dotnet run
```

## Administratori fillestar

Administratori fillestar nuk vendoset në kod ose në skedarë të versionuar.

Përdor user-secrets lokalisht:

```text
dotnet user-secrets init
dotnet user-secrets set "InitialAdmin:Email" "<email>"
dotnet user-secrets set "InitialAdmin:Password" "<fjalekalim>"
```

Në Azure vendosni të njëjtët çelësat si App Settings:

- `InitialAdmin__Email`
- `InitialAdmin__Password`

Passwordi duhet të përputhet me ASP.NET Core Identity: së paku 12 karaktere,
me shkronjë të madhe, të vogël, numër dhe simbol.

Mos vendosni passwordin në Git, appsettings.json, log ose dokumentacion.

## Testet

```text
dotnet test tests/ExpenseTrackerApp.Tests
dotnet build
```

## Krahasimi prompt-direct dhe Spec-Driven Development

### A: prompt i drejtpërdrejtë

Hapi 3 përdori degën `vibe/kerkim` dhe një kërkim/filtrim të implementuar pa specifikim të detajuar.
Repoja dhe historia tregojnë implementim të menjëhershëm dhe pa të njëjtën strukturë testesh/specifikimesh.
Ky qasje ishte më e shpejtë për një funksion të vogël, por vendimet si fusha kërkimi dhe sjellja e filtrimit u bënë pa paqartësi të dokumentuara.

### B: Spec-Driven Development

Hapi i SDD përdori `constitution.md`, `spec.md`, `clarify`, `plan.md`, `tasks.md` dhe convergence.
Implementimi u nda në detyra të verifikueshme dhe mbuloi autentikimin, role, pronësinë, migrimet dhe testet.
Qasja kërkoi më shumë punë dokumentimi dhe analizë, por uli hamendësimet dhe e bëri sigurinë të verifikueshme.

### Reflektim

Për funksione të vogla dhe të kufizuara, prompti i drejtpërdrejtë mund të jetë më i shpejtë.
Për autentikim, role, migrim bazash dhe fshirje llogarie, SDD ishte më i besueshëm sepse kërkesat, rastet kufitare dhe testet janë të shkruara para kodit.
Behefasuarit kryesorë dolën nga `OwnerId`, migrimi i bazës ekzistuese, bllokimi i adminit të vetëm dhe rollback-u i fshirjes.
Korrigjimet u bënë duke i krahasuar kodin, spec-in, planin dhe task-et, jo duke i zëvendësuar me supozime.
