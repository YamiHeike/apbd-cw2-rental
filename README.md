# Equipment Rental

## Opis projektu

Equipment Rental to konsolowa aplikacja napisana w **C#** i **.NET 10**, służąca do obsługi wypożyczalni sprzętu. Umożliwia zarządzanie użytkownikami i urządzeniami, rejestrowanie wypożyczeń i zwrotów oraz kontrolowanie terminów i naliczanie kar za opóźnienia.

Dane przechowywane są w pamięci aplikacji (InMemory), dlatego nie są zachowywane po jej zakończeniu.

## Funkcjonalności

Aplikacja umożliwia:
- dodawanie użytkowników (studentów i pracowników),
- dodawanie sprzętu różnych typów (laptopy, projektory, aparaty),
- wyświetlanie całego sprzętu oraz urządzeń dostępnych do wypożyczenia,
- oznaczanie sprzętu jako niedostępnego,
- wypożyczanie i zwracanie sprzętu,
- kontrolowanie limitów aktywnych wypożyczeń,
- wyświetlanie aktywnych i przeterminowanych wypożyczeń,
- naliczanie kar za opóźnione zwroty,
- generowanie raportu podsumowującego stan wypożyczalni.

## Reguły biznesowe

- Student może mieć maksymalnie 2 aktywne wypożyczenia.
- Pracownik może mieć maksymalnie 5 aktywnych wypożyczeń.
- Niedostępnego sprzętu nie można wypożyczyć.
- Nie można wypożyczyć sprzętu po przekroczeniu limitu użytkownika.
- Za każdy pełny dzień opóźnienia naliczana jest kara w wysokości 10 zł.

Limity użytkowników i stawka kary są zdefiniowane w kodzie w sposób umożliwiający ich łatwą zmianę.

## Struktura projektu i decyzje projektowe

Kod został podzielony na kilka obszarów odpowiedzialności:

- **Models** – zawiera modele domenowe, takie jak `User`, `Equipment`, `EquipmentRental` oraz konkretne typy sprzętu. Modele przechowują dane i odpowiadają za ochronę własnych niezmienników, np. `Equipment.Rent()` sprawdza, czy urządzenie jest dostępne, a `EquipmentRental.Return()` uniemożliwia ponowny zwrot.
- **Services** – zawiera logikę operacji wykonywanych przez aplikację. `RentalService` koordynuje proces wypożyczenia i zwrotu, korzystając z odpowiednich modeli i serwisów. `EquipmentService` i `UserService` odpowiadają za operacje związane z poszczególnymi obszarami domeny. `ReportService` agreguje dane i generuje raport.
- **Repositories** – odpowiadają za dostęp do danych. Interfejsy repozytoriów oddzielają logikę aplikacji od sposobu przechowywania obiektów, a implementacje InMemory zapewniają przechowywanie danych w pamięci.
- **Enums** – zawiera typy wyliczeniowe wykorzystywane w różnych częściach aplikacji.
- **Program.cs** – stanowi punkt wejścia aplikacji i prezentuje przykładowe scenariusze jej działania.
- Dane są przechowywane w słownikach. Ten sposób zapewnia szybki dostęp do konkretnych obiektów po identyfikatorach.

Taki podział pozwala grupować kod według jego przeznaczenia i ogranicza mieszanie odpowiedzialności. Zastosowano go również po to, aby zmiana sposobu przechowywania danych nie wymagała ingerencji w logikę biznesową serwisów.

## Kohezja, coupling i odpowiedzialności klas

Przy projektowaniu aplikacji starano się zachować wysoką kohezję i ograniczyć coupling między poszczególnymi elementami.

- **Kohezja:** klasy skupiają się na jednym obszarze odpowiedzialności. Przykładowo `EquipmentService` obsługuje operacje związane ze sprzętem, `UserService` zarządza użytkownikami, a `PenaltyCalculator` odpowiada wyłącznie za obliczanie kar.
- **Niski coupling:** serwisy korzystają z interfejsów repozytoriów (`IEquipmentRepository`, `IUserRepository`, `IRentalRepository`), zamiast zależeć od konkretnych implementacji przechowywania danych. Dzięki temu implementację InMemory można zastąpić innym sposobem persystencji bez konieczności zmieniania logiki biznesowej.
- **Odpowiedzialności klas:** modele domenowe chronią własne reguły i niezmienniki, serwisy koordynują operacje biznesowe, a repozytoria odpowiadają za przechowywanie i pobieranie danych. Przykładowo model `Equipment` kontroluje możliwość wypożyczenia urządzenia, natomiast `RentalService` koordynuje całą operację wypożyczenia.

Zdecydowano się na interfejsy dla repozytoriów, ponieważ sposób przechowywania danych w tego rodzaju projektach może ulec zmianie. Nie wprowadzano natomiast osobnych interfejsów dla wszystkich serwisów, ponieważ w kontekście wypożyczalni uczelnianej nie przewiduje się kilku odrębnych zbiorów logiki biznesowej nad repozytoriami. 

## Uruchomienie

Wymagany jest zainstalowany .NET SDK 10.

Z poziomu katalogu projektu można uruchomić aplikację poleceniem:

```bash
dotnet run
```

Program.cs prezentuje przykładowe scenariusze obejmujące dodawanie sprzętu i użytkowników, poprawne i odrzucone próby wypożyczenia, zwroty w terminie i po terminie oraz wygenerowanie raportu końcowego.