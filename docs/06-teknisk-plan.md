# 06 – Teknisk plan

## Domänmodell / ER-diagram

```mermaid
erDiagram
    WORKSHOP ||--o{ USER : "har anställda"
    WORKSHOP ||--o{ CLAIMCASE : "skapar"
    USER ||--o{ CLAIMCASE : "skapade (CreatedBy)"
    USER |o--o{ CLAIMCASE : "ansvarig (AssignedTo)"
    CLAIMCASE ||--o| DECISION : "har"
    USER ||--o{ DECISION : "beslutade"
    CLAIMCASE ||--o{ CASEEVENT : "historik"
    USER ||--o{ CASEEVENT : "gjorde"

    WORKSHOP {
        int Id PK
        string Name
        string City
    }
    USER {
        int Id PK
        string Email
        string Name
        string PasswordHash
        string Role "Workshop | Handler | TeamLead"
        int WorkshopId FK "bara för Workshop"
    }
    CLAIMCASE {
        int Id PK
        string CaseNumber
        int WorkshopId FK
        int CreatedById FK
        int AssignedToId FK "null tills taget"
        string Vin "påhittat chassinummer"
        string CarModel
        date FirstRegistrationDate
        int MileageKm
        string FaultDescription
        string FaultCategory
        decimal EstimatedCost
        string ProposedType "Warranty | Goodwill"
        string FinalType "sätts vid beslut"
        bool CarStaysAtWorkshop
        string Status
        datetime SubmittedAt
    }
    DECISION {
        int Id PK
        int CaseId FK
        string Outcome "Approved | PartiallyApproved | Rejected"
        decimal ApprovedAmount
        string Motivation
        int DecidedById FK
        datetime DecidedAt
        int ApprovedByTeamLeadId FK "bara stora belopp"
    }
    CASEEVENT {
        int Id PK
        int CaseId FK
        int UserId FK
        string EventType
        string FromStatus
        string ToStatus
        string Comment
        datetime CreatedAt
    }
```

**Status (enum):** `Submitted` (Inskickat), `InProgress` (Under handläggning), `WaitingForWorkshop` (Väntar på verkstad),
`WaitingForTeamLead` (Väntar på teamledare), `Decided` (Beslutat).

**Gränsen för stort belopp** är fast, 20 000 kr (`ClaimCase.TeamLeadLimit`). Teamledaren kan inte ändra den (kundsvar i tråden).

**Beslutstid** sparas inte som ett fält. Den räknas ut från `CaseEvent`: summan av tiden i statusarna
Submitted, InProgress och WaitingForTeamLead, räknat i vardagar (mån–fre). Tiden i WaitingForWorkshop räknas inte med (kundsvar 4 och 7).

## Arkitekturskiss

```mermaid
flowchart LR
    B[Webbläsare<br/>React + Vite + TypeScript] -- "HTTPS + JWT" --> API

    subgraph Backend [.NET 10 Web API]
        API[Api-lager<br/>Controllers, auth, felhantering] --> APP[Application-lager<br/>Services, DTO:er, validering]
        APP --> DOM[Domain-lager<br/>Entiteter, enums, regler]
        APP --> INF[Infrastructure-lager<br/>EF Core DbContext, repositories]
    end

    INF --> DB[(Databas<br/>SQLite lokalt / Postgres i drift)]
    GH[GitHub Actions<br/>build + test] -.-> Backend
```

- **Api:** tar emot HTTP, kollar inloggning och roll (`[Authorize(Roles = ...)]`) och gör om fel till rätt statuskod (ProblemDetails).
- **Application:** affärslogik (t.ex. "verkstad ser bara egna ärenden", beräkning av beslutstid), DTO:er och validering.
- **Domain:** entiteterna och reglerna för hur status får ändras.
- **Infrastructure:** EF Core, migreringar och påhittad testdata (seed).
- Var appen driftsätts (t.ex. Render eller Azure) bestäms i Del B.

## API-endpoints

