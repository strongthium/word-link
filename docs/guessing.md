<p align="center">
  <a href="https://strongthium.com" title="Strongthium Labs"><img src="https://raw.githubusercontent.com/strongthium/.github/main/profile/banner-2200x440.png" alt="Strongthium Labs: Take back control of your internet."></a>
</p>

[word-link](../README.md) › [Manual](README.md) › Guessing

# Guessing

The other side of the game, for the players guessing from a clue. **Guess**, at the top of the main window, swaps the
board and the clue finder for the 25 words in a 5 by 5 grid and a box for the clue you were given. The words the clue
points to light up, best first. **Give a clue** goes back.

![Guessing from the clue music, for 2](guess.png)

## The words

Click the box above the grid (*Add the board's words: type or paste them, then Enter*), type, and press **Enter**. The
words fill the grid in order, left to right and top to bottom, so type them as they lie on the table and the grid
matches it. The box takes words as the board's boxes do:

| You type | It adds |
|---|---|
| `ocean` | OCEAN, in the next empty tile |
| `ocean, piano, rocket` | three words: commas, semicolons, tabs and new lines all separate words |
| `ocean piano rocket` | three words: three or more words with only spaces between them are taken one by one |
| `ice cream` | one word, ICE CREAM: two words on their own are one card |

Beside the box it says how many are in (`18 of 25 words`). A word already in the grid isn't added again, and once all
25 are in, more are left out, and it says how many.

To change a word, right-click it and choose **Take the word off**: the tile empties, and the next word typed goes
there. Clicking an empty tile goes to the box.

## Marking what was picked

Click a word once it has been picked and turned over. Each click makes it the next of these:

| Clicks | The tile |
|---|---|
| one | blue |
| two | red |
| three | white: a neutral word |
| four | black |
| five | not picked yet, again |

Right-click it to choose one straight away. A marked word takes that card's colour and is out of play: the clue isn't
matched against it.

## The clue

Type the clue into **The clue**. The words still in play are matched against it as you type.

**Number** is how many words the clue was given for:

| | |
|---|---|
| **Any** | the strong and likely fits are ringed in amber; a weak one is only tinted |
| **1** to **9** | that many of the best fits are ringed, in order: the ones to pick. Any other good fit is tinted, for a guess beyond the number |

Each lit word has its rank in its corner, 1 for the best fit. On the right they're listed best first, each with a bar
for how well it fits and a word for it:

| | |
|---|---|
| **Strong** | a link most players would see |
| **Likely** | a fair link |
| **Weak** | a stretch |
| **Long shot** | it barely fits: listed only when the number reaches it, or nothing fits better |

The line above the list says which to pick (*Pick ORCHESTRA, PIANO.*). While a clue is in, the words that don't fit
fade, and so do the ones already marked, a little less. Under the list, it says how many words don't fit at all.

![Guessing in dark, from sweet with no number](guess-dark.png)

## How it decides

It uses the same word table as the clue finder (see [How it finds a clue](how-it-works.md)): each word still in play
is scored by how alike it and the clue are, from 1 for the same word down to 0 for unrelated ones. From 0.40 a fit is
strong, from 0.28 likely, and from 0.20 weak.

It knows words, not the game. It doesn't know which team you're on, or where the other team's words or the black word
are, so the top of the list is the place to start thinking, not an order to follow.

A word it doesn't know is left out, and it says which. A clue that's one of the words on the board isn't a fair clue,
so that word is left out, and it says so.

## Ask Claude

**Ask Claude**, at the bottom of the clue's panel, asks Claude which words the clue points to, as a strong player would
think it through: what the clue-giver meant, and why they chose this word rather than another. It sends the words still
in play, the words already picked with what each turned out to be, and the clue with its number, to Anthropic's Claude
with your own API key (set in [Settings](settings.md)), and nothing else. Each question costs a fraction of a cent on
the key. A bar runs until it answers.

Its picks then light up the grid just as the word table's do: ringed in amber with their rank, best first. With a
number, its first that many are ringed and any more it suggests are tinted; with no number, all of them are ringed. The
list shows each with Claude's reason, and under the list, its advice on how far to go.

![Claude's picks for sweet, for 2, in the sample](guess-claude.png)

**Ranked by** appears above the list once Claude has answered, to switch the grid between the word table's ranking
(**Built in**) and Claude's. Claude's picks stay while you mark words: one that's been marked fades in the list and says
what it turned out to be (*Picked: blue*). Changing the clue, its number or the words drops them; ask again.

The button is greyed out until there's a key, a clue and a word still in play. Claude only picks words still on the
board: any other word in its answer is left out. In the sample, Claude isn't asked, and the made-up answer says so.

## New board

**New board**, at the top right, empties the grid for the next game, after asking. It works on the side that's open:
the clue-giver's board and the guess grid keep their own words.

## Saved as you go

The grid and its marks, the clue and its number, and Claude's picks are saved at every change (see
[Your data](your-data.md)), and so is which side was open, so closing the program and opening it again brings the game
back as it was left. The sample (`--sample --guess`) saves nothing.

← [Ask Claude](ask-claude.md) · [Contents](README.md) · [How it finds a clue](how-it-works.md) →

<!-- strongthium-links -->

---

<p align="center"><sub>
<b>Strongthium open-source tools:</b> <a href="https://github.com/strongthium/cd-keeper">CD Keeper</a> · <a href="https://github.com/strongthium/emudhra-security-patch">eMudhra Security Patch</a> · <a href="https://github.com/strongthium/folder-size">Folder Size</a> · <a href="https://github.com/strongthium/health-reminder">Health Reminder</a> · <a href="https://github.com/strongthium/host-dossier">Host Dossier</a> · <a href="https://github.com/strongthium/music-id">Music ID</a> · <a href="https://github.com/strongthium/outbound-watch">Outbound Watch</a> · <a href="https://github.com/strongthium/paste-file">Paste File</a> · <a href="https://github.com/strongthium/raw-convert">RAW Convert</a> · <a href="https://github.com/strongthium/video-dispatch">Video Dispatch</a> · <a href="https://github.com/strongthium/webdav-server">WebDAV Server</a> · <a href="https://github.com/strongthium/which-windows">Which Windows</a> · <b>Word Link</b><br>
<b>More from Strongthium:</b> <a href="https://strongthium.com/linux-server-firewall">Guard</a> · <a href="https://strongthium.com/self-hosted-mail-server">Mail</a> · <a href="https://strongthium.com/self-hosted-live-chat">Chat</a> · <a href="https://strongthium.com/windows-ssh-client">Remote</a> · <a href="https://strongthium.com/twilio-sms-desktop-app">SMS</a> · <a href="https://strongthium.com/time-tracking-invoicing-software">Work</a> · <a href="https://strongthium.com/windows-registry-editor">Registry</a> · <a href="https://strongthium.com/cfml-server">DotCF</a> · <a href="https://strongthium.com/self-hosted-music-server">Music</a> · <a href="https://strongthium.com/video-conferencing-dial-up-modem">Convey</a><br>
<a href="https://strongthium.com">Strongthium Labs</a> · Take back control of your internet.
</sub></p>
