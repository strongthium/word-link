<p align="center">
  <a href="https://strongthium.com" title="Strongthium Labs"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/banner-2200x440.png" alt="Strongthium Labs: Take back control of your internet."></a>
</p>

[word-link](../README.md) › [Manual](README.md) › The command line

# The command line

`word-link` needs nothing on its command line: run it and it opens the board as it was left. The switches are for
trying it out, and for the pictures in this manual.

```
word-link --sample                    # the made-up board of the pictures
word-link --theme dark                # light or dark, rather than following Windows
word-link --sample --find             # finds a clue at once
word-link --sample --team blue --find # for blue
word-link --sample --guess --clue music --number 2   # the guessers' side, with a clue
word-link --sample --guess --clue sweet --claude      # and Claude's picks (made up, in the sample)
word-link --data D:\Games\word-link   # keeps the game in that folder
word-link --about                     # opens About as well
word-link --settings                  # opens Settings as well
```

| | |
|---|---|
| `--sample` | a made-up board of 25 words instead of the saved one, and the same words in the guess grid with three picked. Nothing is saved, **Ask Claude** shows a made-up answer without asking Claude, and About doesn't ask GitHub |
| `--theme light` or `--theme dark` | the look, rather than following Windows' light or dark mode |
| `--team red` or `--team blue` | opens with **Clue for** set to that team |
| `--find` | presses **Find a clue** once the window is open |
| `--claude` | presses **Ask Claude** once the window is open, on the side that opens (it asks Claude, unless with `--sample`) |
| `--about` | opens the About window as well |
| `--settings` | opens the Settings window as well |
| `--guess` | opens the guessers' side (see [Guessing](guessing.md)) |
| `--clue <word>` | types that clue on the guessers' side |
| `--number <n>` | sets the clue's number, 1 to 9 |
| `--data <folder>` | keeps the board, the guess grid and the settings in that folder instead of `%LOCALAPPDATA%\Strongthium\word-link\`: a game of its own, or one on a USB stick |
| `--wait-for <pid>` | used by an update: the new program waits for the old one to close, then deletes it |

← [About and updates](about.md) · [Contents](README.md) · [Messages](messages.md) →

<!-- strongthium-links -->

---

<p align="center"><sub>
<b>Strongthium open-source tools:</b> <a href="https://github.com/strongthium/cd-keeper">CD Keeper</a> · <a href="https://github.com/strongthium/emudhra-security-patch">eMudhra Security Patch</a> · <a href="https://github.com/strongthium/folder-size">Folder Size</a> · <a href="https://github.com/strongthium/health-reminder">Health Reminder</a> · <a href="https://github.com/strongthium/host-dossier">Host Dossier</a> · <a href="https://github.com/strongthium/music-id">Music ID</a> · <a href="https://github.com/strongthium/outbound-watch">Outbound Watch</a> · <a href="https://github.com/strongthium/paste-file">Paste File</a> · <a href="https://github.com/strongthium/raw-convert">RAW Convert</a> · <a href="https://github.com/strongthium/video-dispatch">Video Dispatch</a> · <a href="https://github.com/strongthium/webdav-server">WebDAV Server</a> · <a href="https://github.com/strongthium/which-windows">Which Windows</a> · <b>Word Link</b><br>
<b>More from Strongthium:</b> <a href="https://strongthium.com/linux-server-firewall">Guard</a> · <a href="https://strongthium.com/self-hosted-mail-server">Mail</a> · <a href="https://strongthium.com/self-hosted-live-chat">Chat</a> · <a href="https://strongthium.com/windows-ssh-client">Remote</a> · <a href="https://strongthium.com/twilio-sms-desktop-app">SMS</a> · <a href="https://strongthium.com/time-tracking-invoicing-software">Work</a> · <a href="https://strongthium.com/windows-registry-editor">Registry</a> · <a href="https://strongthium.com/cfml-server">DotCF</a> · <a href="https://strongthium.com/self-hosted-music-server">Music</a> · <a href="https://strongthium.com/video-conferencing-dial-up-modem">Convey</a><br>
<a href="https://strongthium.com">Strongthium Labs</a> · Take back control of your internet.
</sub></p>
