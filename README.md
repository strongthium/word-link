<p align="center">
  <a href="https://strongthium.com" title="Strongthium Labs"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/banner-2200x440.png" alt="Strongthium Labs: Take back control of your internet."></a>
</p>

# word-link

[![Build and release](https://github.com/strongthium/word-link/actions/workflows/release.yml/badge.svg?branch=deploy)](https://github.com/strongthium/word-link/actions/workflows/release.yml)
[![Latest release](https://img.shields.io/github/v/release/strongthium/word-link?label=release)](https://github.com/strongthium/word-link/releases/latest)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)

`word-link` is a Windows clue generator for word-association party games played by two teams, where a clue-giver
gives one word and a number. You type in the board's words by colour: your team's, the other team's, the neutral ones
and the black one that loses the game. It suggests the clue that links the most of your words while staying clear of
everyone else's, above all the black one. It also works the other way, for the guessers: type in the 25 words and the
clue you were given, and the words it points to light up, best first, as you mark what each pick turned out to be. It
works it all out on your PC, from a built-in table of 40,000 English words, and can ask Claude for a second opinion,
on a clue or on a guess, with your own API key. A game is saved as you go, so it comes back as you left it.

It runs on Windows 10 and 11, is one file of about 4 MB with nothing to install, and sends nothing anywhere unless you
press **Ask Claude**, or open About, which asks GitHub for the latest version.

![The board and its clues](docs/board.png)

**[The manual](docs/README.md)** goes through every window, with what each part does and how to use it.

The board in four groups, a word to a chip; whose clue it is and how bold; and the clues, best first, each with its
number, the words it's for and the nearest word it shouldn't lead to.

## A tour

The pictures are of a made-up board (`word-link --sample`).

### The board

Type words into a group's box and press Enter: one at a time, or a whole list pasted at once, with commas, new lines
or spaces between them (two words on their own, such as `ice cream`, are one card). Click a word once it has been
guessed: it's crossed out and no longer counts either way. Its **×** takes it off the board, and **New board** clears
them all for the next game. The board is saved as you go, so a game survives closing the program.

### The clues

**Clue for** picks the team; **Boldness** how close a call it may be:

| | |
|---|---|
| **Careful** | wants a wide gap between your words and every other word, so it links fewer |
| **Normal** | the middle way |
| **Bold** | links more words and accepts a closer call, but still keeps well clear of the black word |

**Find a clue** lists the five best clues. Each says how many words it's for (`ferry 2`), which they are, and the word
of another colour it comes closest to, so you can judge the risk yourself. A clue that comes near the black word says
so in red. A word it doesn't know is left out, and it says which.

![The clues for blue, dark](docs/board-dark.png)

### Ask Claude

**Ask Claude** sends the unguessed words, by colour, and the boldness to Anthropic's Claude, which gives a clue, its
number, the words it's for and a sentence on why. Its clue is checked against the same rules. It needs your own
Anthropic API key, set in **Settings**, and each question costs a fraction of a cent on it.

### Guessing

**Guess**, at the top, turns it round for the players guessing. Type the board's 25 words into the box above the grid,
in the order they lie on the table, and type the clue you were given. The words still in play that fit it are ringed
in amber with their rank, best first, and listed on the right as strong, likely or weak fits; give the clue's number,
and that many are the ones to pick. Click a word once it's picked to mark what it turned out to be: each click makes it
blue, red, white, black, then unpicked again, and right-click chooses straight away. Marked words are out of play.

**Ask Claude**, on this side, sends the words in play, what's been picked and the clue to Claude, and its picks light up
the grid the same way, each with its reason; **Ranked by** switches between Claude's ranking and the word table's. The
grid, the clue and Claude's picks are saved with the game.

![Guessing from the clue music, for 2](docs/guess.png)

## How it finds a clue

The word table holds, for each of 40,000 common English words, 100 numbers that place it among the others: words used
in the same kind of sentences sit close together. They come from [GloVe](https://nlp.stanford.edu/projects/glove/)
(Stanford NLP, trained on Wikipedia and newswire, public domain), cut down to the common words and one byte a number.

For every word it may suggest (about 12,000 dictionary words, with the small joining words and crude words left out),
it measures how close it is to every unguessed word on the board. A clue counts for *n* of your words when the *n* it's
closest to are all closer than any other word, by a margin that's widest for the black word, then the other team's,
then the neutral ones, and wider the more careful you are. More words rank higher; at the same number, the clue with
more room to spare.

A clue is never a word on the board, a form of one (`runs` for RUN, `berries` for BERRY), or a part of one or one it's
part of (`sea` or `horses` for SEAHORSE). That's stricter than most tables play, so the other side has nothing to
object to.

It can't explain itself, and it knows what words are used together rather than what they mean, so some clues are
odd. That's what Ask Claude is for.

## Using it

Download a zip from [Releases](../../releases/latest), or take the `.exe` straight from [`public/`](public), which
always holds the latest build: `word-link.exe`, about 4 MB, for Windows 10 and 11 on x64 PCs. It runs on the
[.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) or a later one installed on the PC, which Microsoft
Update keeps patched. Without it, Windows offers to download it.

The program is small because it draws with what Windows and .NET already have: WPF, with Windows 11's own look (light
or dark, in your accent colour). Most of its size is the word table.

From the command line:

```
word-link --sample          # the made-up board of the pictures; nothing is saved or sent
word-link --theme dark      # light or dark, rather than following Windows
word-link --sample --find   # finds a clue at once (--team blue for blue's)
word-link --sample --guess  # the guessers' side (--clue music --number 2 types a clue in)
word-link --about           # opens About as well (--settings for Settings)
```

## About and updates

**About** says who makes `word-link`, with links to Strongthium, and asks GitHub whether there's a newer version. If
there is, **Update** downloads the release, checks it against the release's `SHA256SUMS`, replaces the program and
starts it again. If the program's folder can't be changed without an administrator, it says so, and **What's new**
leads to the release to download by hand. The checksums come with the release, so they catch a damaged download, not a
tampered release.

GitHub is asked when About is first opened, after that only when it's opened an hour or more after the last answer,
and when **Check again** is pressed. `api.github.com` sees that the question came from your address, and which program
and version asked.

## Your data

The board, the guess grid and the settings are kept in `%LOCALAPPDATA%\Strongthium\word-link\`, as `board.json`,
`guess.json` and `settings.json`, and nowhere else. The API key in `settings.json` is encrypted for your Windows
account (DPAPI), so it can't be read from another account or another PC.

**Find a clue** and **Guess** send nothing: they work on the PC. **Ask Claude** sends the board's unguessed and guessed
words, by colour, and the boldness to `api.anthropic.com` with your key; on the guessers' side, the words in play, the
words picked with their colours, and the clue. Nothing else is sent, and only when you press it. Anthropic handles it
under the terms of your own API account.

## Building

You need Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
.\build.ps1                 # tests, then the program into public\  (or double-click build.cmd)
.\build.ps1 -Bump revision  # the same as a new version: 1.0.0.0 -> 1.0.0.1
```

`build.ps1` runs the tests (`-SkipTests` skips them), publishes the program, and replaces what's in
[`public/`](public) with it, its `SHA256SUMS` and the `VERSION` it was built as.

The version is in [`VERSION`](VERSION), `major.minor.patch.revision`, and every build reads it.
`-Bump major|minor|patch|revision` or `-Version 2.0.0.0` builds a new one, and `VERSION` is changed once that build
has succeeded, so the version in the repository is always the one in `public/`.

For working on it:

```
dotnet build
dotnet test
dotnet run --project src/WordLink -- --sample
```

The word table, `src/WordLink.Core/Data/words.bin`, is in the repository, so nothing needs downloading to build. To
make it again, download `glove.6B.zip` from [GloVe](https://nlp.stanford.edu/projects/glove/) (822 MB) and:

```
dotnet run --project tools/BuildWordData -c Release -- build path\to\glove.6B.zip
dotnet run --project tools/BuildWordData -c Release -- try           # the sample board's clues, at each boldness
dotnet run --project tools/BuildWordData -c Release -- sim ocean sea # how alike two words are
```

It keeps the 40,000 most common words of plain letters, takes away what makes common words look close to everything
(their average, and the three directions they vary most), and marks the 15,000 most common as clues, less the stop
words, the blocked words (both lists are beside it) and what Windows' own en-US spell checker turns down.

| Folder | What's in it |
|---|---|
| [`src/WordLink.Core`](src/WordLink.Core) | the word table and the clue finder, the clue rules, the board and where it's saved, asking Claude, the update check |
| [`src/WordLink`](src/WordLink) | the window (WPF, with its Fluent theme): the board, the clues, Settings and About |
| [`tests/WordLink.Tests`](tests/WordLink.Tests) | tests of the core: the clue rules, the finder on small made-up tables and on the real one, the saved board, Claude's answers read without the network, the update check |
| [`tools/BuildWordData`](tools/BuildWordData) | makes the word table from GloVe; not part of the program |
| [`public`](public) | the latest build, made by `build.ps1` |
| [`build.ps1`](build.ps1), [`build.cmd`](build.cmd), [`VERSION`](VERSION) | the builder, and the version it builds |

`master` holds the source. A push to `deploy` (a merge into it counts) runs
[`.github/workflows/release.yml`](.github/workflows/release.yml), which:

1. runs the tests on Windows;
2. builds the x64 program, one `.exe`;
3. publishes release `v<VERSION>` with its zip and `SHA256SUMS`. A version is released once: to release
   again, raise it first (`build.ps1 -Bump revision`).

## Strongthium open-source tools

The other free, MIT-licensed tools from Strongthium Labs, each built by GitHub Actions from its source at [github.com/strongthium](https://github.com/strongthium):

<table>
  <tr>
    <td width="64" align="center" valign="top">
      <a href="https://github.com/strongthium/cd-keeper"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/cd.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/cd.svg" width="48" height="48" alt="Strongthium CD Keeper icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://github.com/strongthium/cd-keeper"><b>Strongthium CD Keeper</b></a><br>
      <sub><b>CD ripper for Windows.</b> Audio CDs backed up to FLAC one after another, checked against CTDB and tagged from your own Music ID.</sub>
    </td>
    <td width="64" align="center" valign="top">
      <a href="https://github.com/strongthium/emudhra-security-patch"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/certificate.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/certificate.svg" width="48" height="48" alt="Strongthium eMudhra Security Patch icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://github.com/strongthium/emudhra-security-patch"><b>Strongthium eMudhra Security Patch</b></a><br>
      <sub><b>Certificate trust-store patch for Windows and Linux.</b> Finds eMudhra's G3B and G3C intermediate CAs, and the roots above them, and distrusts them.</sub>
    </td>
  </tr>
  <tr>
    <td width="64" align="center" valign="top">
      <a href="https://github.com/strongthium/folder-size"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/treemap.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/treemap.svg" width="48" height="48" alt="Strongthium Folder Size icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://github.com/strongthium/folder-size"><b>Strongthium Folder Size</b></a><br>
      <sub><b>Fast disk space analyzer for Windows.</b> Every folder added up, largest first, as a tree, a treemap, the largest files and the space by type.</sub>
    </td>
    <td width="64" align="center" valign="top">
      <a href="https://github.com/strongthium/health-reminder"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/pill.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/pill.svg" width="48" height="48" alt="Strongthium Health Reminder icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://github.com/strongthium/health-reminder"><b>Strongthium Health Reminder</b></a><br>
      <sub><b>Medication reminder, pill identifier and meal planner for Windows.</b> Insistent reminders of pills, meals and water, with a picture of the very pill to take.</sub>
    </td>
  </tr>
  <tr>
    <td width="64" align="center" valign="top">
      <a href="https://github.com/strongthium/host-dossier"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/dossier.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/dossier.svg" width="48" height="48" alt="Strongthium Host Dossier icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://github.com/strongthium/host-dossier"><b>Strongthium Host Dossier</b></a><br>
      <sub><b>Domain and IP lookup tool for Windows and Linux.</b> WHOIS, DNS, TLS, open ports and every mail record of a domain or an address, in one report.</sub>
    </td>
    <td width="64" align="center" valign="top">
      <a href="https://github.com/strongthium/music-id"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/music.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/music.svg" width="48" height="48" alt="Strongthium Music ID icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://github.com/strongthium/music-id"><b>Strongthium Music ID</b></a><br>
      <sub><b>Song identification server for Linux and Windows.</b> A song found by its fingerprint or its names, from MusicBrainz and AcoustID data kept on your own machine.</sub>
    </td>
  </tr>
  <tr>
    <td width="64" align="center" valign="top">
      <a href="https://github.com/strongthium/outbound-watch"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/outbound.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/outbound.svg" width="48" height="48" alt="Strongthium Outbound Watch icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://github.com/strongthium/outbound-watch"><b>Strongthium Outbound Watch</b></a><br>
      <sub><b>Outbound connection monitor for Windows.</b> Where every program on your PC connects to, live and as history, and a warning when one goes somewhere new.</sub>
    </td>
    <td width="64" align="center" valign="top">
      <a href="https://github.com/strongthium/paste-file"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/clipboard.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/clipboard.svg" width="48" height="48" alt="Strongthium Paste File icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://github.com/strongthium/paste-file"><b>Strongthium Paste File</b></a><br>
      <sub><b>Paste clipboard content as files, for Windows.</b> A copied picture, Excel cells or text, pasted or dragged into a folder as a new file, ready to be named.</sub>
    </td>
  </tr>
  <tr>
    <td width="64" align="center" valign="top">
      <a href="https://github.com/strongthium/raw-convert"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/camera.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/camera.svg" width="48" height="48" alt="Strongthium RAW Convert icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://github.com/strongthium/raw-convert"><b>Strongthium RAW Convert</b></a><br>
      <sub><b>Batch CR2 to PNG and TIFF converter for Windows.</b> Folders of Canon RAW photos made lossless PNG or TIFF at full size, with the date, camera and GPS kept.</sub>
    </td>
    <td width="64" align="center" valign="top">
      <a href="https://github.com/strongthium/video-dispatch"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/video.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/video.svg" width="48" height="48" alt="Strongthium Video Dispatch icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://github.com/strongthium/video-dispatch"><b>Strongthium Video Dispatch</b></a><br>
      <sub><b>TikTok and YouTube uploader and video editor for Windows.</b> One video queued to TikTok, YouTube and Shorts, cut and trimmed with Windows' own tools.</sub>
    </td>
  </tr>
  <tr>
    <td width="64" align="center" valign="top">
      <a href="https://github.com/strongthium/webdav-server"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/webdav.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/webdav.svg" width="48" height="48" alt="Strongthium WebDAV Server icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://github.com/strongthium/webdav-server"><b>Strongthium WebDAV Server</b></a><br>
      <sub><b>Self-hosted WebDAV server for Linux and Windows.</b> Files by user or by path, Nextcloud-compatible, with bans and IP, ASN and country whitelists.</sub>
    </td>
    <td width="64" align="center" valign="top">
      <a href="https://github.com/strongthium/which-windows"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/usb.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/usb.svg" width="48" height="48" alt="Strongthium Which Windows icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://github.com/strongthium/which-windows"><b>Strongthium Which Windows</b></a><br>
      <sub><b>Windows installer USB and ISO version checker, for Windows.</b> Which Windows a setup USB drive or ISO installs: every edition, with its version, build and date.</sub>
    </td>
  </tr>
</table>

## More from Strongthium

Strongthium Labs also makes software for running your own servers and Windows PCs, for talking to your customers, for billing your hours, and for playing the music you own, at [strongthium.com](https://strongthium.com):

<table>
  <tr>
    <td width="64" align="center" valign="top">
      <a href="https://strongthium.com/linux-server-firewall"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/guard.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/guard.svg" width="48" height="48" alt="Strongthium Guard icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://strongthium.com/linux-server-firewall"><b>Strongthium Guard</b></a><br>
      <sub><b>Linux server firewall.</b> Locks down your Linux servers, reads their logs and shuts out whoever attacks them, within seconds.</sub>
    </td>
    <td width="64" align="center" valign="top">
      <a href="https://strongthium.com/self-hosted-mail-server"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/mail.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/mail.svg" width="48" height="48" alt="Strongthium Mail icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://strongthium.com/self-hosted-mail-server"><b>Strongthium Mail</b></a><br>
      <sub><b>Self-hosted mail server for Linux and Windows.</b> Receives, checks and sends your mail, and tells you exactly why it refused what it refused.</sub>
    </td>
  </tr>
  <tr>
    <td width="64" align="center" valign="top">
      <a href="https://strongthium.com/self-hosted-live-chat"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/chat.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/chat.svg" width="48" height="48" alt="Strongthium Chat icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://strongthium.com/self-hosted-live-chat"><b>Strongthium Chat</b></a><br>
      <sub><b>Self-hosted live chat for Linux and Windows.</b> A chat on your websites and text messages in one inbox, answered from Windows or a browser.</sub>
    </td>
    <td width="64" align="center" valign="top">
      <a href="https://strongthium.com/windows-ssh-client"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/remote.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/remote.svg" width="48" height="48" alt="Strongthium Remote icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://strongthium.com/windows-ssh-client"><b>Strongthium Remote</b></a><br>
      <sub><b>Windows SSH client.</b> SSH terminal, file manager, editor, server task manager, database client and remote desktop in tabs, in one program.</sub>
    </td>
  </tr>
  <tr>
    <td width="64" align="center" valign="top">
      <a href="https://strongthium.com/twilio-sms-desktop-app"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/sms.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/sms.svg" width="48" height="48" alt="Strongthium SMS icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://strongthium.com/twilio-sms-desktop-app"><b>Strongthium SMS</b></a><br>
      <sub><b>Twilio text messages for Windows.</b> Sends and receives your own Twilio account's texts from Windows, and blocks senders by number or by country.</sub>
    </td>
    <td width="64" align="center" valign="top">
      <a href="https://strongthium.com/time-tracking-invoicing-software"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/work.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/work.svg" width="48" height="48" alt="Strongthium Work icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://strongthium.com/time-tracking-invoicing-software"><b>Strongthium Work</b></a><br>
      <sub><b>Time tracking and invoicing for Windows.</b> Logs the hours you work for each client, and turns them into invoices e-mailed as PDF, alone or with a team.</sub>
    </td>
  </tr>
  <tr>
    <td width="64" align="center" valign="top">
      <a href="https://strongthium.com/windows-registry-editor"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/registry.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/registry.svg" width="48" height="48" alt="Strongthium Registry icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://strongthium.com/windows-registry-editor"><b>Strongthium Registry</b></a><br>
      <sub><b>Windows registry editor.</b> Shows what each key and value means, finds any key in seconds, and backs up every change before it's made.</sub>
    </td>
    <td width="64" align="center" valign="top">
      <a href="https://strongthium.com/cfml-server"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/dotcf.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/dotcf.svg" width="48" height="48" alt="Strongthium DotCF icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://strongthium.com/cfml-server"><b>Strongthium DotCF</b></a><br>
      <sub><b>CFML server for Windows and Linux.</b> Runs applications written for Adobe ColdFusion and Lucee on .NET, web server and all, in one program.</sub>
    </td>
  </tr>
  <tr>
    <td width="64" align="center" valign="top">
      <a href="https://strongthium.com/self-hosted-music-server"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/music-server.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/music-server.svg" width="48" height="48" alt="Strongthium Music icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://strongthium.com/self-hosted-music-server"><b>Strongthium Music</b></a><br>
      <sub><b>Self-hosted music server for Windows and Linux.</b> Streams the songs you own to any browser, with karaoke, radios, podcasts and a studio to make your own.</sub>
    </td>
    <td width="64" align="center" valign="top">
      <a href="https://strongthium.com/video-conferencing-dial-up-modem"><picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/dark/convey.svg"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/icons/light/convey.svg" width="48" height="48" alt="Strongthium Convey icon"></picture></a>
    </td>
    <td valign="top">
      <a href="https://strongthium.com/video-conferencing-dial-up-modem"><b>Strongthium Convey</b></a><br>
      <sub><b>Video conferencing for Windows.</b> Video, sound and text chat between Windows PCs, over the Internet, a dial-up modem or a cable.</sub>
    </td>
  </tr>
</table>

## License

MIT, see [LICENSE](LICENSE). The word table is made from GloVe (Jeffrey Pennington, Richard Socher and Christopher D.
Manning, Stanford University), which is in the public domain under the
[Open Data Commons Public Domain Dedication and License](https://opendatacommons.org/licenses/pddl/1-0/).
