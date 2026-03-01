# TestWebApi

Ein einfaches Beispiel fuer eine ASP.NET 8 WebAPI mit Docker.

## Endpoint

`GET /api/time/now`

Beispielantwort:

```json
{
  "weekday": "Saturday",
  "date": "2026-02-28",
  "time": "22:35:10",
  "timestamp": "2026-02-28T22:35:10.1234567+01:00"
}
```

## Lokal starten

```powershell
dotnet run
```

Danach ist die API standardmaessig unter `http://localhost:5000/api/time/now` erreichbar.

## Mit Docker starten

```powershell
docker compose up --build
```

Danach ist die API unter `http://localhost:8080/api/time/now` erreichbar.
