<p align="center">
  <img src="src/SnapText.Windows/Assets/Logo.png" width="96" height="96" alt="SnapText">
</p>

<h1 align="center">SnapText</h1>

<p align="center">
  <b>Sprechen. Text. Fertig.</b><br>
  Diktieren unter Windows 11, die Spracherkennung läuft komplett auf deinem PC.
</p>

Tastenkürzel halten, sprechen, loslassen: SnapText macht aus deiner Sprache Text und fügt ihn dort ein, wo dein Cursor steht. Die Spracherkennung läuft lokal (Parakeet oder Whisper). Es gibt kein Konto und keinen Server, und kein Audio verlässt den PC.

SnapText basiert auf [Blitztext für Windows](https://github.com/Marlon1694/Blitztext-Win), einer Portierung von [Blitztext für macOS](https://github.com/cmagnussen/blitztext-app). Beide stehen unter MIT-Lizenz. SnapText ist ein eigenständiges Projekt und gehört nicht zu Blackboat oder den Autoren dieser Projekte.

## So funktioniert's

1. **Halten:** `Strg + Win` gedrückt halten.
2. **Sprechen.** Unten am Bildschirm zeigt eine kleine Anzeige, dass SnapText zuhört.
3. **Loslassen.** SnapText transkribiert auf deinem PC.
4. **Fertig.** Der Text erscheint am Cursor, passend zum Text drumherum. Deine Zwischenablage ist danach wieder wie vorher.

## Modi

| Modus | Tastenkürzel | Was passiert |
|---|---|---|
| **SnapText** | `Strg + Win` | Sprache zu exaktem Text, **komplett lokal** |
| **SnapText+** | `Strg + Umschalt + Win` | Sprache zu sauber geschriebenem Text |
| **SnapText $%&!** | `Strg + Alt + Win` | Frust zu einer ruhigen, wirksamen Nachricht |
| **SnapText :)** | `Alt + Win` | Text mit passenden Emojis |

Jedes Kürzel lässt sich in den Einstellungen ändern. **Halten** oder **Drücken** (einmal starten, nochmal oder `Esc` zum Stoppen) ist einstellbar.

