<p align="center">
  <a href="https://strongthium.com" title="Strongthium Labs"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/banner-2200x440.png" alt="Strongthium Labs: Take back control of your internet."></a>
</p>

[word-link](../README.md) › [Manual](README.md) › Ask Claude

# Ask Claude

A second opinion, at the bottom of the clue panel: Anthropic's Claude reads the same board and gives its own clue,
with a sentence on why.

![The board, with Claude's sample clue at the bottom right](board.png)

In the picture, Claude's card holds the sample's made-up answer: in the sample, Claude isn't asked.

## Before the first time

**Ask Claude** needs your own Anthropic API key. Until one is set, the button is greyed out and the line under
*A second opinion* says *Add your Anthropic API key in Settings to ask Claude.* Make a key at
[console.anthropic.com](https://console.anthropic.com/settings/keys) and save it in [Settings](settings.md).

## Asking

Choose **Clue for** and **Boldness** as for **Find a clue**, then press **Ask Claude**. A bar runs until it answers.
Its card shows:

| | |
|---|---|
| The word and its number | Claude's clue, and how many of your words it's for |
| **For** | the words it's meant for, matched to the board |
| The sentence under it | how the clue links them, and which other word it risks, if any |

The card stays, with the clues found, until the board, the team or the boldness changes, and it comes back with the
board when the program is opened again. On the guessers' side, **Ask Claude** gives Claude's picks for a clue instead:
see [Guessing](guessing.md#ask-claude).

Its clue is checked against the same rules as the program's own (see [How it finds a clue](how-it-works.md)). One
that breaks them is turned down with a message, and asking again gives another.

## What's sent

Only when the button is pressed, to `api.anthropic.com`, with your key:

- which team the clue is for;
- the unguessed words of each colour, and the guessed ones (which a clue may be);
- the boldness, as a sentence: play it safe, balance, or take a risk.

Nothing else: no file, no name, nothing about the PC. Each question costs a fraction of a cent on your key; Anthropic
bills it to your account, under your account's terms. It uses Claude Opus 5.5.

← [Finding a clue](clues.md) · [Contents](README.md) · [Guessing](guessing.md) →

<!-- strongthium-links -->

---

<p align="center"><sub>
<b>Strongthium open-source tools:</b> <a href="https://github.com/strongthium/cd-keeper">CD Keeper</a> · <a href="https://github.com/strongthium/emudhra-security-patch">eMudhra Security Patch</a> · <a href="https://github.com/strongthium/folder-size">Folder Size</a> · <a href="https://github.com/strongthium/health-reminder">Health Reminder</a> · <a href="https://github.com/strongthium/host-dossier">Host Dossier</a> · <a href="https://github.com/strongthium/music-id">Music ID</a> · <a href="https://github.com/strongthium/outbound-watch">Outbound Watch</a> · <a href="https://github.com/strongthium/paste-file">Paste File</a> · <a href="https://github.com/strongthium/raw-convert">RAW Convert</a> · <a href="https://github.com/strongthium/video-dispatch">Video Dispatch</a> · <a href="https://github.com/strongthium/webdav-server">WebDAV Server</a> · <a href="https://github.com/strongthium/which-windows">Which Windows</a> · <b>Word Link</b><br>
<b>More from Strongthium:</b> <a href="https://strongthium.com/linux-server-firewall">Guard</a> · <a href="https://strongthium.com/self-hosted-mail-server">Mail</a> · <a href="https://strongthium.com/self-hosted-live-chat">Chat</a> · <a href="https://strongthium.com/windows-ssh-client">Remote</a> · <a href="https://strongthium.com/twilio-sms-desktop-app">SMS</a> · <a href="https://strongthium.com/time-tracking-invoicing-software">Work</a> · <a href="https://strongthium.com/windows-registry-editor">Registry</a> · <a href="https://strongthium.com/cfml-server">DotCF</a> · <a href="https://strongthium.com/self-hosted-music-server">Music</a> · <a href="https://strongthium.com/video-conferencing-dial-up-modem">Convey</a><br>
<a href="https://strongthium.com">Strongthium Labs</a> · Take back control of your internet.
</sub></p>
