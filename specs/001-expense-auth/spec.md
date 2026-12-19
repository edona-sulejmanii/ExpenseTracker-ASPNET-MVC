# Feature Specification: Autentikimi për shpenzimet

**Feature Branch**: `001-expense-auth`

**Created**: 2026-12-14

**Status**: Draft

**Input**: User description: "Shto autentikim në aplikacionin e shpenzimeve. Vizitorët e paregjistruar mund vetëm të shohin listën e shpenzimeve. Përdoruesit e regjistruar mund të krijojnë, ndryshojnë dhe fshijnë shpenzimet e tyre. Një administrator mund të ndryshojë dhe fshijë shpenzimet e të gjithëve. Përdoruesi mund të regjistrohet, të hyjë dhe të dalë. Çdo shpenzim i ri ruan kush e ka krijuar. Aplikacioni duhet të ketë një administrator fillestar, por pa fjalëkalim të shkruar në kod."

## Clarifications

### Session 2026-12-14

- Q: Çfarë duhet të bëhet me shpenzimet pa pronar, si ato ekzistuese dhe ato të përdoruesve të fshirë? → A: Shpenzimet pa pronar të startup-it ruhen dhe transferohen te administratori fillestar vetëm pas një seed-i të suksesshëm. Shpenzimet e një llogarie të fshirë ruhen dhe transferohen te marrësi i vlefshëm i përcaktuar nga rregulli I2.
- Q: A duhet të shfaqet emri i krijuesit në listën e shpenzimeve për vizitorët? → A: Emri i krijuesit nuk shfaqet për vizitorët.
- Q: Cilat rregulla duhet të ndiqen për fjalëkalimet e përdoruesve? → A: Minimumi 12 karaktere, me shkronjë të madhe, të vogël, numër dhe simbol.
- Q: Cili rregull duhet të zbatohet pas hyrjeve të dështuara dhe sa kohë duhet të zgjasë një seancë aktive? → A: Bllokim 15-minutësh pas 5 dështimeve; seancë 30-minutëshe pa aktivitet.
- Q: Çfarë duhet të ndodhë me shpenzimet kur fshihet llogaria e pronarit? → A: Shpenzimet ruhen dhe transferohen te marrësi i vlefshëm i përzgjedhur sipas rregullit I2. Nëse nuk ekziston marrës i vlefshëm, fshirja refuzohet dhe të dhënat nuk ndryshohen.
- Q: Si duhet të krijohet administratori fillestar dhe a mund të zgjedhë regjistrimi publik rolin administrator? → A: Administratori krijohet nga një konfigurim i sigurt në nisjen e parë, me një email të caktuar; regjistrimi publik krijon vetëm përdorues të zakonshëm.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Vizitori shikon listën e shpenzimeve (Priority: P1)

Një vizitor që nuk ka hyrë në llogari hap listën e shpenzimeve dhe mund të shohë shpenzimet ekzistuese, por nuk sheh ose nuk mund të përdorë veprime për krijim, ndryshim dhe fshirje.

**Why this priority**: Kjo ruan aksesin informativ për vizitorët dhe është bazë për kufijtë e autorizimit.

**Independent Test**: Mund të testohet plotësisht duke hapur listën pa sesion dhe duke provuar aksesin te veprimet e krijimit, ndryshimit dhe fshirjes.

**Acceptance Scenarios**:

1. **Given** vizitori nuk është i identifikuar, **When** ai hap listën e shpenzimeve, **Then** lista shfaqet me shpenzimet ekzistuese.
2. **Given** vizitori nuk është i identifikuar, **When** ai provon të krijojë, ndryshojë ose fshijë një shpenzim, **Then** sistemi refuzon veprimin dhe kërkon identifikim.
3. **Given** vizitori nuk është i identifikuar, **When** ai shikon listën e shpenzimeve, **Then** emri i krijuesit nuk shfaqet.

---

### User Story 2 - Përdoruesi regjistrohet dhe menaxhon shpenzimet e veta (Priority: P1)

Një person krijon një llogari, hyn në aplikacion dhe mund të krijojë, ndryshojë ose fshijë vetëm shpenzimet që i përkasin atij.

**Why this priority**: Ky është rrjedha kryesore e përdorimit të autorizuar dhe siguron privatësinë e të dhënave ndërmjet përdoruesve.

