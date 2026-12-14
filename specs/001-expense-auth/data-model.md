# Data Model: Autentikimi për shpenzimet

## Përdoruesi

Burimi: ASP.NET Core Identity `IdentityUser`.

- `Id`: identifikues unik.
- `UserName`/`Email`: identifikues unik për hyrje.
- `LockoutEnabled`: aktivizon bllokimin.
- `AccessFailedCount`: numëron hyrjet e dështuara.
- `LockoutEnd`: periudha e bllokimit.

## Roli

Burimi: ASP.NET Core Identity `IdentityRole`.

- `Admin`: mund të ndryshojë dhe fshijë çdo shpenzim.
- `User`: mund të menaxhojë vetëm shpenzimet e veta.

## Shpenzimi

Fushat ekzistuese:
- `Id`
- `Description`
- `Amount`
- `Category`
- `Date`

Fusha e re:
- `OwnerId`: lidhje me `IdentityUser.Id`.
- Për migrimin fillestar është `NULLABLE` për të lejuar shtimin pa humbur rreshta në bazën ekzistuese.
- Pas seed-it të suksesshëm të administratorit fillestar, çdo `OwnerId == NULL` vendoset te ID-ja e tij.
- Shpenzimet e reja pas migration/seed duhet të ruajnë OwnerId të detyrueshëm nga përdoruesi aktual.
- Nëse email-i/fjalëkalimi i administratorit mungon ose invalid, OwnerId mbetet NULL deri në nisjen
  pasuese ku konfigurimi bëhet i vlefshëm; aplikacioni nuk e humb shpenzimin.

## Migrimi i bazës ekzistuese

- Kontrolli fillestar dallon bazën EnsureCreated me `Expenses` të pranishme dhe pa tabelën
  `__EFMigrationsHistory`.
- Krijohet tabela standarde e historisë EF; migrimi bazë i skemës së vjetër shënohet si i aplikuar
  pa ri-krijuar `Expenses`.
- Migrimi i dytë shton tabelat Identity dhe kolona nullable `OwnerId`.
- Rreshtat ekzistues ruhen të pandryshuara derisa transferimi i pronarit kryhet ndaj administratorit
  fillestar. Të njëjtat rregulla përdoren për SQLite lokal dhe SQLite në Azure.

## Marrëdhëniet

- Përdoruesi 1 -> shumë shpenzime.
- Fshirja e përdoruesit transferon shpenzimet te administratori fillestar.
- Një shpenzim ka vetëm një pronar.
