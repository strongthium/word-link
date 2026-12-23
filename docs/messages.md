<p align="center">
  <a href="https://strongthium.com" title="Strongthium Labs"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/banner-2200x440.png" alt="Strongthium Labs: Take back control of your internet."></a>
</p>

[word-link](../README.md) › [Manual](README.md) › Messages

# Messages

What each message means, and what to do about it.

## Finding a clue

| | |
|---|---|
| *There are no unguessed red words.* (or blue) | every word of that team is marked guessed, or there are none: add them, or the game is won |
| *None of the red words are in the word table.* | the table knows none of the team's words: check the spelling, or **Ask Claude** |
| *No clue keeps clear of the other words at this boldness. Try Bold.* | every clue it could give is too close to another word: choose **Bold** |
| *No clue keeps clear of the other words. Mark guessed words, or check the spelling.* | the same, at **Bold**: mark the words already guessed, which no longer count, or **Ask Claude** |
| *ZYZZYVA isn't a word it knows, so it was left out. Check the spelling, or ask Claude.* | under the clues: the table doesn't know that word, so the clues neither aim for it nor avoid it |
| *The board couldn't be saved: …* | the folder in `%LOCALAPPDATA%` couldn't be written to, with Windows' reason. The board on the screen is still right |

## Guessing

| | |
|---|---|
| *SWEETT isn't a word it knows. Check the spelling.* | the clue isn't in the word table: check it, or try a word close to it |
| *There are no words on the board yet.* | type the 25 words into the box above the grid first |
| *Every word on the board has been marked.* | every word is picked: the game is over, or a word was marked by mistake |
| *OCEAN is on the board itself, so it isn't a fair clue; it's left out.* | the clue is one of the words in the grid, which a clue can't be: that word is left out of the list |
| *ZYZZYVA isn't a word it knows, so it was left out.* | under the list: the table doesn't know that word in the grid, so it's never lit up |
| *Nothing on the board fits it well. The closest are below.* | no word still in play fits the clue even weakly: the three closest are listed anyway |
| *The board holds 25 words, so 2 were left out.* | more words were typed than there were empty tiles: take a word off to make room |
| *The board couldn't be saved: …* | as above: the grid on the screen is still right |
| *Claude picked no word that's still on the board; ask again.* | under **Ask Claude**: every word Claude gave was already picked, or isn't on the board. The other **Ask Claude** messages below apply too |

## Ask Claude

| | |
|---|---|
| *Add your Anthropic API key in Settings to ask Claude.* | no key is saved: see [Settings](settings.md) |
| *The Anthropic API key wasn't accepted: check it in Settings.* | the key is wrong, or was revoked: save a new one |
| *Anthropic is busy, or the key's limit is reached: try again in a minute.* | Anthropic is overloaded, or the key has hit its rate or spending limit (see console.anthropic.com) |
| *Anthropic had a problem answering; try again in a minute.* | an error on Anthropic's side |
| *Anthropic couldn't answer: …* | anything else Anthropic turned down, with its reason |
| *Couldn't reach Anthropic: check the internet connection.* | no connection to `api.anthropic.com` |
| *Anthropic took too long to answer; try again.* | no answer within three minutes |
| *Claude declined to answer this one.* | Claude turned the question down: change a word, or try again |
| *Claude didn't answer; try again.*, *Claude didn't give a clue; try again.*, *Claude's answer couldn't be read; try again.* | an empty or broken answer: ask again |
| *Claude suggested "oceans", which is too close to OCEAN on the board; ask again.* | Claude's clue breaks the rules (see [How it finds a clue](how-it-works.md)): ask again for another |
| *There are no unguessed blue words.* | as above |

## Settings

| | |
|---|---|
| *Anthropic API keys start with sk-ant-. Save this one anyway?* | what was typed doesn't look like a key: **No**, and paste it again |
| *The key couldn't be saved: …* | the settings file couldn't be written, with Windows' reason |

## About and updates

| | |
|---|---|
| *Couldn't ask GitHub for the latest version* | with the reason under it: no connection, *GitHub took too long to answer.*, or *GitHub's answer couldn't be read.* Press **Check again** later |
| *The update wasn't installed* | with the reason under it, and the old version still in place |
| *This program can't be replaced from here: … needs an administrator to change it.* | the program is in a folder you can't change, such as `C:\Program Files`: download the new version from **What's new**, or move the program to a folder of your own |
| *The download of … doesn't match the release's SHA256SUMS, so nothing was changed.* | the download was damaged: try again |
| *The release has no …*, *SHA256SUMS doesn't list …*, *The download doesn't hold word-link.exe.* | the release isn't as expected, and nothing was changed: download it by hand from **What's new** |

← [The command line](command-line.md) · [Contents](README.md) · [Your data](your-data.md) →

<!-- strongthium-links -->

---

<p align="center"><sub>
<b>Strongthium open-source tools:</b> <a href="https://github.com/strongthium/cd-keeper">CD Keeper</a> · <a href="https://github.com/strongthium/emudhra-security-patch">eMudhra Security Patch</a> · <a href="https://github.com/strongthium/folder-size">Folder Size</a> · <a href="https://github.com/strongthium/health-reminder">Health Reminder</a> · <a href="https://github.com/strongthium/host-dossier">Host Dossier</a> · <a href="https://github.com/strongthium/music-id">Music ID</a> · <a href="https://github.com/strongthium/outbound-watch">Outbound Watch</a> · <a href="https://github.com/strongthium/paste-file">Paste File</a> · <a href="https://github.com/strongthium/raw-convert">RAW Convert</a> · <a href="https://github.com/strongthium/video-dispatch">Video Dispatch</a> · <a href="https://github.com/strongthium/webdav-server">WebDAV Server</a> · <a href="https://github.com/strongthium/which-windows">Which Windows</a> · <b>Word Link</b><br>
<b>More from Strongthium:</b> <a href="https://strongthium.com/linux-server-firewall">Guard</a> · <a href="https://strongthium.com/self-hosted-mail-server">Mail</a> · <a href="https://strongthium.com/self-hosted-live-chat">Chat</a> · <a href="https://strongthium.com/windows-ssh-client">Remote</a> · <a href="https://strongthium.com/twilio-sms-desktop-app">SMS</a> · <a href="https://strongthium.com/time-tracking-invoicing-software">Work</a> · <a href="https://strongthium.com/windows-registry-editor">Registry</a> · <a href="https://strongthium.com/cfml-server">DotCF</a> · <a href="https://strongthium.com/self-hosted-music-server">Music</a> · <a href="https://strongthium.com/video-conferencing-dial-up-modem">Convey</a><br>
<a href="https://strongthium.com">Strongthium Labs</a> · Take back control of your internet.
</sub></p>
