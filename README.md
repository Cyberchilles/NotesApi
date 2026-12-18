# Notes API

Autor projektu — [Cyberchilles](https://github.com/Cyberchilles).

Proste API do zapisywania notatek w ASP.NET Core. Dane są przechowywane w SQLite przez Entity Framework Core. Każda notatka należy do użytkownika, który ją utworzył.

## Uruchomienie

Do uruchomienia potrzebujesz **.NET 10 SDK**. Wykonaj polecenie w katalogu z plikiem `NotesApi.csproj`.

```bash
dotnet run --urls http://localhost:5080
```

Przy pierwszym uruchomieniu aplikacja tworzy bazę `notes.db` i stosuje migracje. Domyślnie klucz JWT jest losowany przy starcie, więc po restarcie trzeba się ponownie zalogować. Stały klucz można przekazać w zmiennej środowiskowej `Jwt__Key` (co najmniej 32 bajty).

## Endpointy

| Metoda i trasa | Dane w żądaniu | Odpowiedź po sukcesie |
| --- | --- | --- |
| `POST /register` | `email`, `password` | `201 Created` |
| `POST /login` | `email`, `password` | `200 OK`, JWT jako pojedynczy string JSON |
| `GET /notes` | — | `200 OK`, lista własnych notatek |
| `GET /notes/{id}` | — | `200 OK`, notatka z polami `id` i `content` |
| `POST /notes` | `content` | `201 Created`, nowa notatka z polami `id` i `content` |
| `PUT /notes/{id}` | `content` | `204 No Content` |
| `DELETE /notes/{id}` | — | `204 No Content` |

Przy operacjach na notatkach dodaj nagłówek `Authorization: Bearer <token>`. Brak ważnego tokena daje `401`, próba dostępu do cudzej notatki daje `403`, a nieistniejące `id` daje `404`.

## Testy z zadania

1. Skopiuj pliki od prowadzącego do folderu `wwwroot` i nazwij je `index.html` oraz `main.js`.
2. Uruchom aplikację i wejdź na `http://localhost:5080/`. Testy uruchomią się automatycznie.
3. Przed kolejnym przebiegiem zatrzymaj aplikację i uruchom ją z osobną, pustą bazą lub usuń lokalną bazę testową. Testy rejestrują za każdym razem te same dwa konta.
