# 05 – Design

## Skisser
Mina skisser (verkstad, handläggare och teamledare):

![Skiss 1](skisser/skiss-1.jpg)
![Skiss 2](skisser/skiss-2.jpg)

## Klickbar prototyp
- Fil: [prototyp/index.html](prototyp/index.html)
- Länk: https://sacad725.github.io/polestar-arenden/docs/05-design/prototyp/
- Välj en roll på startsidan. Sedan kan du klicka igenom huvudflödet för den rollen.

| Roll | Huvudflöde i prototypen |
|---|---|
| Verkstad | Mina ärenden → Nytt ärende → Skicka in → Se ärendet → Komplettera |
| Handläggare | Kö → Ta ärende → Läs ärendet → Besluta med motivering |
| Teamledare | Statistik → Att godkänna → Godkänn stort belopp |

## Wireframes (9 vyer)

### Vy 1 – Logga in (alla)
```
+--------------------------------------+
|  Ärenden garanti & goodwill          |
|                                      |
|  E-post   [______________________]   |
|  Lösenord [______________________]   |
|                                      |
|           [ Logga in ]               |
|  (fel: "Fel e-post eller lösenord")  |
+--------------------------------------+
```

### Vy 2 – Mina ärenden (Verkstad) – US-1.2
```
+--------------------------------------------------------------+
| Mölndal Bilservice              [ + Nytt ärende ] [Logga ut] |
|--------------------------------------------------------------|
| Nr     | Bil      | Typ      | Status                | Datum |
| A-1003 | Modell 2 | Garanti  | Behöver komplettering | 8/12  |
| A-1002 | Modell 3 | Goodwill | Under handläggning    | 7/12  |
| A-1001 | Modell 2 | Garanti  | Beslutat: Godkänt     | 2/12  |
+--------------------------------------------------------------+
```

### Vy 3 – Nytt ärende (Verkstad) – US-1.1, US-1.3
```
+--------------------------------------------+
| Nytt ärende                                |
| Chassinummer        [_________________] *  |
| Bilmodell           [ Välj modell   v ] *  |
| Första registrering [ ÅÅÅÅ-MM-DD     ] *   |
| Mätarställning (km) [_______] *            |
| Felbeskrivning      [_________________] *  |
|                     [_________________]    |
| Uppskattad kostnad  [_______] kr *         |
| Typ  ( ) Garanti  ( ) Goodwill *           |
| [x] Bilen står kvar på verkstaden          |
|                                            |
|            [ Avbryt ]  [ Skicka in ]       |
+--------------------------------------------+
```

### Vy 4 – Ärende med historik (alla roller) – US-1.5, US-3.2
```
+---------------------------------------------------+
| Ärende A-1002        Status: Under handläggning   |
| Bil: Modell 3, 2022, 45 000 km                    |
| Fel: Laddluckan öppnas inte                       |
| Kostnad: 8 500 kr   Föreslagen typ: Goodwill      |
|---------------------------------------------------|
| Historik                                          |
| 7/12 09:10  Johan (Verkstad)  Skapade ärendet     |
| 7/12 10:02  Aisha (Handl.)    Tog ärendet         |
+---------------------------------------------------+
```

### Vy 5 – Kö (Handläggare) – US-2.1, US-2.2
```
+------------------------------------------------------------+
| Kö (3)                                                     |
| ! Står kvar | A-1004 | Mölndal Bilservice | 2 tim  [ Ta ]  |
|             | A-1002 | Bilverkstan Väst   | 1 dag  [ Ta ]  |
|             | A-1005 | Mölndal Bilservice | 3 tim  [ Ta ]  |
+------------------------------------------------------------+
```

### Vy 6 – Besluta (Handläggare) – US-2.3, US-2.4, US-2.6
```
+--------------------------------------------------+
| Ärende A-1002                                    |
| [!] Varning: bilen ligger utanför riktlinjen     |
|     för goodwill (5 år / 100 000 km)             |
| Beslutad typ ( ) Garanti (x) Goodwill            |
| Beslut  ( ) Godkänt                              |
|         (x) Delvis godkänt  Belopp [4 000] kr    |
|         ( ) Avslaget                             |
| Motivering * [______________________________]    |
|                                                  |
| [ Begär komplettering ]     [ Spara beslut ]     |
+--------------------------------------------------+
```

### Vy 7 – Statistik (Teamledare) – US-3.1, US-3.3, US-3.5
```
+------------------------------------------------------+
| Statistik   Period: [ Senaste 30 dagarna v ]         |
| Beslut inom 2 arbetsdagar:  72 %   (mål: 2 dagar)    |
| Genomsnitt: 1,6 dagar      Median: 1,2 dagar         |
|------------------------------------------------------|
| Ärenden per verkstad       | Beslutstid per handläggare |
| Mölndal Bilservice   14    | Aisha   1,4 dagar          |
| Bilverkstan Väst      9    | Omar    1,9 dagar          |
+------------------------------------------------------+
```
(Siffrorna är påhittade och bara exempel.)
Under tabellerna finns också "Vanligaste fel per bilmodell" (US-3.4).

### Vy 8 – Komplettera (Verkstad) – US-1.4
```
+--------------------------------------------------+
| Ärende A-1003      Status: Behöver komplettering |
| Handläggaren skriver:                            |
|   "Skicka felkoden från diagnosen."              |
| Ditt svar [______________________________]       |
|                                                  |
|        [ Avbryt ]  [ Skicka komplettering ]      |
+--------------------------------------------------+
```

### Vy 9 – Att godkänna (Teamledare) – US-3.6
```
+--------------------------------------------------+
| Att godkänna – stora belopp                      |
| A-0998 | Bilverkstan Väst | Godkänt 62 000 kr    |
| Motivering: "Batterifel som täcks av garantin."  |
| Kommentar [______________________________]       |
|        [ Skicka tillbaka ]  [ Godkänn ]          |
+--------------------------------------------------+
```