**Independent Test**: Mund të testohet duke regjistruar dhe identifikuar një përdorues, duke krijuar një shpenzim dhe duke verifikuar që vetëm ai mund ta ndryshojë ose ta fshijë.

**Acceptance Scenarios**:

1. **Given** përdoruesi nuk ka llogari, **When** ai plotëson informacionet e nevojshme të regjistrimit, **Then** llogaria krijohet dhe ai mund të hyjë.
2. **Given** përdoruesi është i identifikuar, **When** ai krijon një shpenzim, **Then** shpenzimi ruan identitetin e përdoruesit si krijues.
3. **Given** përdoruesi ka krijuar një shpenzim, **When** ai ndryshon ose fshin atë shpenzim, **Then** ndryshimi dhe fshirja lejohen.
4. **Given** përdoruesi përpiqet të ndryshojë ose të fshijë një shpenzim të një përdoruesi tjetër, **When** sistemi kontrollon pronësinë, **Then** veprimi refuzohet.
5. **Given** përdoruesi është i identifikuar, **When** ai zgjedh daljen, **Then** sesioni përfundon dhe veprimet e mbrojtura kërkojnë identifikim përsëri.
6. **Given** llogaria e identifikuar është administratori i vetëm aktiv, **When** ajo kërkon të fshijë llogarinë e vet, **Then** sistemi refuzon fshirjen dhe ruan të pandryshuara llogarinë, rolet dhe të gjitha shpenzimet.

---

### User Story 3 - Administratori menaxhon shpenzimet e të gjithëve (Priority: P2)

Një administrator mund të ndryshojë dhe të fshijë çdo shpenzim në sistem, ndërsa përdoruesit e zakonshëm mbajnë kufirin e pronësisë për shpenzimet e veta.

**Why this priority**: Autorizimi administrativ siguron mbikëqyrje dhe mirëmbajtje të të dhënave.

**Independent Test**: Mund të testohet duke identifikuar një administrator dhe duke ndryshuar dhe fshirë shpenzime të krijuara nga përdorues të ndryshëm.

**Acceptance Scenarios**:

1. **Given** përdoruesi ka rolin administrator, **When** ai ndryshon një shpenzim të një përdoruesi tjetër, **Then** ndryshimi lejohet.
2. **Given** përdoruesi ka rolin administrator, **When** ai fshin një shpenzim të një përdoruesi tjetër, **Then** shpenzimi hiqet.
3. **Given** përdoruesi i zakonshëm provon veprime administrative mbi shpenzime të të tjerëve, **When** sistemi kontrollon rolin, **Then** veprimi refuzohet.

---

### User Story 4 - Sistemi ka një administrator fillestar të sigurt (Priority: P2)

Në një instalim të ri ekziston një llogari administratori që mund të përdoret pa ruajtur asnjë fjalëkalim të administratorit në kod ose në depon.

**Why this priority**: Kjo lejon administrimin e sistemit në instalimin fillestar pa ekspozuar sekrete.

**Independent Test**: Mund të testohet duke krijuar një instalim të ri dhe duke verifikuar që administratori krijohet pa ndonjë fjalëkalim të vendosur në burimin e projektit.

**Acceptance Scenarios**:

1. **Given** sistemi fillon për herë të parë pa llogari administratori, **When** procesi i konfigurimit të fillestarit ekzekutohet, **Then** krijohet një llogari administratori.
2. **Given** administratorit i caktohet fjalëkalimi përmes konfigurimit të sigurt, **When** ai hyn me këto kredenciale, **Then** ai ka rolin administrator.
3. **Given** verifikohet burimi i projektit, **When** kërkohet një fjalëkalim administratori, **Then** nuk gjendet asnjë fjalëkalim i koduar në kod ose në dokumente të deponisë.

---

### Edge Cases

