# Feature Specification: Kërkim dhe filtrim i shpenzimeve

**Feature Branch**: `002-search-filter`

**Created**: 2026-12-19

**Status**: Implemented

## Purpose

Vizitori dhe përdoruesi i identifikuar duhet të kërkojnë shpenzimet sipas tekstit, të filtrojnë sipas kategorisë dhe intervalit të datave, si dhe të shohin shumën totale të rezultateve.

## Clarifications

### Session 2026-12-19

- Kërkimi zbatohet në përshkrimin e shpenzimit.
- Filtrimi përdor kategorinë exacte.
- Filtrimi sipas datës përfshin datat e fillimit dhe të mbarimit.
- Shuma totale llogaritet vetëm mbi shpenzimet që përputhen me të gjithë filtrat.
- Renditja mbetet `newest` ose `oldest`.
- Kërkimi dhe filtrimi nuk zbulojnë asnjë pronar.

## User Story

Si përdorues i faqes, dua të gjej shpenzime sipas përshkrimit dhe kategorisë, në mënyrë që të analizoj shpenzimet më shpejt.

### Acceptance scenarios

1. **Given** ekzistojnë shpenzime, **When** përdoruesi shkruan tekst në kërkim, **Then** listohen vetëm shpenzimet me përshkrim që përmban tekstin.
2. **Given** përdoruesi zgjidh një kategori, **When** aplikon filtrin, **Then** listohen vetëm shpenzimet e asaj kategorije.
3. **Given** përdoruesi nuk ka rezultat, **When** faqja rifreskohet, **Then** shfaqet mesazhi për mungesë rezultatesh.
4. **Given** përdoruesi ndryshon renditjen, **When** formati është i vlefshëm, **Then** renditja përsëritet sipas datës.

## Functional requirements

- FR-SF-001: Sistemi kërkon vetëm në fushën Description.
- FR-SF-002: Filtri i kategorisë është me përputhje të saktë.
- FR-SF-003: Kërkimi është insensitive ndaj hapësirave në fillim/fund.
- FR-SF-004: Operatorët SQL wildcard trajtohen si tekst, jo si pattern.
- FR-SF-005: Nëse nuk ka rezultat, shfaqet mesazhi në UI.
- FR-SF-006: Lista mund të filtrohet me datë fillimi dhe datë mbarimi gjithëpërfshirëse.
- FR-SF-007: UI shfaq shumën totale të rezultateve pas zbatimit të filtrave.

## Success criteria

- SC-SF-001: Të gjitha testet e kërkimit kalojnë.
- SC-SF-002: Filtrimet nuk zbulohen prona ose të dhëna private.
