# 04 – User stories och missbruksberättelser

Prioritering med **MoSCoW**: Must = måste finnas för att lösa kundens huvudproblem, Should = viktigt men inte kritiskt,
Could = trevligt om tid finns, Won't = inte i den här versionen.

Must-stories bygger kundens tre viktigaste saker (fråga 5): **skapa ärende, besluta med motivering och se beslutstiden**.
Dessutom finns det som behövs för att det ska vara säkert (fråga 6).

## Översikt

"Vy" = vyn i [wireframes och prototyp](05-design/README.md).

| Id | Epic | Story (kort) | Roll | Prio | Size | Use case | Vy | Issue |
|---|---|---|---|---|---|---|---|---|
| US-1.1 | E1 Ärenden | Skapa ärende | Verkstad | Must | M | UC-1 | Vy 3 | [#6](https://github.com/Sacad725/polestar-arenden/issues/6) |
| US-1.2 | E1 Ärenden | Se mina ärenden och status | Verkstad | Must | S | UC-7 | Vy 2 | [#7](https://github.com/Sacad725/polestar-arenden/issues/7) |
| US-1.3 | E1 Ärenden | Markera att bilen står kvar | Verkstad | Must | XS | UC-1 | Vy 3 | [#8](https://github.com/Sacad725/polestar-arenden/issues/8) |
| US-1.4 | E1 Ärenden | Komplettera ärende | Verkstad | Must | M | UC-4 | Vy 8 | [#9](https://github.com/Sacad725/polestar-arenden/issues/9) |
| US-1.5 | E1 Ärenden | Se beslut och motivering | Verkstad | Must | S | UC-7 | Vy 4 | [#10](https://github.com/Sacad725/polestar-arenden/issues/10) |
| US-1.6 | E1 Ärenden | Bifoga bilder | Verkstad | Could | L | UC-1 | Vy 3 | [#11](https://github.com/Sacad725/polestar-arenden/issues/11) |
| US-2.1 | E2 Handläggning | Se kön i rätt ordning | Handläggare | Must | S | UC-2 | Vy 5 | [#12](https://github.com/Sacad725/polestar-arenden/issues/12) |
| US-2.2 | E2 Handläggning | Ta ett ärende | Handläggare | Must | S | UC-2 | Vy 5 | [#13](https://github.com/Sacad725/polestar-arenden/issues/13) |
| US-2.3 | E2 Handläggning | Besluta med motivering | Handläggare | Must | M | UC-3 | Vy 6 | [#14](https://github.com/Sacad725/polestar-arenden/issues/14) |
| US-2.4 | E2 Handläggning | Begära komplettering | Handläggare | Must | S | UC-4 | Vy 6 | [#15](https://github.com/Sacad725/polestar-arenden/issues/15) |
| US-2.5 | E2 Handläggning | Ändra typ garanti/goodwill | Handläggare | Should | XS | UC-3 | Vy 6 | [#16](https://github.com/Sacad725/polestar-arenden/issues/16) |
| US-2.6 | E2 Handläggning | Varning för goodwill-riktlinjen | Handläggare | Should | S | UC-3 | Vy 6 | [#17](https://github.com/Sacad725/polestar-arenden/issues/17) |
| US-2.7 | E2 Handläggning | Ändra ett taget beslut | Handläggare | Won't | S | – | – | [#18](https://github.com/Sacad725/polestar-arenden/issues/18) |
| US-3.1 | E3 Uppföljning | Se beslutstid | Teamledare | Must | M | UC-5 | Vy 7 | [#19](https://github.com/Sacad725/polestar-arenden/issues/19) |
| US-3.2 | E3 Uppföljning | Historik: vem gjorde vad och när | Alla | Must | M | UC-7 | Vy 4 | [#20](https://github.com/Sacad725/polestar-arenden/issues/20) |
| US-3.3 | E3 Uppföljning | Antal ärenden per verkstad | Teamledare | Should | S | UC-5 | Vy 7 | [#21](https://github.com/Sacad725/polestar-arenden/issues/21) |
| US-3.4 | E3 Uppföljning | Samma fel på samma modell | Teamledare | Could | M | UC-5 | Vy 7 | [#22](https://github.com/Sacad725/polestar-arenden/issues/22) |
| US-3.5 | E3 Uppföljning | Beslutstid per handläggare | Teamledare | Should | S | UC-5 | Vy 7 | [#23](https://github.com/Sacad725/polestar-arenden/issues/23) |
| US-3.6 | E3 Uppföljning | Godkänna stort belopp | Teamledare | Should | M | UC-6 | Vy 9 | [#24](https://github.com/Sacad725/polestar-arenden/issues/24) |
| US-4.1 | E4 Inloggning och säkerhet | Logga in med roll | Alla | Must | M | UC-0 | Vy 1 | [#25](https://github.com/Sacad725/polestar-arenden/issues/25) |
| US-4.2 | E4 Inloggning och säkerhet | Betalning av beslut | Alla | Won't | L | – | – | [#26](https://github.com/Sacad725/polestar-arenden/issues/26) |
| US-4.3 | E4 Inloggning och säkerhet | Bilägaren loggar in | Alla | Won't | L | – | – | [#27](https://github.com/Sacad725/polestar-arenden/issues/27) |

Missbruksberättelserna (MB-1 till MB-6) hör till epic **E4 Inloggning och säkerhet**.

---

## E1 – Ärenden (verkstad)

### US-1.1 Skapa ärende (Must)
**Som** servicerådgivare på en verkstad **vill jag** skapa ett ärende om garanti eller goodwill **så att** Polestar får alla uppgifter på en gång.
- [ ] **Givet** att jag är inloggad som Verkstad **när** jag fyller i chassinummer, bilmodell, första registreringsdatum, mätarställning, felbeskrivning, uppskattad kostnad och typ och skickar in **så** sparas ärendet med status Inskickat och kopplas till min verkstad.
- [ ] **Givet** att ett obligatoriskt fält saknas **när** jag skickar in **så** får jag ett felmeddelande vid fältet och inget sparas.
- [ ] **Givet** att kostnaden eller mätarställningen är negativ **när** jag skickar in **så** nekas ärendet med 400.
- [ ] **Givet** att ärendet sparas **när** jag tittar på historiken **så** finns en händelse "Skapat" med mitt namn och tiden.

### US-1.2 Se mina ärenden (Must)
**Som** verkstad **vill jag** se alla mina ärenden och deras status **så att** jag slipper ringa Polestar.
- [ ] **Givet** att min verkstad har ärenden **när** jag öppnar "Mina ärenden" **så** ser jag bara min verkstads ärenden med status och datum.
- [ ] **Givet** att ett ärende väntar på komplettering **när** jag ser listan **så** är det tydligt markerat "Behöver komplettering".

### US-1.3 Markera att bilen står kvar (Must)
**Som** verkstad **vill jag** markera att bilen står kvar **så att** ärendet behandlas först.
- [ ] **Givet** att jag kryssar i "Bilen står kvar" **när** ärendet skapas **så** sparas markeringen och ärendet hamnar före ärenden utan markering i kön.

### US-1.4 Komplettera ärende (Must)
**Som** verkstad **vill jag** svara när handläggaren behöver mer information **så att** ärendet kan beslutas.
- [ ] **Givet** att mitt ärende har status Väntar på verkstad **när** jag ändrar uppgifter, skriver ett svar och skickar **så** blir status Under handläggning och klockan startar igen.
- [ ] **Givet** att ärendet inte väntar på komplettering **när** jag försöker komplettera **så** nekas det med 409.

### US-1.5 Se beslut och motivering (Must)
**Som** verkstad **vill jag** se beslutet och motiveringen **så att** jag kan förklara för bilägaren.
- [ ] **Givet** att mitt ärende är beslutat **när** jag öppnar det **så** ser jag beslut, eventuellt belopp, motivering och datum.

### US-1.6 Bifoga bilder (Could)
**Som** verkstad **vill jag** bifoga bilder på felet **så att** handläggaren förstår felet bättre.
- [ ] **Givet** att jag skapar ett ärende **när** jag laddar upp en bild (jpg/png, max 5 MB) **så** sparas den på ärendet.
- [ ] **Givet** att filen är för stor eller av fel typ **när** jag laddar upp **så** nekas den med ett tydligt fel.

## E2 – Handläggning (Polestar)

### US-2.1 Se kön i rätt ordning (Must)
**Som** handläggare **vill jag** se en gemensam kö **så att** jag vet vilket ärende jag ska ta härnäst.
- [ ] **Givet** att det finns inskickade ärenden **när** jag öppnar kön **så** visas först ärenden där bilen står kvar, sedan de äldsta först.
- [ ] **Givet** att ett ärende redan är taget **när** jag öppnar kön **så** visas det inte i kön.

### US-2.2 Ta ett ärende (Must)
**Som** handläggare **vill jag** ta ett ärende **så att** två handläggare inte jobbar med samma ärende.
- [ ] **Givet** att ärendet har status Inskickat **när** jag klickar på "Ta ärende" **så** blir jag ansvarig och status blir Under handläggning.
- [ ] **Givet** att en kollega redan har tagit ärendet **när** jag klickar på "Ta ärende" **så** får jag 409 "Ärendet är redan taget".

### US-2.3 Besluta med motivering (Must)
**Som** handläggare **vill jag** besluta med motivering **så att** verkstaden förstår beslutet och besluten blir lika.
- [ ] **Givet** att jag är ansvarig för ärendet **när** jag väljer Godkänt, Delvis godkänt eller Avslaget och skriver en motivering **så** sparas beslutet, status blir Beslutat och klockan stoppas.
- [ ] **Givet** att motiveringen är tom **när** jag sparar **så** nekas det med 400.
- [ ] **Givet** att jag väljer Delvis godkänt **när** belopp saknas eller är större än den uppskattade kostnaden **så** nekas det med 400.
- [ ] **Givet** att ärendet redan är beslutat **när** jag försöker besluta igen **så** nekas det med 409.

### US-2.4 Begära komplettering (Must)
**Som** handläggare **vill jag** skicka tillbaka ett ärende till verkstaden **så att** jag får de uppgifter som saknas.
- [ ] **Givet** att jag är ansvarig **när** jag skriver vad som saknas och klickar på "Begär komplettering" **så** blir status Väntar på verkstad och klockan pausas.
- [ ] **Givet** att jag inte skriver vad som saknas **när** jag skickar **så** nekas det med 400.

### US-2.5 Ändra typ (Should)
**Som** handläggare **vill jag** bestämma om ärendet är garanti eller goodwill **så att** rätt typ sparas, även om verkstaden föreslog fel.
- [ ] **Givet** att verkstaden föreslog garanti **när** jag beslutar och väljer goodwill **så** sparas båda: föreslagen typ och beslutad typ.

### US-2.6 Varning för goodwill-riktlinjen (Should)
**Som** handläggare **vill jag** se en varning om bilen ligger utanför riktlinjen **så att** jag beslutar lika i liknande fall.
- [ ] **Givet** att typen är goodwill och bilen är 5 år eller äldre eller har gått 100 000 km eller mer **när** jag öppnar ärendet **så** visas en varning (men jag får ändå besluta).

## E3 – Uppföljning (teamledare)

### US-3.1 Se beslutstid (Must)
**Som** teamledare **vill jag** se hur lång tid besluten tar **så att** jag vet om vi når målet två arbetsdagar.
- [ ] **Givet** att det finns beslutade ärenden **när** jag öppnar Statistik **så** ser jag genomsnitt, median och andel beslut inom 2 arbetsdagar.
- [ ] **Givet** att ett ärende har väntat 3 dagar hos verkstaden **när** beslutstiden räknas **så** räknas de 3 dagarna inte med.
- [ ] **Givet** att ärendet skapades en fredag och beslutades på måndagen **när** beslutstiden räknas **så** räknas lördag och söndag inte med.

### US-3.2 Historik (Must)
**Som** teamledare **vill jag** att varje händelse sparas med vem och när **så att** ingen kan ändra något utan att det syns.
- [ ] **Givet** att någon skapar, tar, begär komplettering, kompletterar eller beslutar **när** det händer **så** sparas en händelse med användare, tid och ny status.
- [ ] **Givet** att jag har rätt att se ärendet **när** jag öppnar det **så** ser jag hela tidslinjen.
- [ ] **Givet** att någon försöker ändra eller ta bort en händelse **när** anropet görs **så** finns ingen endpoint för det (historiken kan bara läggas till).

### US-3.3 Antal ärenden per verkstad (Should)
**Som** teamledare **vill jag** se antal ärenden per verkstad **så att** jag ser mönster.
- [ ] **Givet** att jag väljer en period **när** jag öppnar statistiken **så** ser jag antal ärenden per verkstad, sorterat med flest först.

### US-3.4 Samma fel på samma modell (Could)
**Som** teamledare **vill jag** se vilka fel som kommer igen på samma bilmodell **så att** vi hittar tekniska problem tidigt.
- [ ] **Givet** att ärenden har en felkategori och bilmodell **när** jag öppnar statistiken **så** ser jag antal per kombination av modell och felkategori.

### US-3.5 Beslutstid per handläggare (Should)
**Som** teamledare **vill jag** se beslutstid per handläggare **så att** jag kan stötta den som behöver hjälp.
- [ ] **Givet** att jag är teamledare **när** jag öppnar statistiken **så** ser jag beslutstid per handläggare.
- [ ] **Givet** att jag är handläggare **när** jag anropar samma statistik **så** får jag 403 (MB-5).

### US-3.6 Godkänna stort belopp (Should)
**Som** teamledare **vill jag** godkänna beslut med stora belopp **så att** dyra beslut kontrolleras två gånger.
- [ ] **Givet** att ett beslut har ett belopp över gränsen (gränsen ställs in av teamledaren) **när** handläggaren sparar **så** blir status Väntar på teamledare.
- [ ] **Givet** att jag är teamledare **när** jag godkänner **så** blir status Beslutat och mitt namn sparas.
- [ ] **Givet** att en handläggare försöker godkänna **när** anropet görs **så** nekas det med 403.

## E4 – Inloggning och säkerhet

### US-4.1 Logga in med roll (Must)
**Som** användare **vill jag** logga in **så att** jag bara ser det min roll får se.
- [ ] **Givet** rätt e-post och lösenord **när** jag loggar in **så** kommer jag till startsidan för min roll.
- [ ] **Givet** fel lösenord **när** jag loggar in **så** får jag 401 och meddelandet "Fel e-post eller lösenord".
- [ ] **Givet** att jag inte är inloggad **när** jag anropar ett skyddat API **så** får jag 401.

### Won't (inte i version 1)
- **US-4.2** Betalning av beslut: kunden sa att betalningar är utanför (fråga 5).
- **US-4.3** Bilägaren loggar in: utanför uppdraget.
- **US-2.7** Ändra ett beslut som redan är taget: kunden sa att ett beslut aldrig får ändras utan att det syns (fråga 6).

---

## Missbruksberättelser (etikett: security)

### MB-1 Verkstad läser en annan verkstads ärende
**Som** en verkstad med onda avsikter **vill jag** ändra ärende-id i adressen **så att** jag kan se andra verkstäders ärenden.
- [ ] **Givet** att jag är inloggad som verkstad A **när** jag anropar `GET /api/cases/{id}` för ett ärende som tillhör verkstad B **så** får jag **404** (vi visar inte ens att ärendet finns).
- [ ] **Givet** samma sak för komplettering och historik **när** jag anropar dem **så** får jag **404**.
- [ ] **Givet** att jag anropar `GET /api/cases` **när** listan kommer **så** innehåller den bara verkstad A:s ärenden.

### MB-2 Verkstad försöker besluta sitt eget ärende
**Som** verkstad **vill jag** anropa beslut-API:t direkt **så att** mitt ärende blir godkänt.
- [ ] **Givet** att jag är inloggad som Verkstad **när** jag anropar `POST /api/cases/{id}/decision` **så** får jag **403** och inget beslut sparas.

### MB-3 Verkstad försöker se statistik
**Som** verkstad **vill jag** anropa statistik-API:t **så att** jag ser andra verkstäders siffror.
- [ ] **Givet** att jag är inloggad som Verkstad **när** jag anropar något under `/api/stats/` **så** får jag **403**.

### MB-4 Beslut utan motivering eller med manipulerat belopp
**Som** handläggare som har bråttom **vill jag** spara ett beslut utan motivering, eller med ett belopp som är större än kostnaden, **så att** det går fortare.
- [ ] **Givet** en tom motivering (eller bara mellanslag) **när** jag sparar **så** får jag **400**.
- [ ] **Givet** Delvis godkänt med belopp större än den uppskattade kostnaden eller ett negativt belopp **när** jag sparar **så** får jag **400**.

### MB-5 Handläggare försöker se kollegors beslutstid
**Som** handläggare **vill jag** se hur snabba mina kollegor är.
- [ ] **Givet** att jag är inloggad som Handläggare **när** jag anropar `GET /api/stats/per-handler` **så** får jag **403**.

### MB-6 Ändra historiken i efterhand
**Som** någon som vill dölja ett beslut **vill jag** ändra eller ta bort en händelse i historiken.
- [ ] **Givet** vilken roll som helst **när** jag anropar `PUT` eller `DELETE` på en händelse eller ett beslut **så** finns ingen sådan endpoint (**404/405**), och historiken är oförändrad.