- Çfarë ndodh kur një përdorues i çidentifikuar provon të përdorë një veprim të mbrojtur direkt?
- Çfarë ndodh kur një përdorues përpiqet të ndryshojë ID-në e shpenzimit për të synuar një pronar tjetër?
- Çfarë ndodh kur një administrator përpiqet të kryejë një veprim pas daljes nga llogaria?
- Çfarë ndodh kur regjistrimi përdor të dhëna të paplotësuara ose të pavlefshme?
- Çfarë ndodh kur administratori fillestar përpiqet të krijohet dy herë?
- Çfarë ndodh kur email-i i administratorit fillestar i përket një llogarie ekzistuese User?
- Çfarë ndodh kur konfigurimi i administratorit fillestar mungon, është i pavlefshëm ose dështojnë validimet e password-it?
- Çfarë ndodh kur admini i fundit aktiv kërkon të fshijë llogarinë e vet?
- Çfarë ndodh kur nuk ekziston administrator marrës i vlefshëm gjatë fshirjes së llogarisë?
- Çfarë ndodh kur disa administratorë ekzistojnë dhe email-i i administratorit fillestar nuk është i konfiguruar?
- Shpenzimet ekzistuese pa pronar ruhen dhe transferohen te administratori fillestar vetëm pas një seed-i të suksesshëm. Shpenzimet e një llogarie të fshirë transferohen te marrësi i vlefshëm i përzgjedhur sipas rregullit I2.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Sistemi MUST të lejojë përdorues të regjistrohen me informacion unik dhe të vlefshëm.
- **FR-002**: Sistemi MUST të lejojë përdorues të identifikohen dhe të përfundojnë identifikimin.
- **FR-003**: Sistemi MUST të mbajë gjendjen e identifikimit vetëm për veprimet që përdoruesi ka autorizim.
- **FR-004**: Vizitorët MUST të jenë në gjendje të shohin listën e shpenzimeve pa identifikim.
- **FR-005**: Vizitorët MUST të mos jenë në gjendje të krijojnë, ndryshojnë ose fshijnë shpenzime.
- **FR-006**: Përdoruesit e identifikuar MUST të mund të krijojnë shpenzime.
- **FR-007**: Çdo shpenzim i ri MUST të ruajë identitetin e përdoruesit që e krijoi.
- **FR-008**: Përdoruesit e identifikuar MUST të mund të ndryshojnë dhe fshijnë vetëm shpenzimet e tyre.
- **FR-009**: Administratorët MUST të mund të ndryshojnë dhe fshijnë shpenzimet e çdo përdoruesi.
- **FR-010**: Sistemi MUST të refuzojë çdo veprim të paautorizuar dhe të mos zbulojë shpenzime të paautorizuara.
- **FR-011**: Sistemi MUST të ruajë rolin administrator dhe rolin përdorues për çdo llogari.
- **FR-013**: Kredencialet e administratorit fillestar MUST të sigurohen përmes konfigurimit të jashtëm dhe jo përmes kodit të burimit.
- **FR-014**: Sistemi MUST të verifikojë të gjitha të dhënat hyrëse të përdoruesve dhe shpenzimeve përpara ruajtjes.
- **FR-015**: Shpenzimet pa pronar, përfshirë shpenzimet ekzistuese dhe ato të llogarive të fshira, MUST të ruhen pa humbur të dhëna. Gjatë nisjes, transferimi kryhet vetëm nëse konfigurimi i administratorit fillestar është i vlefshëm dhe seed-i përfundon me sukses. Gjatë fshirjes së llogarisë, transferimi kryhet vetëm te administratori marrës i vlefshëm i përcaktuar nga rregulli I2. Për çdo shpenzim të llogarisë së fshirë MUST të përditësohet `OwnerId`; përditësimet e `OwnerId` dhe fshirja e llogarisë MUST të kryhen në të njëjtin transaksion EF Core. Nëse ndonjë operacion dështon, i gjithë transaksioni MUST të rikthehet: as transferimi i `OwnerId`, as fshirja e llogarisë nuk ruhet. Nëse nuk ekziston marrës i vlefshëm, fshirja dhe transferimi refuzohen pa ndryshuar të dhëna.
- **FR-016**: Passwordet e përdoruesve dhe passwordi i administratorit fillestar MUST të kenë së paku 12 karaktere dhe të përmbajnë të paktën një shkronjë të madhe, një shkronjë të vogël, një numër dhe një simbol. Këto rregulla MUST të përputhen me ASP.NET Core Identity `PasswordOptions` të konfiguruara nga aplikacioni.
- **FR-017**: Pas 5 hyrjeve të dështuara për një llogari, sistemi MUST të bllokojë hyrjet e reja për 15 minuta.
- **FR-018**: Sesioni i identifikuar MUST të skadojë pas 30 minutash pa aktivitet.
- **FR-019**: Në nisjen e parë, administrator fillestar MUST të krijohet vetëm nga konfigurimi i sigurt i vlefshëm që ofron `InitialAdmin:Email` dhe `InitialAdmin:Password`. Passwordi MUST të validohet para krijimit sipas të njëjtës politikë me ASP.NET Core Identity. Seed-i MUST të jetë idempotent dhe MUST të mos krijojë llogari shtesë kur ekziston një administrator. Nëse një llogari ekzistuese me rol User ka të njëjtin email, sistemi MUST të mos e promovojë automatikisht atë llogari në Admin. Nëse konfigurimi mungon, është i pavlefshëm ose seed-i dështon, aplikacioni MUST të vazhdojë pa krijuar administrator, MUST të mbajë shpenzimet pa pronar pa ndryshim dhe MUST të regjistrojë një paralajmërim të qartë në log pa vlera sekrete.
- **FR-020**: Regjistrimi publik MUST të krijojë vetëm përdorues me rolin User dhe nuk MUST të lejojë përdoruesin të zgjedhë, dërgojë ose caktojë rolin Admin.

