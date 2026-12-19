# Kontratat MVC

## Akses publik

| Metoda | Route | Qëllimi | Kushti |
|---|---|---|---|
| GET | `/Expenses/Index` | Lista dhe filtrimi i shpenzimeve | Publik |
| GET | `/Account/Register` | Forma e regjistrimit | Vizitor |
| POST | `/Account/Register` | Krijon përdorues me rolin User | Antiforgery |
| GET | `/Account/Login` | Forma e hyrjes | Vizitor |
| POST | `/Account/Login` | Hyrje me cookie | Antiforgery |
| POST | `/Account/Logout` | Përfundon sesionin | Antiforgery; i identifikuar |
| GET | `/Account/Delete` | Forma e konfirmimit të fshirjes së llogarisë | I identifikuar |
| POST | `/Account/Delete` | Fshin llogarinë e përdoruesit aktual dhe transferon shpenzimet te administratori marrës i vlefshëm sipas rregullit I2. Për çdo shpenzim përditësohet `OwnerId` te administratori i përzgjedhur dhe pastaj fshihet llogaria. Transferimi i shpenzimeve dhe fshirja e llogarisë kryhen në të njëjtin transaksion atomik të bazës së të dhënave; nëse ndonjë operacion dështon, i gjithë transaksioni rikthehet dhe as ndryshimi i `OwnerId`, as fshirja e llogarisë nuk ruhet. Refuzon adminin e fundit aktiv dhe rastet pa marrës të vlefshëm. | I identifikuar; vetëllogaria; antiforgery |

## Veprimet e mbrojtura

| Metoda | Route | Qëllimi | Kontrolli i autorizimit |
|---|---|---|---|
| GET | `/Expenses/Create` | Forma e krijimit | I identifikuar |
| POST | `/Expenses/Create` | Krijon shpenzim me OwnerId të përdoruesit aktual | I identifikuar; antiforgery |
| GET | `/Expenses/Edit/{id}` | Forma e ndryshimit | Owner ose Admin |
| POST | `/Expenses/Edit/{id}` | Ndryshon shpenzimin | Owner ose Admin; antiforgery |
| GET | `/Expenses/Delete/{id}` | Konfirmimi i fshirjes | Owner ose Admin |
| POST | `/Expenses/Delete/{id}` | Fshin shpenzimin | Owner ose Admin; antiforgery |

## Rregulla

- Publiku sheh listën, por jo emrin e krijuesit.
- `User` mund të menaxhojë vetëm shpenzimet me OwnerId të barabartë me identitetin aktual.
- `Admin` mund të menaxhojë çdo shpenzim.
- Kontrolli i pronësisë bëhet në server për çdo Edit/Delete.
- Fshirja e llogarisë transferon shpenzimet sipas rregullit I2 duke përditësuar `OwnerId` për çdo shpenzim të përdoruesit.
- Përditësimi i të gjitha `OwnerId`, transferimi i pronësisë dhe fshirja e llogarisë kryhen në të njëjtin transaksion atomik të bazës së të dhënave.
- Nëse ndonjë operacion dështon, i gjithë transaksioni rikthehet: as transferimi i shpenzimeve, as fshirja e llogarisë nuk ruhet.
