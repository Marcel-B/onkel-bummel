# Offene Punkte

Was bei der iOS-App noch offen ist oder eine Entscheidung braucht. Erledigte Punkte hier löschen. Stand: 11.12.2026. Was den Server betrifft, steht in dessen Repository.

## App Store (Entscheidung vom 04.11.2026: nur für mich, mit Demo)

1. **Datenschutzseite** auf marcelbenders.com (com #29) mergen; erst dann führen die Links in der App ins Ziel.
2. **Store-Eintrag** in App Store Connect: Datenschutz-URL `https://marcelbenders.com/datenschutz-onkel-bummel.html`, Support-URL die Projektseite, Privacy Labels „Keine Daten erfasst“, EU-Händlerstatus (nicht gewerblich), Altersfreigabe, Screenshots aus der Demo, Kategorie.
3. **Review-Notizen:** Die App ist der Client für einen selbst gehosteten Server; zum Prüfen „Ohne Server ausprobieren“ und in den Einstellungen „Beispielnachricht senden“. Dazu ein kurzes Video vom echten Betrieb mit Push.
4. **Verteilung wählen:** öffentlich oder „Unlisted“ (nur über den Link auffindbar).

## App für fremde Server

1. **App mit Zugangsschlüssel.** Bei der Einrichtung `login` aus `/api/v1/config` lesen; bei `key` den Schlüssel abfragen, in der Keychain ablegen und als Bearer senden statt OIDC. Das setzt voraus, dass die App im App Store auch fremde Server unterstützen soll (siehe App Store).
2. **Push für fremde Server.** APNs nimmt Pushes an die App nur mit dem Schlüssel aus Marcels Team an. Möglich wäre ein Relay wie bei ntfy.sh, das Marcel betreibt; ohne Relay gibt es bei anderen keinen Push, nur den Live-Stream bei offener App. Entscheidung steht aus.

## Funktionen

1. **Kurzbefehle und Widget.** App Intents für Kurzbefehle, z. B. „Nachricht senden“ und „Ungelesene zeigen“, und ein Widget „Ungelesen“.