### Key Entities *(include if feature involves data)*

- **Përdoruesi**: Personi që mund të ketë të drejtë përdorimi, regjistrimi dhe identifikimi; përfshin identitetin unik dhe rolin.
- **Roli**: Përcakton të drejtat e përdoruesit; përfshin përdorues dhe administrator.
- **Shpenzimi**: Rekordi i shpenzimit personal; përfshin pronarin dhe identitetin e përdoruesit që e krijoi.
- **Sesioni i identifikimit**: Gjendja e përkohshme që lidh një përdorues të identifikuar me veprimet e autorizuara.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Të paktën 95% e vizitorëve kuptojnë dhe kryejnë leximin e listës pa identifikim në testin e parë.
- **SC-002**: 100% e përpjekjeve për krijim, ndryshim ose fshirje të paautorizuar refuzohen.
- **SC-003**: 100% e shpenzimeve të reja përmbajnë lidhjen me krijuesin pas ruajtjes.
- **SC-004**: 100% e përdoruesve të zakonshëm kontrollohen në pronësi para ndryshimit ose fshirjes.
- **SC-005**: Të gjithë administratorët e identifikuar mund të ndryshojnë dhe fshijnë një shpenzim të përdoruesit tjetër në të njëjtën rrjedhë.
- **SC-006**: Asnjë fjalëkalim administratori fillestar nuk gjendet në kod, konfigurim të versionuar ose dokumentacion të deponisë.

## Assumptions

- Identifikimi do të përdorë emër ose adresë email unike si identifikues dhe fjalëkalim të zgjedhur nga përdoruesi.
- Administratori fillestar krijohet në nisjen e parë nga konfigurimi i sigurt me email të caktuar; fjalëkalimi furnizohet jashtë kodit dhe deponisë.
- Nëse email-i i konfiguruar i përket një llogarie ekzistuese me rol User, llogaria nuk promovohet automatikisht në Admin.
- Nëse konfigurimi mungon, është i pavlefshëm ose passwordi nuk kalon validimin, aplikacioni vazhdon pa krijuar administrator dhe shpenzimet pa pronar mbeten të pandryshuara.
- Regjistrimi publik cakton automatikisht rolin përdorues dhe nuk ekspozon një fushë ose mundësi për zgjedhjen e rolit administrator.
- Administratori fillestar krijohet vetëm përmes konfigurimit të sigurt të nisjes. Nëse një administrator ekziston tashmë, seed-i i konfigurimit nuk krijon një administrator të dytë.
- Passwordet e përdoruesve dhe të administratorit fillestar përdorin ASP.NET Core Identity PasswordOptions: minimumi 12 karaktere, me shkronjë të madhe, shkronjë të vogël, numër dhe simbol.
- Lista e shpenzimeve do të jetë publike vetëm për lexim; shpenzimet e përdoruesve individualë nuk duhet të fshehen nga vizitorët nëse nuk kërkohet më tej.
