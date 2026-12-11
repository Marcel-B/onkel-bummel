# Onkel Bummel für iOS

Die iPhone-App zu Onkel Bummel, Marcels eigenem Benachrichtigungsdienst mit Verlauf, Suche und Bildern: Einrichtung mit Login, Inbox, Topics mit Galerie, Suche, Abos, Cache und Live-Updates, Notification Service Extension, Demo ohne Server, Privacy Manifest. Was noch offen ist: [docs/offene-punkte.md](docs/offene-punkte.md).

**Der Server liegt nicht mehr hier.** Seit Dezember 2026 läuft er in Rust und wird in einem eigenen, nicht öffentlichen Repository weiterentwickelt. Den letzten Stand des Servers in C# / .NET 10 samt Web-Oberfläche, Spezifikation und Anleitungen für den eigenen Betrieb gibt es im Branch [`dotnet-server`](https://github.com/Marcel-B/onkel-bummel/tree/dotnet-server). Er bekommt keine Updates mehr, auch keine Sicherheitsupdates.

## Bauen

Voraussetzung: Xcode und [XcodeGen](https://github.com/yonaskolb/XcodeGen) (`brew install xcodegen`). Das Xcode-Projekt wird aus `ios/project.yml` erzeugt und nicht eingecheckt.

```bash
cd ios
xcodegen
open OnkelBummel.xcodeproj
```

Signiert wird automatisch mit dem Team `6GGU8ET2C4`. Die App braucht im Identity-Server den Public Client `onkel-bummel-ios` mit der Redirect-URI `com.b-velop.onkel-bummel:/oauth/callback` und dem Scope `onkel-bummel-api`.

Im Simulator lässt sich die Server-Adresse beim Start vorgeben: `xcrun simctl launch booted com.b-velop.onkel-bummel -setupServer onkel-bummel.<tailnet>.ts.net`. Einen Push mit Bild probiert man dort mit `xcrun simctl push booted com.b-velop.onkel-bummel push.json` aus. Ohne Server geht es mit „Ohne Server ausprobieren“ bei der Einrichtung.

## Tests

```bash
cd ios/OnkelBummelKit
swift test
```

Jeder Pull Request, der `ios/` ändert, baut die App und testet `OnkelBummelKit` ([ios-check.yml](.github/workflows/ios-check.yml)).

## TestFlight

Jeder Push auf `main`, der `ios/` ändert, baut die App auf GitHub Actions ([testflight.yml](.github/workflows/testflight.yml)), testet OnkelBummelKit und lädt den Build für interne Tester hoch; von Hand mit `gh workflow run testflight.yml`. Die Build-Nummer ist die Uhrzeit (UTC, `JJJJMMTTHHMM`), die Version kommt aus `MARKETING_VERSION` in `ios/project.yml`. Beim Export bekommt die App die Distribution-Signatur und `aps-environment` = production und meldet sich damit für Pushes über Apples Produktions-Server an. Dafür braucht das Repo einen App-Store-Connect-API-Schlüssel (Teamschlüssel, Rolle App Manager) als Secrets, einzutragen mit `ios/scripts/testflight-secrets.sh`. Ohne Secrets überspringt der Workflow den Upload mit einer Warnung.
