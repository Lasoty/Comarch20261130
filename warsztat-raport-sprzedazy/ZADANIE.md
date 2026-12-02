# Raport sprzedaży z dwóch kanałów — 40 minut

> To oryginalna treść zadania dla startera w `..\warsztat-raport-sprzedazy`.
> W tej kopii znajduje się gotowe rozwiązanie z testami NUnit, a nie konsolowym
> programem sprawdzającym. Aktualne polecenia uruchomienia są w `ROZWIAZANIE.md`.

## Cel biznesowy

Sklep prowadzi sprzedaż internetową i stacjonarną. Dział finansowy potrzebuje jednego
raportu sprzedaży za **30 listopada 2026 r.**, pogrupowanego według regionów.
Zamówienia pochodzą z dwóch niezależnych eksportów XML. Dokończ aplikację konsolową,
która pobierze oba eksporty, obliczy wyniki i zapisze raport JSON.

**Zakres:** kompozycja zadań i anulowanie, LINQ w pamięci, jawna zależność od zegara
oraz test AAA. Nie budujesz API, bazy danych, interfejsu ani kontenera DI.

## Uruchomienie — 5 minut

Wymagany jest **.NET SDK 10.0.x** i dowolny edytor C#. Nie potrzeba dodatkowych
pakietów NuGet, sieci ani zewnętrznych usług. W środowisku szkoleniowym SDK powinno
być zainstalowane przed rozpoczęciem odliczania.

Rozpakuj ZIP, otwórz terminal **w katalogu zawierającym ten plik** i wykonaj:

```powershell
dotnet --version
dotnet build .\Sprawdzenie
dotnet run --project .\RaportSprzedazy
dotnet run --project .\Sprawdzenie
```

W IDE możesz otworzyć rozwiązanie `WarsztatRaportu.slnx`.

`global.json` wybiera SDK 10, niezależnie od ustawień katalogu nadrzędnego.
Jeżeli masz wyłącznie SDK 11, zainstaluj SDK 10 przed ćwiczeniem.
Starter ma się kompilować, ale pierwsze uruchomienie ma zgłosić `TODO 1`.
Program sprawdzający początkowo pokaże **0/7** i zakończy się kodem 1 — to oczekiwane.
To zwykły program konsolowy, zgodnie z przykładem AAA ze skryptu; nie używaj `dotnet test`.

## Co już jest gotowe

- `RaportSprzedazy\Models.cs` — rekordy, statusy i interfejs `IOrderSource`.
- `RaportSprzedazy\XmlOrderSource.cs` — asynchroniczny odczyt i mapowanie XML.
- `RaportSprzedazy\Data\*.xml` — 12 zamówień z dwóch kanałów, z unikalnymi ID.
- `RaportSprzedazy\Program.cs` — złożenie zależności, obsługa Ctrl+C, prezentacja i zapis JSON.
- `ReportService.GenerateAsync` — orkiestracja i sumy raportu, z użyciem wstrzykniętego `TimeProvider`.
- `Sprawdzenie` — gotowe sprawdzenia oraz miejsce na Twój test.

Zmieniasz tylko `RaportSprzedazy\ReportService.cs` i
`Sprawdzenie\ParticipantCheck.cs`. Nie modyfikuj danych ani gotowych sprawdzeń.
Nie dodawaj pakietów. Gotowego rozwiązania celowo nie dołączono.

## 1. Pobierz oba eksporty — 10 minut

Uzupełnij **TODO 1** w `ReportService.LoadOrdersAsync`.

1. Wywołaj `web.ReadAsync(token)` oraz `store.ReadAsync(token)` przed oczekiwaniem na wynik.
2. Zaczekaj na oba zadania za pomocą `Task.WhenAll`.
3. Zwróć jedną tablicę wszystkich zamówień; kolejność kanałów nie wpływa na raport.
4. Ten sam otrzymany token musi trafić do obu źródeł. Nie przechwytuj błędów
   odczytu ani anulowania, aby zwrócić częściowe dane.

Możesz zmienić metodę na `async Task<Order[]>`. Usuń techniczne linie `_ = web`
i `_ = store`; są tylko po to, aby nieukończony starter kompilował się bez ostrzeżeń.
Nie używaj `Task.Run`, `.Result`, `.Wait()` ani odczytów wykonywanych jeden po drugim.
Współbieżność operacji I/O nie wymaga tworzenia osobnego wątku dla każdego eksportu.

Sprawdzenia używają sterowanych zadań, a nie pomiaru czasu: oba odczyty muszą zostać
rozpoczęte, zanim któremukolwiek udostępniony zostanie wynik.

## 2. Zbuduj zestawienie LINQ — 15 minut

Uzupełnij **TODO 2** w `ReportService.BuildRows`. Metoda przyjmuje już zmapowane
zamówienia, a nie XML. Użyj operatorów LINQ.

Obowiązują następujące reguły:

| Obszar | Reguła |
|---|---|
| Dzień | Uwzględnij wyłącznie `order.Day == day`; nie używaj dzisiejszej daty. |
| Status | Uwzględnij tylko `Paid` i `Shipped`. |
| Kwota zamówienia | Suma `Quantity * UnitPrice` po wszystkich jego pozycjach. |
| Grupowanie | Jeden wiersz na region, z obu kanałów łącznie. |
| Licznik | Liczba zamówień, a nie pozycji ani sprzedanych sztuk. |
| Przychód | Suma kwot zamówień w regionie, liczona jako `decimal`. |
| Kolejność | Przychód malejąco, a przy remisie region rosnąco z `StringComparer.Ordinal`. |
| Pusty wynik | Pusta tablica, bez sztucznych regionów i bez wyjątku. |

