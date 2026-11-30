# Changelog

## 1.1.2 (29 Nov 2026)

Quest fixes, tested on a Quest 2 with the community Quest build. Quest players need this update. PC players and servers can update too, but nothing changes for them.

- Green and purple wyrms were invisible on Quest (and could still attack). The Quest game loads the crystal wyrm later than the PC game, so the mod never made its green and purple copies there. It now keeps trying until it can.
- Green and purple crystal leather now glows on Quest. A Unity function the mod used was missing from the Quest game, which stopped the leather from getting its crystal look.
- If the Quest game ever puts a green or purple wyrm's blue look back, the mod colors it again.

## 1.1.1 (24 Nov 2026)

- Fixed crafting with crystal leather. Placing it on a crafting station could make it look like it disappeared on PC, and on Quest it stopped the craft. Players need this update; the server should have it too.

## 1.1.0 (23 Nov 2026)

- Quest support: players on the standalone Quest version can install `CrystalLeather.Quest.dll` and see the green and purple wyrms and the glowing leather like PC players. The server still runs the normal `CrystalLeather.dll`.
- Crystal wyrms now drop leather as often as normal wyrms (a 1 in 4 chance per kill). The base game gave them a second roll.

## 1.0.0 (22 Nov 2026)

First public release.

- Crystal wyrms drop glowing Crystal Leather in their own color (blue, green or purple). The more of it an item has, the brighter it glows.
- Green crystal wyrms from level 50 and purple ones from level 100, getting more common the deeper you go. Both are bigger and tougher, with their own behavior and colored spit.
- Every wyrm in the mines gets more health, damage and attack speed the deeper it is, up to level 150.
- Server console commands: `wyrmvar list`, `odds`, `spawn`, `clear` and `verbose`.
