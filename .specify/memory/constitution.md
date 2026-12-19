<!--
Sync Impact Report:
- Version change: placeholder -> 1.0.0
- Modified principles: none (initial concrete constitution)
- Added sections: Teknologjia dhe kufizimet, Rregullat e zhvillimit, Governance
- Removed sections: none
- Follow-up TODOs: none
-->

# Expense Tracker Constitution

## Core Principles

### I. Kodi i qartë dhe i mirëmbajtshëm
Kodi duhet të jetë i lexueshëm, me emërtim domethënës dhe të strukturuar sipas modeleve ekzistuese
ASP.NET Core MVC. Komentet e shkurtra në shqip përdoren vetëm për logjikën jo të qartë; kodi
nuk duhet të mbështetet në komentet e tepërta për të shpjeguar veprimin e tij.

### II. Testimi xUnit për çdo funksion të ri
Çdo funksion i ri, korrigjim dhe ndryshim i rëndësishëm logjik duhet të ketë teste të përshtatshme
xUnit. Testet duhet të vërtetojnë sjelljen e kërkuar dhe rastet kufitare përpara bashkimit të
kodit në degen kryesore.

### III. Validimi i të dhënave në server
Të gjitha të dhënat hyrëse që ndikojnë në persistencë ose llogaritje duhet të validohen në server.
Modeli përdor Data Annotations dhe validimi duhet të verifikohet në funksione/action-e, jo vetëm në
ndarjen e ndërfaqes së përdoruesit.

### IV. Mos i vendosni sekrete në kod ose në depo
Fjalëkalimet, çelësat API, certifikatat, lidhjet me informacion sekret dhe çdo e dhënë e ngjashme
duhet të trajtohen jashtë kodit dhe të deponisë. Konfigurimi lokal dhe zhvillimi duhet të përdorin
mekanizmat e sigurt të platformës .NET; asnjë sekret nuk lejohet në skedarë të versionuar.

### V. Dega dhe Pull Request për çdo ndryshim
Ndryshimet në kod, testet, skemën, dokumentacionin ose konfigurimin duhet të zhvillohen në
degë të veçanta dhe të dorëzohen përmes Pull Request. Main nuk duhet të përditësohet
drejtpërdrejt. Pull Request-i duhet të kalojë rishikim dhe kontrollime përpara bashkimit.

## Teknologjia dhe kufizimet

Zgjidhja është aplikacion ASP.NET Core 10 MVC që përdor Entity Framework Core dhe SQLite.
Ndërfaqja përdor Bootstrap dhe duhet të respektojë strukturën ekzistuese të Controllers, Models,
Views dhe Data. Nuk shtohen paketa ose varësi të reja kur funksionaliteti mund të realizohet
me paketat ekzistuese ose platformën .NET.

Të gjitha veprimet HTTP POST që ndryshojnë të dhëna duhet të mbrohen me atributin
`[ValidateAntiForgeryToken]`.

## Rregullat e zhvillimit

- Çdo veçori duhet të përcaktojë testet xUnit për sjelljen e pritshme.
- Çdo ndryshim duhet të përfshijë vetëm punën e nevojshme dhe të ruajë sjelljen ekzistuese.
- Ndryshimet në validim, siguri ose punë me të dhëna duhet të verifikohen me testet më të vogla
  të përshtatshme për projektin.
- Rishikimi i Pull Request-it duhet të kontrollojë qartësinë, testimin, validimin server-side,
  trajtimin e sekretëve dhe respektimin e rregullave të këtij dokumenti.

## Governance

Kushtetuta ka përparësi ndaj praktikave lokale që kundërshtojnë këto parime. Çdo ndryshim
kërkon dokumentim në Pull Request, rishikim dhe një plan migrimi kur ndryshimi prek mënyrën
ekzistuese të zhvillimit.

Versionimi ndjek Semantic Versioning: MAJOR për ndryshime që heqin ose rikonceptojnë parime
që nuk janë të pajtueshme prapa, MINOR për parime ose seksione të reja, dhe PATCH për sqarime,
formatim ose korrigjime jo strukturore.

Para bashkimit, rishikuesit duhet të verifikojnë përputhjen me parimet, testet xUnit, validimin
server-side, trajtimin e sekretëve dhe përdorimin e degës dhe Pull Request-it.

**Version**: 1.0.0 | **Ratified**: 2026-12-14 | **Last Amended**: 2026-12-14
