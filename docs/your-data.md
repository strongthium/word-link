<p align="center">
  <a href="https://strongthium.com" title="Strongthium Labs"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/banner-2200x440.png" alt="Strongthium Labs: Take back control of your internet."></a>
</p>

[word-link](../README.md) › [Manual](README.md) › Your data

# Your data

What `word-link` keeps, where, and what it sends.

## What it keeps

One folder, `%LOCALAPPDATA%\Strongthium\word-link\`, and nothing anywhere else:

| | |
|---|---|
| `board.json` | the board's words, their colours and which are guessed, with whose clue it was, the boldness, whether the clues were found, and Claude's clue. Written at every change |
| `guess.json` | the guess grid's 25 words and what each turned out to be, the clue and its number, and Claude's picks for it. Written at every change |
| `settings.json` | the Anthropic API key, encrypted for your Windows account (DPAPI), so it can't be read from another account or another PC; and which side was open last. Only once a key is saved or the side is changed |

**Open the folder**, in [Settings](settings.md), shows it in Explorer. To remove everything, close the program and
delete the folder. A damaged `board.json` or `guess.json` is ignored, and the program starts with an empty board or grid.

The sample (`--sample`) writes nothing. `--data <folder>` keeps everything in that folder instead (see
[The command line](command-line.md)).

## What it sends

| | When | To | What |
|---|---|---|---|
| **Find a clue** | never | | it works on the PC, from the table inside the program |
| **Guess** | never | | the same: it works on the PC |
| **Ask Claude** | each time it's pressed | `api.anthropic.com`, with your key | which team, the board's words by colour (guessed and unguessed), and the boldness. See [Ask Claude](ask-claude.md) |
| **Ask Claude**, guessing | each time it's pressed | `api.anthropic.com`, with your key | the words still in play, the words picked with what each turned out to be, and the clue with its number. See [Guessing](guessing.md#ask-claude) |
| The update check | when About is opened, or **Check again** is pressed | `api.github.com` and, to update, `github.com` | that the question came from your address, and which program and version asked. See [About and updates](about.md) |

Nothing else: no statistics, no crash reports, no other connections.

← [Messages](messages.md) · [Contents](README.md)

<!-- strongthium-links -->

---

<p align="center"><sub>
<b>Strongthium open-source tools:</b> <a href="https://github.com/strongthium/cd-keeper">CD Keeper</a> · <a href="https://github.com/strongthium/emudhra-security-patch">eMudhra Security Patch</a> · <a href="https://github.com/strongthium/folder-size">Folder Size</a> · <a href="https://github.com/strongthium/health-reminder">Health Reminder</a> · <a href="https://github.com/strongthium/host-dossier">Host Dossier</a> · <a href="https://github.com/strongthium/music-id">Music ID</a> · <a href="https://github.com/strongthium/outbound-watch">Outbound Watch</a> · <a href="https://github.com/strongthium/paste-file">Paste File</a> · <a href="https://github.com/strongthium/raw-convert">RAW Convert</a> · <a href="https://github.com/strongthium/video-dispatch">Video Dispatch</a> · <a href="https://github.com/strongthium/webdav-server">WebDAV Server</a> · <a href="https://github.com/strongthium/which-windows">Which Windows</a> · <b>Word Link</b><br>
<b>More from Strongthium:</b> <a href="https://strongthium.com/linux-server-firewall">Guard</a> · <a href="https://strongthium.com/self-hosted-mail-server">Mail</a> · <a href="https://strongthium.com/self-hosted-live-chat">Chat</a> · <a href="https://strongthium.com/windows-ssh-client">Remote</a> · <a href="https://strongthium.com/twilio-sms-desktop-app">SMS</a> · <a href="https://strongthium.com/time-tracking-invoicing-software">Work</a> · <a href="https://strongthium.com/windows-registry-editor">Registry</a> · <a href="https://strongthium.com/cfml-server">DotCF</a> · <a href="https://strongthium.com/self-hosted-music-server">Music</a> · <a href="https://strongthium.com/video-conferencing-dial-up-modem">Convey</a><br>
<a href="https://strongthium.com">Strongthium Labs</a> · Take back control of your internet.
</sub></p>
