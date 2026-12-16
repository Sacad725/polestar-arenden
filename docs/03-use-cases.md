# 03 – Use cases

Ett **use case** visar vad en användare gör i systemet, steg för steg.

## Use case-diagram

Diagrammet visar vem som gör vad. (På GitHub syns det som en bild.)

```mermaid
flowchart LR
    Verkstad([Verkstad])
    Handläggare([Handläggare])
    Teamledare([Teamledare])

    Verkstad --> Skapa(UC-1 Skapa ärende)
    Verkstad --> Komplettera(UC-4 Komplettera ärende)
    Handläggare --> Ta(UC-2 Ta ärende från kön)
    Handläggare --> Besluta(UC-3 Besluta ärende)
    Handläggare --> Komplettera
    Teamledare --> Statistik(UC-5 Se beslutstid)
    Teamledare --> Godkänna(UC-6 Godkänna stort belopp)
    Verkstad --> Historik(UC-7 Se historik)
    Handläggare --> Historik
    Teamledare --> Historik
```

Alla tre rollerna loggar också in (UC-0).

## Ett ärendes väg

```mermaid
flowchart LR
    A[Inskickat] --> B[Under handläggning]
    B --> C[Väntar på verkstad]
    C --> B
    B --> D[Väntar på teamledare]
    D --> E[Beslutat]
    B --> E
```

