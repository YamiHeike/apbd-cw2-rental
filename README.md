# Rental
Projekt jest aplikacją konsolową obsługującą uczelnianą wypożyczalnię sprzętu. 

## Instrukcja uruchomienia

Do uruchomienia aplikacji wymagana jest instalacja .NET SDK.

Aplikację można uruchomić za pomocą komendy ```dotnet run```

## Dodatkowe komentarze

Operacja usuwania oraz edycji zasobu nie została zaimplementowania, gdyż wymagania nie uwzględniają konieczności jej istnienia. Dane są przechowywane w pamięci, toteż zatrzymanie działania programu powoduje usunięcie niepotrzebnych danych.
W przypadku konieczności istnienia tych operacji, bardzo łatwo je dodać.

Ponadto, zdecydowałam się na użycie słownika zamiast kolekcji, jako kontenera przechowującego dane. Repozytoria InMemory nie integrują się z bazą danych, udostępniają istniejące obiekty bezpośrednio, a obiekty klasy Dictionary oferują wyższą wydajność wyszukiwania niż obiekty klasy List.
