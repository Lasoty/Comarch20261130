# Rozwiązanie: raport sprzedaży

To kompletna wersja zadania z `ZADANIE.md`, zachowanego jako treść ćwiczenia.
Oryginalny starter używa własnego programu sprawdzającego; w tym rozwiązaniu projekt
`Sprawdzenie` zawiera testy NUnit. Instrukcje dotyczące TODO i uruchamiania programu
sprawdzającego w `ZADANIE.md` odnoszą się do startera, nie do tego folderu.

Z katalogu rozwiązania:

```powershell
dotnet build .\WarsztatRaportu.slnx
dotnet test .\Sprawdzenie
dotnet run --project .\RaportSprzedazy
dotnet run --project .\RaportSprzedazy -- --cancel
```

Wymagany jest .NET SDK 10. Pierwsze uruchomienie wymaga przywrócenia pakietów NUnit
i platformy testowej z NuGet. Wszystkie **7 testów** powinno się zakończyć powodzeniem;
test używający plików XML ma kategorię `Integration`.
Raport obejmuje 7 zamówień o łącznym przychodzie 901,00 PLN.
Wersja z `--cancel` kończy się kodem 2 i pozostawia ewentualny poprzedni raport bez zmian.

## Najważniejsze elementy

- `ReportService.LoadOrdersAsync` uruchamia odczyty obu źródeł z tym samym tokenem,
  oczekuje na nie przez `Task.WhenAll` i łączy wyniki.
- `ReportService.BuildRows` filtruje zamówienia, grupuje je według regionu, sumuje
  przychód pozycji oraz sortuje wyniki według wymagań zadania.
- `ReportServiceClockTests.GenerateAsync_FixedClock_ReturnsExpectedTimeAndTotals`
  zawiera test AAA raportu ze stałym zegarem
  i źródłami działającymi w pamięci.
