# Quickstart: Verifikimi i autentikimit

## Prerequisites

- .NET SDK 10.
- SQLite lokal.
- Paketat ASP.NET Core Identity dhe EF Core.
- Secret lokal për administratorin.

## Konfigurimi lokal

Fjalëkalimi duhet të ketë së paku 12 karaktere, një shkronjë të madhe, një të vogël, një numër dhe një simbol.

```text
dotnet user-secrets init
dotnet user-secrets set "AdminSeed:Email" "<email>"
dotnet user-secrets set "AdminSeed:Password" "<fjalekalim>"
dotnet run
```

Në Azure përdorni App Settings/environment variables për të njëjtët çelësa; mos i vendosni në appsettings.json.

## Migrimi dhe nisja

1. Krijoni migrimin EF Core për Identity dhe OwnerId.
2. Nisni aplikacionin.
3. `Database.Migrate()` zbaton migrimet.
4. Krijohen rolet Admin/User dhe administratori fillestar nëse mungon.
5. Shpenzimet pa pronar transferohen te administratori fillestar pa humbur të dhëna.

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

```text
dotnet test tests/ExpenseTrackerApp.Tests
```
