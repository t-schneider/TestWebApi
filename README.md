# TestWebApi

Ein einfaches Beispiel fuer eine ASP.NET 8 WebAPI mit Docker und Hangfire.

## Endpoint

`GET /api/time/now`

`POST /jobs/demo`

`GET /hangfire`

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

Die API laeuft dann fest unter `http://localhost:5000/api/time/now`.

Hangfire Dashboard:

`http://localhost:5000/hangfire`

## Mit Docker starten

```powershell
docker compose up --build
```

Danach ist die API unter `http://localhost:8080/api/time/now` erreichbar.

Hangfire Dashboard mit Docker:

`http://localhost:8080/hangfire`

## Demo-Job ausloesen

```powershell
Invoke-RestMethod -Method Post -Uri "http://localhost:5000/jobs/demo"
```

Der Job erscheint in Hangfire als `jobs/TenSeconds`, schreibt 10 Sekunden lang jede Sekunde die aktuelle Uhrzeit in die Hangfire-Ausgabe und beendet sich dann mit `Jobs done.`.

Hinweis: Fuer dieses Beispiel wird ein In-Memory-Storage verwendet. Das ist einfach fuer lokale Tests, aber nicht fuer Produktion geeignet.
