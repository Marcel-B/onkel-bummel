# CLAUDE.md

Hier liegt nur noch die iOS-App von Onkel Bummel, Marcels eigenem Benachrichtigungsdienst. Server, Web-Oberfläche, Spezifikation und Betrieb liegen in Gitea (`Marcel/onkel-bummel`, lokal `~/repos/onkel-bummel-rust`); die API steht dort in `docs/SPEC.md`. Wie man die App baut, testet und veröffentlicht, steht im [README.md](README.md).

## Aufbau

| Teil | Wo |
|---|---|
| iOS-App, SwiftUI ab iOS 17 | `ios/`, Projekt aus `ios/project.yml` per XcodeGen (nicht eingecheckt), Logik und Tests in `ios/OnkelBummelKit` |
| Workflows | `.github/workflows/`: `ios-check.yml` (PRs), `testflight.yml` (Push auf `main`, der `ios/` ändert) |
| Icon | `docs/icon/` (Poststempel mit Postbotenmütze und Schnurrbart) |
| Alter .NET-Server | Branch `dotnet-server`, eingefroren. Nicht ändern oder löschen: Die Anleitungen auf marcelbenders.com laden von dort, und nur zu genau diesem Commit gibt es das Image in GHCR. |

## Leicht zu übersehen

- In der Cloud-Umgebung gibt es kein Swift; `swift test` läuft nur in CI. Nach dem Push die Checks des PRs abwarten statt „getestet“ zu behaupten.
- `List(selection:)` mit gesetzter Auswahl schluckt die Taps auf `NavigationLink`. Die Liste bekommt die Auswahl deshalb nur im Bearbeiten-Modus (`ios/OnkelBummel/Views/MessageList.swift`).
- Die App kann sich mit dem Zugangsschlüssel (`obk_`) noch nicht anmelden, und Push geht nur mit dem APNs-Schlüssel aus Marcels Team.

## Konventionen

- Doku, Commit-Nachrichten und Branch-Namen auf Deutsch; Kommentare im Code auf Englisch.
- Offenes pflegt Marcel in [docs/offene-punkte.md](docs/offene-punkte.md); Erledigtes wird dort gelöscht. Stand der App-Store-Entscheidung: Release nur für Marcel mit Demo-Modus, vorerst ohne Push-Relay; offen ist, ob öffentlich oder „Unlisted“.
- In der Doku steht `<tailnet>` statt des echten Tailnet-Namens; Schlüssel gehören nie ins Repo.
