# Research: Autentikimi për shpenzimet

## Vendimi 1: ASP.NET Core Identity me cookie authentication

**Vendimi**: Përdoret ASP.NET Core Identity me `IdentityUser`, rolet `Admin` dhe `User`, dhe cookie authentication.

**Arsyeja**: Identity ofron hash të fjalëkalimit, rregulla të fjalëkalimit, lockout dhe integrim të drejtpërdrejtë me MVC.

**Alternativat e shqyrtuara**:
- Vërtetim i implementuar me dorë: refuzohet për shkak rreziku dhe dublikim.
- JWT: jopërshtatshëm për një ndërfaqe MVC të bazuar në cookie.

## Vendimi 2: Një DbContext dhe bazë SQLite

**Vendimi**: `ApplicationDbContext` zgjerohet nga `IdentityDbContext<IdentityUser>` dhe ruan Identity dhe shpenzimet në expenses.db.

**Arsyeja**: Plotëson kërkesën për EF Core me SQLite të përbashkët dhe nuk krijon strukturë të tepruar.

**Alternativat e shqyrtuara**:
- Bazë e ndarë për Identity: refuzohet sepse shton kompleksitet pa përfitim për projektin.

## Vendimi 3: Migrime EF Core

**Vendimi**: Zëvendësohet `EnsureCreated()` me `Database.Migrate()`. Migrimi shton tabelat Identity dhe OwnerId.

**Arsyeja**: Migrimet ruajnë skemën në mënyrë riprodhuese dhe transferimi i të dhënave mund të bëhet në të njëjtën migrim/nisje.

**Kalimi i bazës EnsureCreated**:
- Para `Database.Migrate()` kontrollohet nëse tabela `Expenses` ekziston dhe
  `__EFMigrationsHistory` mungon.
- Në këtë rast krijohet tabela standarde e historisë EF dhe migrimi bazë i skemës ekzistuese
  shënohet si i aplikuar pa ri-ekzekutuar krijimin e `Expenses`. Kjo shmang gabimet e
  "tabela already exists" dhe ruan rreshtat ekzistues.
- Migrimi i mëpasshëm krijon tabelat Identity dhe shton `OwnerId TEXT NULL` te `Expenses`.
- Për bazë të re, migrimi bazë krijon skemën fillestare të shpenzimeve dhe migrimi i
  Identity/OwnerId plotëson tabelat e tjera.
- Pas suksesit të migrimeve, konfigurimi i vlefshëm i administratorit fillestar krijohet;
  vetëm më pas të gjitha shpenzimet me `OwnerId IS NULL` transferohen te ai.
- Nëse email-i ose fjalëkalimi mungon ose fjalëkalimi nuk plotëson rregullat, nisja vazhdon
  normalisht pa administrator dhe pa transferim. Gjatë çdo nisjeje të mëvonshme, nëse konfigurimi
  bëhet i vlefshëm, transferimi i shpenzimeve pa pronar kryhet përsëri.
- Në Azure ndiqet e njëjta procedurë mbi SQLite të qëndrueshme; ndryshe nga user-secrets
  lokalisht, vlerat merren nga App Settings/environment variables.

**Alternativat e shqyrtuara**:
- SQL i shkruar manualisht: refuzohet për shkak kontrolli më të dobët të versioneve EF.
- Fshirje e skemës ekzistuese: refuzohet sepse shpenzimet duhen ruajtur.

## Vendimi 4: Administratori fillestar

**Vendimi**: Email dhe fjalëkalimi lexohen nga konfigurimi i nisjes. Lokalisht përdoren user-secrets; Azure përdor App Settings/environment variables.

**Arsyeja**: Plotëson kërkesën për sekretim dhe punon në zhvillim dhe Azure.

**Rregullat e nisjes**:
- Administratori krijohet vetëm nga konfigurimi i nisjes: user-secrets lokalisht dhe
  App Settings/environment variables në Azure.
- Nëse mungon email-i ose fjalëkalimi, aplikacioni nis normalisht pa krijuar administrator.
- Seed-i nuk krijohet në appsettings.json dhe nuk i krijon administratorët nga regjistrimi publik;
  regjistrimi publik gjithmonë krijon rolin `User`.
- Fjalëkalimi kontrollohet për minimumi 12 karaktere dhe të paktën një shkronjë të madhe,
  një të vogël, një numër dhe një simbol. Gabimet vlerësohen pa printuar vlerën e fjalëkalimit.
- Fjalëkalimi nuk shkruhet kurrë në log, appsettings.json, kod ose dokumentacion.
- Gjatë nisjes lexohen vetëm `InitialAdmin:Email` dhe `InitialAdmin:Password`.
- Pasi seed-i është i vlefshëm, krijohen rolet nëse mungojnë dhe llogaria me email-in e caktuar
  caktohet roli `Admin`. Seed-i nuk krijon administrator të dytë nëse ekziston tashmë një llogari
  me rolin `Admin`.
- Nëse email-i i konfiguruar i përket një llogarie ekzistuese me rol `User`, seed-i nuk e promovon
  atë llogari në `Admin`.
- Konfigurimi i munguar, i pavlefshëm ose passwordi i invaliduar nuk krijon administrator;
  nisja vazhdon dhe shpenzimet pa pronar mbeten të pandryshuara.
- Paralajmërimet për konfigurim të paplotë ose të pavlefshëm logohen pa email, password ose të dhëna sekrete.

**Alternativat e shqyrtuara**:
- Sekret i vendosur në kod: refuzohet plotësisht.
- Sekret në appsettings.json: refuzohet sepse mund të versionohet.

## Vendimi 5: Rregullat e cookie, bllokimit dhe fjalëkalimit

**Vendimi**: Cookie skadon pas 30 minutash pa aktivitet dhe përdor sliding expiration; në HTTP lokal përdoret `SecurePolicy` që lejon zhvillimin lokal. Pas 5 hyrjeve të dështuara, llogaria bllokohet për 15 minuta.

**Arsyeja**: I përputhshëm me kërkesat e seancës dhe testimit lokal.

**Alternativat e shqyrtuara**:
- Cookie pa skadim: refuzohet për shkak rreziku.
- JWT vetëm: jopërshtatshëm për MVC.

## Vendimi 6: Kontrollet e autorizimit

**Vendimi**: `[Authorize]` dhe kontrolli i roleve përdoren për route-t, ndërsa Edit/Delete bënë kontroll të pavarur të pronarit ose rolit Admin në server.

**Arsyeja**: UI vetëm e fsheh veprimet; serveri mbetet burimi i vërtetë i autorizimit.

**Alternativat e shqyrtuara**:
- Vetëm kontroll UI: refuzohet sepse qasja direkte URL mund të anashkalojë UI.
