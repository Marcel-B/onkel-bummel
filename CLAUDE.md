# CLAUDE.md

Onkel Bummel ist Marcels eigener Benachrichtigungsdienst für einen Nutzer, Ersatz für ntfy. Sender sind Slipways,
fil-o-mat, die Grafana-Alarme und Tonwerk-AI. Was er können soll, steht in [docs/SPEC.md](docs/SPEC.md) (API, Anmeldung,
Push, Metriken), wie man ihn startet, testet und betreibt, im [README.md](README.md). Diese Datei sammelt nur, was dort
nicht steht oder leicht übersehen wird.

## Aufbau

| Teil | Wo |
|---|---|
| Server, C# / .NET 10, SQLite mit FTS5 | `backend/src/OnkelBummel.Api`, Tests in `backend/tests/OnkelBummel.Api.Tests` |
| Web-Oberfläche, Vue 3 + TypeScript + Tailwind + Pinia | `backend/web`, gebaut nach `wwwroot` des Servers (nicht eingecheckt) |
| iOS-App, SwiftUI ab iOS 17 | `ios/`, Projekt aus `ios/project.yml` per XcodeGen (nicht eingecheckt), Logik und Tests in `ios/OnkelBummelKit` |
| Betrieb | `deploy/` (Proxmox-LXC, Eigenbetrieb), Workflows in `.github/workflows/` |
| Icon | `docs/icon/` (Poststempel mit Postbotenmütze und Schnurrbart; Favicon ist die Variante ohne Schrift) |

## Arbeiten in der Cloud-Umgebung

- Dort gibt es weder .NET noch Swift, und `builds.dotnet.microsoft.com` ist gesperrt. `dotnet test` und `swift test`
  laufen nur in CI: `server-image.yml` (Backend, bei PRs auf `backend/**`) und `ios-check.yml` (bei PRs auf `ios/**`).
  Nach dem Push die Checks des PRs abwarten statt „getestet“ zu behaupten.
- Die Web-Oberfläche lässt sich mit Node lokal bauen und testen (`npm test`, `npm run lint`, `npm run build` in `backend/web`).
- Migrationen brauchen `dotnet ef` (siehe README, Abschnitt Datenbank-Migrationen); eine Migration, die `Title`, `Body` oder
  `Tags` von `Messages` ändert, muss die FTS5-Tabelle und ihre Trigger aus `Data/MessageSearch.cs` mitziehen.

## Betrieb und Anmeldung

- Marcels Server läuft als LXC (CT 106) auf Proxmox, nur im Tailnet. `server-image.yml` baut bei jedem Push auf `main`
  das Image nach GHCR, der LXC zieht es per Timer (`deploy/proxmox/update.sh`). Ein Merge nach `main` geht also nach
  wenigen Minuten live.
- Anmeldung in Marcels Betrieb über den eigenen Identity-Server ([Marcel-B/Identity](https://github.com/Marcel-B/Identity),
  OIDC). Schlüssel-Präfixe: `ob_` (Publish-Token), `obr_` (Lese-Token), `obk_` (Zugangsschlüssel ohne Identity-Server).
- Eigenbetrieb ohne Identity-Server mit Zugangsschlüssel (`--new-access-key`, `deploy/eigener-server/docker-compose.yml`).
  Die Anleitung für andere steht auch auf marcelbenders.com (Repo Marcel-B/com, wie die Datenschutzseite
  `/datenschutz-onkel-bummel.html`). Änderungen dafür dürfen Marcels eigenen Server mit `Oidc:Issuer` nicht verändern.
- TestFlight baut `testflight.yml` bei jedem Push auf `main`, der `ios/` ändert.
- Die Startseite des Heimnetzes, auf der Onkel Bummel unter „Eigene Apps“ steht, liegt nicht in diesem Repo.

## Fallstricke

- iOS: `List(selection:)` mit gesetzter Auswahl schluckt die Taps auf `NavigationLink`. Die Liste bekommt die Auswahl
  deshalb nur im Bearbeiten-Modus (`ios/OnkelBummel/Views/MessageList.swift`).
- Die App kann sich mit dem Zugangsschlüssel noch nicht anmelden, und Push geht nur mit dem APNs-Schlüssel aus Marcels
  Team (fremde Server bräuchten ein Relay).

## Offene Punkte und Entscheidungen

Was offen ist oder auf eine Entscheidung wartet, pflegt Marcel in [docs/offene-punkte.md](docs/offene-punkte.md).
Erledigte Punkte werden dort gelöscht, nicht abgehakt. Stand der App-Store-Entscheidung: Release nur für Marcel mit
Demo-Modus („Ohne Server ausprobieren“), vorerst ohne Push-Relay; offen ist, ob öffentlich oder „Unlisted“.

## Konventionen

- Doku, Commit-Nachrichten und Branch-Namen auf Deutsch; Kommentare im Code auf Englisch.
- Neue Funktionen in `docs/SPEC.md` beschreiben, Bedienung und Betrieb im README, Offenes in `docs/offene-punkte.md`.
- In README und Spezifikation steht `<tailnet>` statt des echten Tailnet-Namens; Schlüssel gehören nie ins Repo.
