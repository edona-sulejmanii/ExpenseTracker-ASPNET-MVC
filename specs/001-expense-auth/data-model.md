# Data Model: Autentikimi për shpenzimet

## Përdoruesi

Burimi: ASP.NET Core Identity `IdentityUser`.

- `Id`: identifikues unik.
- `UserName`/`Email`: identifikues unik për hyrje.
- `LockoutEnabled`: aktivizon bllokimin.
- `AccessFailedCount`: numëron hyrjet e dështuara.
- `LockoutEnd`: periudha e bllokimit.

### Administratori fillestar

- Email-i dhe passwordi lexohen vetëm nga konfigurimi i jashtëm.
- Passwordi kontrollohet me të njëjtën politikë me ASP.NET Core Identity.
- Një llogari ekzistuese me rol User nuk promovohet automatikisht në Admin.
- Seed-i është idempotent dhe nuk krijon administrator të dytë.
- Konfigurimi i munguar ose i pavlefshëm nuk krijon administrator dhe nuk kryen transferim.
- Konfigurimi i pavlefshëm regjistron paralajmërim pa email, password ose të dhëna sekrete në log.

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

### Transferimet e pronësisë

Gjatë nisjes, çdo `OwnerId == NULL` transferohet te administratori fillestar vetëm pas një
seed-i të suksesshëm të vlefshëm. Kjo është një proces i veçantë nga fshirja e llogarisë.

Gjatë fshirjes së llogarisë, `OwnerId` transferohet te marrësi i përcaktuar nga rregulli I2:

- me `InitialAdmin:Email` të konfiguruar: vetëm admini aktiv me atë email;
- pa `InitialAdmin:Email`: vetëm administratori i vetëm aktiv;
- me disa administratorë pa email të konfiguruar: pa transferim dhe pa fshirje;
- nëse email-i i konfiguruar nuk përputhet me asnjë admin aktiv: pa transferim dhe pa fshirje.

Rregulli nuk ndryshon rolet e përdoruesve. Administratori i fundit aktiv nuk mund ta fshijë
llogarinë e vet. Përpara fshirjes, sistemi përcakton marrësin I2. Në të njëjtin transaksion
EF Core përditësohet `OwnerId` për çdo shpenzim të llogarisë dhe më pas fshihet llogaria.
Nëse validimi, ndonjë përditësim i `OwnerId` ose fshirja e llogarisë dështon, i gjithë
transaksioni rikthehet: as pronësia e shpenzimeve, as fshirja e llogarisë nuk ruhet.

## Migrimi i bazës ekzistuese

### Backup dhe restaurimi para migrimit

Migrimi nuk kryhet mbi të dhëna të pabackup-uara.

Para migrimit:
- ndalen shkrimet në SQLite;
- expenses.db kopjohet në një vendndodhje recovery të timestampuar;
- expenses.db.bak ruhet pa modifikim;
- kontrollohen integriteti SQLite dhe numri i rreshtave;
- migrimi ekzekutohet vetëm pas verifikimit;
- pas migrimit verifikohen rreshtat dhe historiku EF;
- në rast gabimi aplikacioni ndalet dhe rikthen backup-un e verifikuar.

expenses.db dhe expenses.db.bak nuk fshihen si pjesë e korrigjimit të migrimit.

- Kontrolli fillestar dallon bazën EnsureCreated me `Expenses` të pranishme dhe pa tabelën
  `__EFMigrationsHistory`.
- Krijohet tabela standarde e historisë EF; migrimi bazë i skemës së vjetër shënohet si i aplikuar
  pa ri-krijuar `Expenses`.
- Migrimi i dytë shton tabelat Identity dhe kolona nullable `OwnerId`.
- Rreshtat ekzistues ruhen të pandryshuara derisa transferimi i startup-it kryhet pas seed-it të suksesshëm.
  Fshirja e një llogarie përdor rregullin I2 për të zgjedhur marrësin e vlefshëm.
  Të njëjtat rregulla përdoren për SQLite lokal dhe SQLite në Azure.

## Marrëdhëniet

- Përdoruesi 1 -> shumë shpenzime.
- Fshirja e përdoruesit transferon shpenzimet te marrësi i vlefshëm i përzgjedhur sipas rregullit I2.
- Nëse nuk ekziston marrës i vlefshëm, fshirja refuzohet dhe nuk kryhet transferim.
- Një shpenzim ka vetëm një pronar.
