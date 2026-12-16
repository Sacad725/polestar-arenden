# Polestar – ärenden om garanti och goodwill

Inlämningsuppgift 1 (Kunskapskontroll 1). Ett system där verkstäder skickar ärenden om garanti och goodwill.
Polestar beslutar med motivering. Alla ser historiken, och teamledaren ser beslutstiden.

> Fiktivt case inspirerat av ett riktigt företag och byggt på offentlig information. Polestar har inte beställt något.
> All data är påhittad.

## Del A – Förstå kunden

| Del | Länk |
|---|---|
| 01 Företaget, personas, problem, scope | [docs/01-foretaget.md](docs/01-foretaget.md) |
| 02 Kundfrågor och svar | [docs/02-kundfragor.md](docs/02-kundfragor.md) |
| 03 Use cases | [docs/03-use-cases.md](docs/03-use-cases.md) |
| 04 User stories och missbruksberättelser | [docs/04-user-stories.md](docs/04-user-stories.md) |
| 05 Design: skisser och wireframes | [docs/05-design/](docs/05-design/README.md) |
| 06 Teknisk plan: ER, arkitektur, API, behörighet, mätvärden | [docs/06-teknisk-plan.md](docs/06-teknisk-plan.md) |
| AI-logg | [docs/ai-logg.md](docs/ai-logg.md) |
| Skärmdumpar av GitHub Project | [docs/board/](docs/board/) |

- **Klickbar prototyp:** https://sacad725.github.io/polestar-arenden/docs/05-design/prototyp/
- **GitHub Project:** https://github.com/users/Sacad725/projects/6

## Roller
- **Verkstad:** skapar ärenden och ser bara sina egna.
- **Handläggare:** tar ärenden från kön och beslutar med motivering.
- **Teamledare:** ser allt, godkänner stora belopp och ser statistiken.

## Del B – Bygg och leverera

Appen är byggd och ligger ute på nätet.

| Vad | Länk |
|---|---|
| Appen (driftsatt på Render) | https://polestar-arenden.onrender.com |
| GitHub Project | https://github.com/users/Sacad725/projects/6 |
| Demovideo | *Kommer* |

> Appen ligger på Renders gratisnivå. Den somnar efter 15 minuter utan besök.
> Första gången kan det ta ungefär en minut innan sidan visas. Vänta lite bara.

### Testkonton

Alla konton och lösenord är påhittade. De finns bara i den här appen.
Lösenordet är samma för alla: **`Test1234!`**

| Roll | E-post | Namn |
|---|---|---|
| Verkstad | `johan@molndal.example` | Johan Berg, Mölndal Bilservice |
| Verkstad | `lina@bilverkstanvast.example` | Lina Karlsson, Bilverkstan Väst |
| Handläggare | `aisha@arenden.example` | Aisha Hassan |
| Handläggare | `omar@arenden.example` | Omar Nilsson |
| Teamledare | `charlie@arenden.example` | Charlie Lind |

Det finns 9 påhittade ärenden från början. Några är nya, några är beslutade,
ett är under handläggning och ett väntar på komplettering. Johan har ärendena med udda nummer
och Lina har de med jämna nummer.

### Vad man kan göra

- **Verkstad:** skapa ärende, se sina egna ärenden, komplettera när handläggaren frågar, se beslut och motivering.
- **Handläggare:** se kön (äldst först, och bilar som står kvar på verkstaden överst), ta ett ärende, besluta med motivering eller begära komplettering.
- **Teamledare:** se alla ärenden med historik, statistik över beslutstiden (också per handläggare),
  och godkänna eller skicka tillbaka beslut över 20 000 kr (US-3.6).

Alla Must-stories och alla sex missbruksberättelser är klara. US-3.6 blev Must efter lärarens feedback på Del A,
eftersom kunden sa i tråden att belopp över 20 000 kr kräver teamledarens godkännande. Jag byggde också US-3.5 (Should),
eftersom MB-5 behöver den. Övriga Should och Could är inte byggda. De ligger kvar i Backlog.

### Teknik

- **Backend:** .NET 10 Web API i lager (Api, Application, Domain, Infrastructure), DTO:er, validering och felhantering med ProblemDetails
- **Databas:** EF Core med migrationer. SQLite lokalt och Postgres i drift
- **Inloggning:** JWT med tre roller. Behörighetsmatrisen i [06](docs/06-teknisk-plan.md) gäller (401, 403 och 404)
- **Frontend:** React med Vite och TypeScript
- **CI:** GitHub Actions bygger och kör alla tester på varje PR
- **Drift:** Render, med [`Dockerfile`](Dockerfile) och [`render.yaml`](render.yaml)

Inga hemligheter ligger i repot. JWT-nyckeln och databasens lösenord skapas av Render och finns bara där.
Lokalt slumpas en ny JWT-nyckel varje gång appen startar.

### Köra lokalt

Du behöver **.NET 10 SDK** och **Node.js 24**.

**1. Starta API:t** (i ett terminalfönster, från repots rot):

```bash
dotnet run --project src/PolestarArenden.Api --launch-profile http
```

API:t startar på http://localhost:5135. Databasen (`polestar.db`) skapas av sig själv
med testkonton och påhittade ärenden.

**2. Starta frontend** (i ett annat terminalfönster):

```bash
cd frontend
npm ci
npm run dev
```

Öppna http://localhost:5173 och logga in med ett testkonto.

Vill du börja om med ny testdata? Stoppa API:t, ta bort `src/PolestarArenden.Api/polestar.db` och starta igen.

### Tester

```bash
dotnet test PolestarArenden.slnx
```

Det finns 51 enhetstester och 89 integrationstester (med WebApplicationFactory).
Testerna går igenom acceptanskriterierna i varje story. Varje missbruksberättelse har egna tester:

| MB | Vad som ska nekas | Tester |
|---|---|---|
| MB-1 | En verkstad ser en annan verkstads ärende | `ListCasesTests`, `DecideCaseTests` (CaseAccessTests), `ComplementTests`, `HistoryTests` |
| MB-2 | En verkstad beslutar sitt eget ärende | `DecideCaseTests` |
| MB-3 | Någon som inte är teamledare ser statistiken | `StatsTests` |
| MB-4 | Två handläggare tar samma ärende | `DecideCaseTests` (både enhetstest och integrationstest) |
| MB-5 | En handläggare ser beslutstid per handläggare | `StatsTests` (PerHandlerStatsTests) |
| MB-6 | Någon ändrar eller tar bort historik eller beslut | `HistoryTests` |

### Så har jag jobbat

Alla issues skapades i Del A innan jag skrev kod. Varje story fick en egen gren och en egen PR
med "Closes #n". CI måste vara grön innan jag mergar. Boarden visar flödet
Backlog → In progress → In review → Done.
