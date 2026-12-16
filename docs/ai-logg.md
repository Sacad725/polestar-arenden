# AI-logg

Jag har använt AI-assistans som stöd för att arbeta snabbare. Analysen av kunden och kundfrågorna gjorde jag själv.
AI tog fram utkast när jag bad om det, ställde motfrågor och granskade arbetet mot uppgiften.
Besluten om lösningen är mina, och inget kom in i repot innan jag hade läst och godkänt det.

## Del A – Förstå kunden

| Datum | Verktyg | Vad AI gjorde | Vad jag ändrade och bestämde |
|---|---|---|---|
| 2026-12-13 | AI-assistans | Tog fram på min begäran ett utkast till **docs/01** utifrån caset. Ställde motfrågor om vilka roller som använder systemet och vad som ska vara med i första versionen. | Bestämde de tre rollerna och personas (Johan, Aisha, Charlie). Avgränsade scope efter kundens tre viktigaste saker. Bestämde att betalningar, bilägarens inloggning och att ändra ett beslut inte är med. |
| 2026-12-13 | AI-assistans | Tog fram på min begäran ett utkast till use cases i **docs/03**. Pekade ut flöden där det saknades vad som händer när något går fel. | Bestämde ärendets statusar och att klockan stannar när ärendet väntar på verkstaden. Lade till felflöden, till exempel att en annan verkstad får "ärendet finns inte". |
| 2026-12-13 | AI-assistans | Tog fram på min begäran ett utkast till user stories och missbruksberättelser i **docs/04**. Granskade att varje story kan kopplas till ett use case. | Prioriterade med MoSCoW: skapa ärende, besluta med motivering och se beslutstid blev Must. Goodwill-varningen och statistik per verkstad blev Should. Bestämde vilka missbruk som måste stoppas. |
| 2026-12-13 | AI-assistans | Ritade på min begäran skisserna digitalt och byggde den klickbara prototypen i **docs/05**. | Bestämde vilka vyer varje roll behöver och vad som ska synas först. Klickade igenom prototypen och godkände den. |
| 2026-12-13 | AI-assistans | Tog fram på min begäran ett utkast till den tekniska planen i **docs/06**. Pekade ut vad varje roll inte ska få se. | Bestämde att en annan verkstads ärende ger 404, att bara teamledaren ser beslutstid per handläggare och att arbetsdagar räknas måndag till fredag. Valde de två mätvärdena. |
| 2026-12-13 | AI-assistans | Satte på min begäran upp **GitHub Project** med issues, fält och vyer. | Bestämde strukturen med epics, stories och missbruksberättelser, och fälten för prioritet och storlek. |
| 2026-12-13 | AI-assistans | Granskade på min begäran hela Del A mot lärarens krav och pekade ut det som saknades. | Krävde att allt skulle följa kraven exakt. Bestämde vad som skulle rättas och godkände leveransen. |