- **Inskickat:** verkstaden har skapat ärendet.
- **Under handläggning:** en handläggare har tagit ärendet.
- **Väntar på verkstad:** handläggaren behöver mer information. Klockan stannar.
- **Väntar på teamledare:** beloppet är stort. Teamledaren måste godkänna.
- **Beslutat:** klart.
- **Utkast:** kunden ville ha det (svar i tråden), men det är **inte med i version 1**. Kundens tre viktigaste saker
  är att skapa ärende, besluta med motivering och se beslutstiden (svar 5). I version 1 blir ärendet Inskickat direkt.
  Se [02-kundfragor](02-kundfragor.md#fler-svar-från-kunden-i-tråden).

---

## UC-1 Skapa ärende
- **Aktör:** Verkstad
- **Förvillkor:** Verkstaden är inloggad.
- **Huvudflöde:**
  1. Verkstaden klickar på "Nytt ärende".
  2. Verkstaden fyller i chassinummer, bilmodell, första registrering, mätarställning, felbeskrivning, kostnad och typ (garanti eller goodwill).
  3. Verkstaden kryssar i "Bilen står kvar" om bilen står kvar.
  4. Verkstaden klickar på "Skicka in".
  5. Systemet sparar ärendet. Status blir **Inskickat**. Klockan startar.
- **Alternativt flöde:** Bilen står inte kvar. Då hamnar ärendet i kön efter datum.
- **Felflöden:**
  - Ett fält saknas eller är fel. Systemet visar ett fel och sparar inget.
  - Verkstaden är inte inloggad. Systemet visar inloggningen.
  - Servern svarar inte. Systemet visar "Något gick fel", och det verkstaden skrev finns kvar.

## UC-2 Ta ärende från kön
- **Aktör:** Handläggare
- **Förvillkor:** Handläggaren är inloggad. Det finns ärenden i kön.
- **Huvudflöde:**
  1. Handläggaren öppnar kön.
  2. Systemet visar ärenden där bilen står kvar först, sedan de äldsta.
  3. Handläggaren klickar på "Ta ärende".
  4. Handläggaren blir ansvarig. Status blir **Under handläggning**.
- **Alternativt flöde:** Kön är tom. Systemet visar "Inga ärenden".
- **Felflöde:** En kollega tog ärendet först. Systemet visar "Ärendet är redan taget".

## UC-3 Besluta ärende
- **Aktör:** Handläggare
- **Förvillkor:** Handläggaren är ansvarig för ärendet.
- **Huvudflöde:**
  1. Handläggaren läser ärendet.
  2. Systemet visar en varning om bilen är 5 år eller äldre, eller har gått 100 000 km eller mer.
  3. Handläggaren väljer typ: garanti eller goodwill.
  4. Handläggaren väljer beslut: Godkänt, Delvis godkänt (med belopp) eller Avslaget.
  5. Handläggaren skriver en motivering och sparar.
  6. Status blir **Beslutat**. Klockan stannar. Verkstaden ser beslutet.
- **Alternativt flöde:** Beloppet är över 20 000 kr. Status blir **Väntar på teamledare** (UC-6).
- **Felflöden:**
  - Motivering saknas. Systemet nekar.
  - Delvis godkänt utan belopp, eller med ett belopp som är större än kostnaden. Systemet nekar.
  - Ärendet är redan beslutat. Systemet nekar.
  - En verkstad försöker besluta. Systemet nekar (MB-2).

## UC-4 Begära och lämna komplettering
- **Aktörer:** Handläggare och Verkstad
- **Förvillkor:** Ärendet är under handläggning.
- **Huvudflöde:**
  1. Handläggaren klickar på "Begär komplettering" och skriver vad som saknas.
  2. Status blir **Väntar på verkstad**. Klockan stannar.
  3. Verkstaden ser "Behöver komplettering" i sin lista.
  4. Verkstaden skriver ett svar och skickar.
  5. Status blir **Under handläggning** igen. Klockan startar.
- **Alternativt flöde:** Verkstaden svarar bara med text och ändrar inga fält.
- **Felflöden:**
  - Handläggaren skriver inget. Systemet nekar.
  - En annan verkstad försöker svara. Systemet säger att ärendet inte finns (MB-1).

## UC-5 Se beslutstid och mönster
- **Aktör:** Teamledare
- **Förvillkor:** Teamledaren är inloggad.
- **Huvudflöde:**
  1. Teamledaren öppnar "Statistik".
  2. Systemet visar beslutstid och hur många beslut som kom inom 2 arbetsdagar.
  3. Systemet visar antal ärenden per verkstad, fel per bilmodell och beslutstid per handläggare.
- **Alternativt flöde:** Det finns inga beslut än. Systemet visar "Ingen data".
- **Felflöde:** En verkstad eller handläggare försöker se statistiken. Systemet nekar (MB-3, MB-5).

## UC-6 Godkänna stort belopp
- **Aktör:** Teamledare
- **Förvillkor:** Ärendet väntar på teamledaren.
- **Huvudflöde:**
  1. Teamledaren öppnar "Att godkänna".
  2. Teamledaren läser beslutet och motiveringen.
  3. Teamledaren klickar på "Godkänn". Status blir **Beslutat**.
- **Alternativt flöde:** Teamledaren klickar på "Skicka tillbaka". Ärendet går tillbaka till handläggaren.
- **Felflöde:** En handläggare försöker godkänna. Systemet nekar.

## UC-7 Se historik
- **Aktörer:** Alla roller (verkstaden bara för sina egna ärenden)
- **Förvillkor:** Användaren får se ärendet.
- **Huvudflöde:** Användaren öppnar ett ärende och ser en lista: vem gjorde vad och när.
- **Alternativt flöde:** Ärendet är nytt. Historiken visar bara en rad: Skapat.
- **Felflöde:** En verkstad öppnar en annan verkstads ärende. Systemet säger att ärendet inte finns (MB-1).

## UC-0 Logga in
- **Aktör:** Alla roller
- **Förvillkor:** Användaren har ett konto. En admin på Polestar skapar konton. I version 1 finns färdiga testkonton (svar i tråden).
- **Huvudflöde:** Användaren skriver e-post och lösenord och kommer till sin startsida.
- **Alternativt flöde:** Användaren är redan inloggad. Systemet visar startsidan direkt.
- **Felflöde:** Fel lösenord. Systemet visar "Fel e-post eller lösenord".