Die drei Schreibmodi (SnapText+, $%&! und :)) brauchen zusätzlich ein Sprachmodell, das den Text umformuliert. Wenn es lokal bleiben soll: [Ollama](https://ollama.com) oder [LM Studio](https://lmstudio.ai) auf demselben PC installieren und in SnapText unter **Einstellungen > Modell-Anbieter > Eigene Adresse** eintragen. Alternativ geht ein Cloud-Anbieter (OpenAI, Anthropic, Gemini, Mistral, OpenRouter) mit eigenem API-Key; dann geht der *erkannte Text* (nie das Audio) an diesen Anbieter.

## Funktionen

- **Lokale Spracherkennung:** Parakeet v3 (NVIDIA Parakeet TDT 0.6B v3 über sherpa-onnx, schnell auf jeder CPU, 25 europäische Sprachen) oder OpenAI Whisper über whisper.cpp (rund 100 Sprachen).
- **Zahlen, Uhrzeiten und E-Mail-Adressen (Deutsch):** „zwölftausendfünfhundert Euro“ wird „12500 Euro“, „drei Komma fünf Prozent“ wird „3,5 Prozent“, „16 Uhr 45 bis 17 Uhr 5“ wird „16:45 bis 17:05 Uhr“, „max punkt meier at firma punkt de“ wird „max.meier@firma.de“. Kleine Zahlen ohne Einheit („zwei Personen“) bleiben Wörter.
- **Passt sich an:** Leerzeichen und Groß-/Kleinschreibung folgen dem Text am Cursor. SnapText liest dazu das Textfeld über UI Automation, Passwortfelder nie.
- **Modus je App oder Website:** z. B. Outlook immer SnapText+, alles andere wortgenau.
- **Ton aus beim Aufnehmen:** Musik oder Podcast sind stumm, solange du sprichst.
- **Sprachmemos und WhatsApp-Sprachnachrichten:** Audiodatei wählen und den Text bekommen.
- **Wörterbuch:** Eigennamen in deiner Schreibweise und feste Ersetzungen („n acht n“ wird „n8n“).
- **Verlauf:** letzte Ergebnisse, mit Windows (DPAPI) für dein Konto verschlüsselt, nur auf diesem PC.

## Installation

Sobald es ein Release gibt: unter [Releases](https://github.com/Iceman4188/SnapText/releases) `SnapText-Setup-x.y.z.exe` laden und starten (keine Administratorrechte nötig). Bis dahin baut die GitHub Action bei jedem Push Installer und portable ZIP als Artifact **SnapText**.

1. Windows SmartScreen kann warnen, weil der Installer nicht signiert ist: **Weitere Informationen > Trotzdem ausführen**.
2. SnapText erscheint im Infobereich der Taskleiste.
3. Unter **Einstellungen > Modelle** einmal ein Sprachmodell laden. Empfohlen: **Parakeet v3** (rund 490 MB).
4. In Windows unter **Einstellungen > Datenschutz und Sicherheit > Mikrofon** muss „Desktop-Apps Zugriff auf das Mikrofon erlauben“ an sein.
5. `Strg + Win` halten, sprechen, loslassen.

**Voraussetzungen:** Windows 10 (1809) oder Windows 11, 64 Bit, rund 1 GB freier Arbeitsspeicher für das Sprachmodell.

## Datenschutz

```text
Spracherkennung:   dein PC (Parakeet oder Whisper, CPU)
Schreibmodi:       Ollama/LM Studio auf deinem PC, oder ein Anbieter mit deinem API-Key
Modell-Download:   GitHub (Parakeet) bzw. Hugging Face (Whisper), einmal pro Modell, mit Prüfsumme
Update-Prüfung:    GitHub-Releases dieses Projekts (abschaltbar)
```

Einstellungen liegen in `%APPDATA%\SnapText`, Verlauf, Modelle und Protokoll in `%LOCALAPPDATA%\SnapText`. API-Keys liegen in der Windows-Anmeldeinformationsverwaltung. Das Protokoll enthält nie diktierten Text.

## Selbst bauen

Du brauchst das [.NET 10 SDK](https://dotnet.microsoft.com/download). Gebaut wird auch unter Linux und macOS, laufen muss die App unter Windows.

```powershell
git clone https://github.com/Iceman4188/SnapText.git
cd SnapText
dotnet test tests/SnapText.Core.Tests
dotnet publish src/SnapText.Windows -c Release -o publish
publish\SnapText.exe
```

Installer: [Inno Setup 6](https://jrsoftware.org/isinfo.php), dann `iscc /DAppVersion=0.1.0 /DPublishDir=..\publish installer\SnapText.iss`.

Selbsttest auf einem echten Windows (rendert alle Seiten, prüft Zwischenablage, Tastatur-Hook, Anmeldeinformationen, DPAPI, Modell-Download und Transkription):

```powershell
publish\SnapText.exe --self-test .\selftest --install-models --audio sprache.wav
```

```text
src/SnapText.Core/      Plattformunabhängig: Nachbearbeitung (inkl. Zahlen, Uhrzeiten, E-Mail),
                        Einfügen am Cursor, Absätze, Prompts, Modell-Anbieter, Einstellungen, Verlauf
src/SnapText.Speech/    Lokale Spracherkennung: Parakeet (sherpa-onnx), Whisper (whisper.cpp)
src/SnapText.Windows/   WPF-App im Infobereich: Tastatur-Hook, WASAPI-Aufnahme, Zwischenablage,
                        UI Automation, Tray, Aufnahme-Anzeige, Selbsttest
tests/                  Unit-Tests (portiert aus dem macOS-Original)
installer/              Inno-Setup-Skript
```

## Lizenz

MIT-Lizenz, siehe [LICENSE](LICENSE). Komponenten, Modelle und Herkunft des Codes: [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