| Metod | Endpoint | Roll | Beskrivning | Story |
|---|---|---|---|---|
| POST | `/api/auth/login` | Alla (ej inloggad) | Logga in, får JWT | US-4.1 |
| GET | `/api/auth/me` | Inloggad | Vem är jag och vilken roll | US-4.1 |
| POST | `/api/cases` | Workshop | Skapa ärende | US-1.1, US-1.3 |
| GET | `/api/cases` | Workshop / Handler / TeamLead | Lista. Workshop får bara egna ärenden | US-1.2 |
| GET | `/api/cases/{id}` | Workshop (egna) / Handler / TeamLead | Detaljer + beslut | US-1.5 |
| GET | `/api/cases/{id}/events` | Workshop (egna) / Handler / TeamLead | Historik | US-3.2 |
| PUT | `/api/cases/{id}/complement` | Workshop (egna) | Komplettera | US-1.4 |
| GET | `/api/queue` | Handler | Kö: står kvar först, sedan äldst | US-2.1 |
| POST | `/api/cases/{id}/assign` | Handler | Ta ärende | US-2.2 |
| POST | `/api/cases/{id}/request-info` | Handler (ansvarig) | Begär komplettering | US-2.4 |
| POST | `/api/cases/{id}/decision` | Handler (ansvarig) | Besluta med motivering | US-2.3, US-2.5 |
| POST | `/api/cases/{id}/teamlead-approval` | TeamLead | Godkänn eller skicka tillbaka stort belopp | US-3.6 |
| GET | `/api/stats/decision-time` | TeamLead | Genomsnitt, median, andel inom 2 dagar | US-3.1 |
| GET | `/api/stats/per-workshop` | TeamLead | Antal ärenden per verkstad | US-3.3 |
| GET | `/api/stats/per-model` | TeamLead | Fel per modell | US-3.4 |
| GET | `/api/stats/per-handler` | TeamLead | Beslutstid per handläggare | US-3.5 |

Det finns **inga** endpoints för att ändra eller ta bort beslut eller händelser (MB-6).

## Behörighetsmatris

**Vad får varje roll göra?** (✅ = ja, ❌ = nej med statuskod)

| Handling | Verkstad | Handläggare | Teamledare |
|---|---|---|---|
| Logga in | ✅ | ✅ | ✅ |
| Skapa ärende | ✅ | ❌ 403 | ❌ 403 |
| Lista ärenden | ✅ bara egen verkstad | ✅ alla | ✅ alla |
| Läsa ett ärende | ✅ egen verkstad, annars **404** | ✅ | ✅ |
| Komplettera ärende | ✅ egen verkstad, annars 404 | ❌ 403 | ❌ 403 |
| Se kön / ta ärende | ❌ 403 | ✅ | ❌ 403 |
| Begära komplettering | ❌ 403 | ✅ bara som ansvarig | ❌ 403 |
| Besluta | ❌ 403 | ✅ bara som ansvarig | ❌ 403 |
| Godkänna stort belopp | ❌ 403 | ❌ 403 | ✅ |
| Ändra eller ta bort beslut/historik | ❌ finns inte | ❌ finns inte | ❌ finns inte |
| Se beslutstid (totalt) | ❌ 403 | ❌ 403 | ✅ |
| Se statistik per verkstad / modell | ❌ 403 | ❌ 403 | ✅ |
| Se beslutstid per handläggare | ❌ 403 | ❌ 403 | ✅ |
| Inte inloggad: allt utom login | 401 | 401 | 401 |

**Vilken data ser varje roll?**

| Data | Verkstad | Handläggare | Teamledare |
|---|---|---|---|
| Ärenden från egen verkstad | ✅ | ✅ | ✅ |
| Ärenden från andra verkstäder | ❌ (404) | ✅ | ✅ |
| Beslut och motivering på ärendet | ✅ egna | ✅ | ✅ |
| Historik (vem och när) | ✅ egna ärenden | ✅ | ✅ |
| Namn på handläggaren som beslutade | ✅ egna ärenden | ✅ | ✅ |
| Beslutstid för ett enskilt ärende | ❌ | ✅ | ✅ |
| All statistik (totalt, per verkstad, per modell) | ❌ | ❌ | ✅ |
| Beslutstid per handläggare | ❌ | ❌ (handläggare ser inte varandras siffror) | ✅ |
| Användare och lösenordshash | ❌ | ❌ | ❌ (visas aldrig i API) |

Varför **404** och inte 403 för en annan verkstads ärende? Med 403 vet en angripare att ärendet finns. Med 404 får den inte veta något.

## Två mätvärden som visar om lösningen hjälper kunden

| # | Mätvärde | Hur det mäts | Mål | Varför |
|---|---|---|---|---|
| 1 | **Andel ärenden beslutade inom 2 arbetsdagar** | Räknas från CaseEvent: tid i Submitted + InProgress + WaitingForTeamLead, i vardagar. Visas i `/api/stats/decision-time`. | Kundens mål: beslut inom två arbetsdagar. Nuläget är okänt (mejl och telefon mäts inte), så första mätningen blir vårt nuläge. | Kundens viktigaste problem: "ingen vet hur långt ärendet har kommit" och "teamledarna vill se hur lång tid besluten tar". |
| 2 | **Andel ärenden som skickas tillbaka för komplettering** | Antal ärenden med minst en händelse `RequestInfo` delat med antal inskickade ärenden. | Ska minska över tid. | Om formuläret har rätt obligatoriska fält behöver handläggaren fråga mindre, och besluten går fortare. |
