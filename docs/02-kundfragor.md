# 02 – Kundfrågor, svar och vad de ändrade

Jag ställde 10 frågor till kunden (Charlie, teamledare kundärenden) på Learnpoint den 30 november.
Kunden svarade i samma tråd och skickade sedan ett förtydligande om fråga 10.

| # | Min fråga | Kundens svar | Vad svaret ändrade i min lösning |
|---|---|---|---|
| 1 | Vad får verkstaden, handläggaren och teamledaren göra? Ser en verkstad bara sina egna ärenden? | Verkstaden skapar ärenden och ser bara sina egna. Handläggaren beslutar. Teamledaren ser allt, godkänner stora belopp och följer statistiken. | Tre roller: **Verkstad, Handläggare, Teamledare**. Varje ärende har ett `WorkshopId` och API:t filtrerar på det. Grunden för behörighetsmatrisen i [06](06-teknisk-plan.md). |
| 2 | Vilken information är obligatorisk när ett ärende skapas? | Chassinummer, mätarställning, felbeskrivning, uppskattad kostnad och typ (garanti eller goodwill). Bilder är "bra att ha". | De fem fälten blir **obligatoriska med validering** (US-1.1). Bilder blir en **Could** (US-1.6). |
| 3 | Vilka beslut kan handläggaren ta? Fri motivering eller lista? | Godkänt, Delvis godkänt (med belopp) eller Avslaget. Motiveringen skrivs fritt men måste finnas. | Beslut = en enum med tre värden. **Belopp krävs** vid Delvis godkänt. **Motivering får inte vara tom** (US-2.3, MB-4). |
| 4 | Vad händer om handläggaren behöver mer information? Räknas tiden? | Ärendet går tillbaka till verkstaden. Den tiden räknas inte i beslutstiden. | Ny status **"Väntar på verkstad"** (US-2.4, US-1.4). Klockan för beslutstid **pausas** i den statusen. |
| 5 | Vad är viktigast i första versionen? Vad ska inte vara med? | Skapa ärende, besluta med motivering och se beslutstiden. Utanför: betalningar och bilägarens inloggning. | Detta styr **MoSCoW** i [04](04-user-stories.md): de tre sakerna är Must. Betalning och bilägare är Won't. |
| 6 | Vad får aldrig hända? Ska vi spara vem som ändrade och när? | Att en verkstad ser en annan verkstads ärenden, och att ett beslut ändras utan att det syns. Ja, spara vem och när. | Missbruksberättelse **MB-1** (annan verkstads ärende ger 404). Tabellen **CaseEvent** sparar varje händelse med användare och tid (US-3.2). |
| 7 | Hur mäts beslutstiden? Finns ett mål? | Från att ärendet skickas in tills beslut, minus tiden hos verkstaden. Målet är beslut inom två arbetsdagar. | Beslutstid räknas från händelserna i CaseEvent. **Mätvärde 1** = andel ärenden beslutade inom 2 arbetsdagar (US-3.1). |
| 8 | Hur får handläggaren sina ärenden? Finns brådskande ärenden? | Gemensam kö, äldst först. Står bilen kvar på verkstaden markerar verkstaden det, och de ärendena går först. | Fältet **"Bilen står kvar"** (US-1.3). Kön sorteras: står kvar först, sedan äldst först (US-2.1). Handläggaren "tar" ett ärende (US-2.2). |
| 9 | Vem bestämmer typ? Finns regler för goodwill? | Verkstaden föreslår typ, handläggaren bestämmer. Riktlinje för goodwill: bilen är yngre än 5 år och har gått under 100 000 km. | Två fält: **föreslagen typ** och **beslutad typ** (US-2.5). Systemet **varnar** om bilen ligger utanför goodwill-riktlinjen (US-2.6). |
| 10 | Vilka mönster vill ni se? | Samma fel på samma modell, antal ärenden per verkstad och beslutstid. Inte tid per handläggare: det ser bara teamledaren, och bara som stöd. | Statistik bara för teamledaren (US-3.3, US-3.4). Ingen ranking av handläggare. |

## Förtydligande från kunden (fråga 10)

> "Beslutstid per handläggare finns, men bara teamledaren får se den. Handläggare ser inte varandras siffror, och verkstäder ser ingen statistik alls. Det ska synas i din behörighetsmatris."

**Det ändrade:** behörighetsmatrisen i [06](06-teknisk-plan.md) har en egen rad för statistik.
Verkstad får 403 på all statistik, och handläggare får 403 på statistik per handläggare (MB-3, MB-5).
Beslutstid per handläggare blev US-3.5 (Should, bara teamledaren).

## Fler svar från kunden i tråden

Kunden svarade också på andra frågor i samma tråd. De svaren gäller också mitt case.
För varje svar skriver jag vad det ändrade, eller varför det inte är med i version 1.

| Ämne | Kundens svar | Vad svaret ändrade, eller varför det inte är med |
|---|---|---|
| Utkast | Utkast är bra, eftersom verkstaden ofta samlar information under dagen. Flödet börjar med Utkast → Inskickat. | **Inte med i version 1** (Should). Kundens tre viktigaste saker är att skapa ärende, besluta med motivering och se beslutstiden (svar 5). I version 1 skickas ärendet in direkt när verkstaden sparar. |
| Interna anteckningar | Handläggarna kan skriva interna anteckningar som verkstaden inte ser. | **Inte med i version 1** (Should). Motiveringen och historiken räcker för de tre viktigaste sakerna. |
| Kommentarer i ärendet | En kommentarstråd i ärendet. Ingen chatt i realtid. | **Inte med i version 1** (Should). I version 1 skriver handläggaren och verkstaden till varandra genom komplettering (US-2.4 och US-1.4). |
| Öppna ett beslutat ärende igen | Handläggaren kan öppna ett beslutat ärende igen om ny information kommer. Det syns i historiken. | **Inte med i version 1** (Could). Ett beslut får aldrig ändras utan att det syns (svar 6). Om det byggs senare ska det synas i historiken. |
| Varning för samma chassinummer | Visa en varning om det redan finns ett öppet ärende på samma chassinummer. Inget stopp. | **Inte med i version 1** (Should). Det ska bli en varning och inget stopp, så att verkstaden ändå kan skicka in ärendet. |

## Hur jag använde svaren i detaljerna

| Detalj i lösningen | Bygger på |
|---|---|
| Belopp över 20 000 kr kräver teamledarens godkännande. | Svar 1: teamledaren godkänner stora belopp. Kunden sa i tråden två gånger att gränsen är 20 000 kr. |
| Tiden hos teamledaren räknas i beslutstiden. | Svar 7: bara tiden hos verkstaden räknas bort. |
| Handläggare ser ingen beslutstid per handläggare, inte heller sin egen. | Förtydligandet: bara teamledaren ser den. |
| Ett beslut kan inte ändras i version 1. Allt sparas i historiken. | Svar 6: ett beslut får aldrig ändras utan att det syns. |
| "Arbetsdagar" = måndag till fredag. | Svar 7: målet är två arbetsdagar. |
| Bilmodell och första registreringsdatum finns i formuläret. | Svar 9 (bilen yngre än 5 år) och svar 10 (samma fel på samma modell). |
