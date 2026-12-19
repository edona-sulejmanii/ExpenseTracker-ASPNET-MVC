# Quickstart: Verifikimi i autentikimit

## Prerequisites

- .NET SDK 10.
- SQLite lokal.
- Microsoft.EntityFrameworkCore.Sqlite 10.0.0.
- Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.0.
- Microsoft.EntityFrameworkCore.Design 10.0.0.
- dotnet-ef 10.0.0 si local tool i repository-t.
- Secret lokal për administratorin.

## Konfigurimi lokal

Fjalëkalimi duhet të ketë së paku 12 karaktere, një shkronjë të madhe, një të vogël, një numër dhe një simbol.

```text
dotnet user-secrets init
dotnet user-secrets set "InitialAdmin:Email" "<email>"
dotnet user-secrets set "InitialAdmin:Password" "<fjalekalim>"
dotnet run
```

Në Azure përdorni App Settings/environment variables për të njëjtët çelësa; mos i vendosni në appsettings.json.
Passwordi duhet të përputhet me ASP.NET Core Identity `PasswordOptions`: minimumi 12 karaktere,
me shkronjë të madhe, të vogël, numër dhe simbol. Mos vendosni passwordin në kod, appsettings.json,
dokumentacion ose log.

## Migrimi dhe nisja

Para migrimit, restauro tool-et dhe verifiko EF CLI:

```text
dotnet tool restore
dotnet ef --version
```

Versioni i raportuar duhet të jetë 10.0.0.

## Backup i sigurt para migrimit

1. Ndalo aplikacionin ose blloko të gjitha shkrimet në SQLite.
2. Verifiko integritetin e expenses.db.
3. Regjistro numrin e rreshtave në tabelën Expenses.
4. Krijo një kopje të verifikuar të expenses.db në një vendndodhje recovery të timestampuar.
5. Mos ndrysho, mos mbishkruaj dhe mos fshi expenses.db.bak.
6. Verifiko backup-in me kontroll integriteti dhe numër rreshtash.
7. Ekzekuto migrimin vetëm pas verifikimit të backup-it.

Në rast gabimi:
1. Ndalo aplikacionin.
2. Rikthe backup-un e verifikuar në expenses.db.
3. Rifillo aplikacionin.
4. Verifiko rreshtat Expenses dhe historikun EF.

Mos fshi expenses.db ose expenses.db.bak si zgjidhje për një gabim migrimi.

## Verifikimi T051 i kryer

- Vendndodhja e backup-ut: `/Users/edona.sulejmaniicloud.com/.copilot/session-state/bfb73b45-b86f-446a-be65-e075e0435327/files/expense-tracker-t051-20261219T182522Z`
- `expenses.db` origjinale: integriteti `ok`, 2 rreshta Expenses.
- `expenses.db` backup: integriteti `ok`, 2 rreshta Expenses.
- `expenses.db.bak` i kopjuar: integriteti `ok`, 2 rreshta Expenses.
- SHA-256 i bazës origjinale dhe backup-ut përputhen.
- Restaurimi u testua në një skedar të përkohshëm; integriteti `ok`, 2 rreshta Expenses.
- Skedari i testuar i restaurimit u fshi pas verifikimit.

1. Krijoni migrimin EF Core për Identity dhe OwnerId.
2. Nisni aplikacionin.
3. `Database.Migrate()` zbaton migrimet.
4. Krijohen rolet Admin/User dhe administratori fillestar vetëm nëse konfigurimi është i vlefshëm.
5. Pas seed-it të suksesshëm, shpenzimet pa pronar të startup-it transferohen te administratori fillestar pa humbur të dhëna.

## Verifikimi end-to-end

1. Hapni listën pa identifikim dhe konfirmoni që emri i krijuesit nuk shfaqet.
2. Provoni Create/Edit/Delete pa identifikim; të kërkohet hyrja.
3. Regjistrohuni dhe konfirmoni rolin User.
4. Krijoni një shpenzim dhe kontrolloni OwnerId.
5. Një përdorues i dytë nuk mund të ndryshojë/fshijë shpenzimin e parë.
6. Admin mund të ndryshojë/fshijë shpenzimin e çdo përdoruesi.
7. Pas 5 hyrjeve të dështuara, konfirmoni bllokimin 15-minutësh.
8. Pas 30 minutash pa aktivitet, konfirmoni skadimin e cookie.
9. Ekzekutoni testet xUnit nën tests/.
10. Nisja me konfigurim të vlefshëm krijon administratorin fillestar.
11. Nisja e përsëritur nuk krijon administrator të dytë.
12. Konfigurimi i munguar ose i pavlefshëm regjistron paralajmërim pa sekret dhe vazhdon pa krijuar administrator.
13. Një llogari User me email-in e konfiguruar nuk promovohet automatikisht në Admin.
14. Shpenzimet pa pronar transferohen gjatë nisjes vetëm pas seed-it të suksesshëm.
15. Gjatë fshirjes së llogarisë përdoret vetëm rregulli I2 për zgjedhjen e administratorit.
16. Administratori i vetëm aktiv nuk mund ta fshijë llogarinë e vet.
17. Fshirja refuzohet pa ndryshuar të dhënat kur nuk ekziston marrës i vlefshëm.
18. Transferimi i OwnerId dhe fshirja e llogarisë përfundojnë në të njëjtin transaksion.

## Rezultati aktual i verifikimit

- Build i final: kaloi me 0 gabime.
- Testet e final: 43 teste kaluan pas implementimit të plotë.
- Migrimet testohen në kopje të përkohshme, jo në expenses.db aktive.

```text
dotnet test tests/ExpenseTrackerApp.Tests
```
