# Clean code och testbar kod: Smell-jakt

Pizzeria Napolis orderhantering. Den fungerar, kunderna får sina pizzor och ingen har klagat. Men den som skrev den har slutat, och nu ska du lägga till en ny funktion.

Koden är **medvetet dålig**. Din uppgift är att hitta varför, och sedan göra något åt det på ett säkert sätt.

## Kom igång

Du behöver .NET 10 SDK.

```bash
dotnet build
dotnet run --project PizzeriaNapoli
```

## 🟢 Del 1: Läs och hitta

Läs igenom alla filer i `PizzeriaNapoli/`. Håll en lista.

För varje smell du hittar, svara på tre frågor:

1. **Vad** är det? Ge det ett namn.
2. **Vad kostar det?** Vilken ändring blir dyrare eller farligare?
3. **Fixa nu, senare eller aldrig?** Motivera.

Hitta minst tio. Det finns många fler.

Ledtrådar om var du kan börja titta:

- Hur lång är `SkapaOrder`, och hur många saker gör den?
- Vad händer om du vill lägga till en fjärde pizza, eller en ny pizzasort?
- Vilka delar upprepar sig?
- Vad är det som gör den svår att testa?
- Läs `Faktura`. Kan du byta ut en `Betalning` mot en `Faktura` utan överraskningar?

## 🟡 Del 2: Lås beteendet

I `PizzeriaNapoli.Tests/OrderHanterareTests.cs` finns redan tio tester som visar att ordern fungerar när allt går bra. Läs dem först:

- Vad testar de, och vad testar de **inte**?
- Kan du lita på dem? När kan de fallera utan att koden har ändrats?
- Kör `dotnet test` en fredag efter 17:00. Vad händer?

Sedan fyller du på:

Skriv **karakteriseringstester** i `PizzeriaNapoli.Tests/` för `SkapaOrder`. Du behöver inte veta vad som är rätt, bara vad koden gör i dag.

- Täck olika pizzor, storlekar, tillägg, rabattkoder, kundtyper och leveranszoner.
- Vad hindrar dig från att testa vissa fall? Skriv ner det.
- Vilka fall kan du inte låsa alls? Varför?

Priset beror på ordningen rabatterna räknas i. Hitta den ordningen med dina tester.

## 🔴 Del 3: Refaktorera med nät under

Välj **tre** av dina smells och åtgärda dem, ett i taget. Kör testerna efter varje steg.

- Ett steg = ett smell = en commit.
- Rödnar ett test har du ändrat beteende. Backa, eller bestäm medvetet att det ska ändras.
- Rätta inga buggar i samma commit som en refaktorering.

## Reflektion

- Vilket smell var dyrast att leva med? Varför?
- Vilket gick enklast att fixa, och vilket gick inte att fixa utan att först göra något annat?
- Vad hade varit annorlunda om koden hade skrivits med tester från början?