Wszystkie kwoty są w PLN. Dane są poprawne: dodatnie ilości i ceny, niepuste regiony,
unikalne ID w obu plikach. Nie implementuj walidacji biznesowej, deduplikacji, VAT,
rabatów ani przeliczania walut. Nie zaokrąglaj pośrednich obliczeń.

Wskazówka: potrzebne będą m.in. `Where`, `GroupBy`, `Select`, `Count`, zagnieżdżone
`Sum`, `OrderByDescending`, `ThenBy` i `ToArray`.

## 3. Napisz test AAA ze stałym zegarem — 5 minut

Uzupełnij **TODO 3** w `ParticipantCheck.FixedClockAsync`.

1. **Arrange:** utwórz `ReportService` z dwoma `MemorySource` i `FixedClock`.
   Ustaw zegar na `2026-12-01T08:00:00+00:00`.
   Do pierwszego źródła dodaj jedno zamówienie `Paid` z dnia `2026-11-30`,
   regionu `Test`, z dwiema sztukami po `12.50m`. Drugie źródło pozostaw puste.
2. **Act:** wywołaj `GenerateAsync` dla dnia zamówienia.
3. **Assert:** sprawdź czas utworzenia, dzień raportu, liczbę zamówień równą 1,
   przychód równy `25m` oraz jeden wiersz `new RegionRow("Test", 1, 25m)`.

Dodaj `async` do sygnatury. Użyj dostarczonego `Checks.Require(warunek, komunikat)`;
fałszywy warunek ma zakończyć test wyjątkiem. Dla kolekcji porównuj elementy
(np. `SequenceEqual`), nie referencje tablic. Nie porównuj raportu z aktualnym czasem
systemowym i nie dodawaj tolerancji czasowej. Gotowe klasy pomocnicze są w tym samym pliku.

## Odbiór — 5 minut

Uruchom ponownie:

```powershell
dotnet run --project .\Sprawdzenie
dotnet run --project .\RaportSprzedazy
dotnet run --project .\RaportSprzedazy -- --cancel
```

Program sprawdzający ma wypisać **7/7** i zwrócić kod 0.
Nie weryfikuje jakości treści Twojego testu AAA — sprawdź, czy rzeczywiście zawiera
wszystkie wymagane asercje i używa zegara o podanej wartości.

Prawidłowy raport:

| Region | Liczba zamówień | Przychód PLN |
|---|---:|---:|
| Polnoc | 2 | 400.00 |
| Poludnie | 2 | 400.00 |
| Wschod | 1 | 50.50 |
| Zachod | 2 | 50.50 |
| **RAZEM** | **7** | **901.00** |

W `output\raport.json` mają być pola `day`, `generatedAtUtc`, `orderCount`,
`revenue`, `regions`. Każdy element `regions` ma pola `region`, `orderCount`, `revenue`.
`day` wynosi `"2026-11-30"`, a `generatedAtUtc` pochodzi z wstrzykniętego zegara
(przy normalnym uruchomieniu to bieżący czas UTC). Liczby JSON nie muszą mieć dwóch
cyfr po kropce; `400` i `400.00` oznaczają tę samą kwotę.

Przełącznik `--cancel` przerywa odczyty po 100 ms; każdy symulowany eksport trwa
500 ms. Oczekuj komunikatu `Anulowano. Nie zapisano nowego raportu.` i kodu wyjścia 2.
Wcześniejszy plik raportu pozostaje niezmieniony; jeśli go nie było, nie powstanie.
W PowerShell kod ostatniego uruchomienia sprawdzisz przez `$LASTEXITCODE`.

### Kryteria ukończenia

- Oba źródła ruszają przed pierwszym oczekiwaniem i otrzymują token.
- Błąd źródła lub anulowanie nie prowadzą do zapisu częściowego raportu.
- Raport ma właściwe filtry, kwoty, liczniki i stabilne sortowanie.
- Brak pasujących zamówień daje zera i pustą tablicę regionów.
- Test AAA sprawdza wynik z zatrzymanym zegarem, bez zależności od pory uruchomienia.

## Powiązanie z materiałami kursu

Ćwiczenie łączy wybrane tematy, nie próbuje powtarzać całej prezentacji.
Odczyt XML jest gotowym kontekstem dla LINQ, a nie dodatkowym zadaniem.

| Fragment | Slajd w prezentacji kursu | Skrypt |
|---|---|---|
| Dwa źródła i wspólny token | `asynchronicznosc/token` — Kompozycja i anulowanie w kodzie | §23 „Kompozycja zadań i anulowanie” |
| Sekwencje w pamięci, filtrowanie i projekcja | `linq/xml-kod` — LINQ to XML w kodzie | §16 „Zapytanie LINQ to XML” |
| Zegar przekazany do usługi | `zaleznosci/konstruktor` — Wstrzykiwanie zależności w kodzie | §32 „Zegar jako jawna zależność” |
| Test deterministyczny AAA | `testowanie/staly-czas` — Test w kodzie | §34 „Raport ze stałym czasem w teście AAA” |

Adres slajdu w oryginalnych materiałach ma postać
`presentation/index.html#asynchronicznosc/token` (analogicznie dla pozostałych ID).
Slajdy i skrypt nie są wymagane do uruchomienia paczki i nie są do niej kopiowane.

**Plan czasu: 5 + 10 + 15 + 5 + 5 = 40 minut.**
