<p align="center">
  <a href="https://strongthium.com" title="Strongthium Labs"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/banner-2200x440.png" alt="Strongthium Labs: Take back control of your internet."></a>
</p>

[word-link](../README.md) › [Manual](README.md) › How it finds a clue

# How it finds a clue

What **Find a clue** does, on the PC, in well under a second.

## The word table

Inside the program is a table of 40,000 common English words. Each has 100 numbers that place it among the others:
words used in the same kind of sentences sit close together, so *ocean* is near *sea* and far from *piano*. How
alike two words are is how closely their numbers point the same way, from about −0.2 (nothing in common) to 1 (the
same).

The numbers come from [GloVe](https://nlp.stanford.edu/projects/glove/), made at Stanford University from Wikipedia
and newswire, and in the public domain. To fit them in 4 MB, only the 40,000 most common words of plain
letters are kept, each number in one byte. Before that, what makes common words look close to everything is taken
away, which makes the links between less common words clearer.

About 12,000 of the most common words may be suggested as clues: dictionary words only (no names of places or people),
less the small joining words (*the*, *which*) and crude words. All 40,000 are known as board words.

## Choosing a clue

For every word it may suggest, it measures how alike it is to each unguessed word on the board, and:

1. sorts your team's words from the closest to the furthest;
2. counts how many of them, from the closest, are each closer to the clue than every other word on the board is, by a
   margin, and at least somewhat alike (four at most);
3. keeps the clue, for that many words, if it follows the rules below.

The margin is widest for the black word, then for the other team's words, then for the neutral ones, and all three
are wider at **Careful** and narrower at **Bold**:

| | Neutral | Other team | Black | Least likeness |
|---|---|---|---|---|
| **Careful** | 0.08 | 0.12 | 0.22 | 0.40 |
| **Normal** | 0.04 | 0.07 | 0.15 | 0.33 |
| **Bold** | 0 | 0.03 | 0.10 | 0.28 |

Clues for more words come first. Among clues for as many words, the one with more room to spare between its weakest
link and the nearest danger comes first, then the one whose links are strongest. A clue is marked *Not far from the
black word* when the black word is within 0.12 of its weakest link.

## The rules a clue follows

A clue is one word, and never:

| | For example |
|---|---|
| a word on the board | `ocean` for OCEAN |
| a form of one | `runs` for RUN, `berries` for BERRY, `pianos` for PIANO |
| the start or end of one, or one that starts or ends with it, of three letters or more | `sea` or `horses` for SEAHORSE, `cream` for ICE CREAM |

That's stricter than most tables play, so that the other side never has anything to object to. Guessed words don't
count: a clue may be one of them.

## What it can't do

It knows which words turn up together, not what they mean. So some clues are odd (a word from news reports, such as
*constructed*), some links are ones people wouldn't make, and it can't say why it chose a clue. It doesn't know words
outside its table, and it doesn't know names or phrases as clues. [Ask Claude](ask-claude.md) is there for all of
that.

← [Guessing](guessing.md) · [Contents](README.md) · [Settings](settings.md) →

<!-- strongthium-links -->

---

<p align="center"><sub>
<b>Strongthium open-source tools:</b> <a href="https://github.com/strongthium/cd-keeper">CD Keeper</a> · <a href="https://github.com/strongthium/emudhra-security-patch">eMudhra Security Patch</a> · <a href="https://github.com/strongthium/folder-size">Folder Size</a> · <a href="https://github.com/strongthium/health-reminder">Health Reminder</a> · <a href="https://github.com/strongthium/host-dossier">Host Dossier</a> · <a href="https://github.com/strongthium/music-id">Music ID</a> · <a href="https://github.com/strongthium/outbound-watch">Outbound Watch</a> · <a href="https://github.com/strongthium/paste-file">Paste File</a> · <a href="https://github.com/strongthium/raw-convert">RAW Convert</a> · <a href="https://github.com/strongthium/video-dispatch">Video Dispatch</a> · <a href="https://github.com/strongthium/webdav-server">WebDAV Server</a> · <a href="https://github.com/strongthium/which-windows">Which Windows</a> · <b>Word Link</b><br>
<b>More from Strongthium:</b> <a href="https://strongthium.com/linux-server-firewall">Guard</a> · <a href="https://strongthium.com/self-hosted-mail-server">Mail</a> · <a href="https://strongthium.com/self-hosted-live-chat">Chat</a> · <a href="https://strongthium.com/windows-ssh-client">Remote</a> · <a href="https://strongthium.com/twilio-sms-desktop-app">SMS</a> · <a href="https://strongthium.com/time-tracking-invoicing-software">Work</a> · <a href="https://strongthium.com/windows-registry-editor">Registry</a> · <a href="https://strongthium.com/cfml-server">DotCF</a> · <a href="https://strongthium.com/self-hosted-music-server">Music</a> · <a href="https://strongthium.com/video-conferencing-dial-up-modem">Convey</a><br>
<a href="https://strongthium.com">Strongthium Labs</a> · Take back control of your internet.
</sub></p>
