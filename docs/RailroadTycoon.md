# Sid Meier's Railroad Tycoon — Clue Book & Strategy Guide

*MicroProse Software, 1990 (original design: Sid Meier with Bruce C. Shelley) · Covers: the original IBM PC DOS release, `GAME.EXE` v455.00, under DOSBox. Not* Railroad Tycoon Deluxe *(1993) and not the later sequels.*

> **Spoiler levels.** Railroad Tycoon has no story to spoil. Section 5 is a campaign guide with opening and build-order advice; section 9 covers cheats and exploits.

## Contents

1. [The game at a glance](#1-the-game-at-a-glance)
2. [Getting started](#2-getting-started)
3. [Controls](#3-controls)
4. [How the game works](#4-how-the-game-works)
5. [Campaign & scenario guide](#5-campaign--scenario-guide)
6. [Maps](#6-maps)
7. [Reference](#7-reference)
8. [Tips & strategy](#8-tips--strategy)
9. [Cheats & exploits (no trainer needed)](#9-cheats--exploits-no-trainer-needed)
10. [Sources](#10-sources)

---

## 1. The game at a glance

You are the president of a new railroad with **$1,000,000** of borrowed and invested capital and an
empty map. You lay track, build stations, buy locomotives and cars, route trains, and haul passengers,
mail and freight between cities and industries. Up to three rival railroads, run in the style of
historical tycoons (Vanderbilt, Hill, Gould, J. P. Morgan and their European equivalents), compete
for the same cities, start rate wars and raid your stock.

**How the game ends** (manual):

1. Irate stockholders throw you out of office (immediate end).
2. A rival buys control of your railroad (immediate end).
3. The time limit runs out.
4. You retire, at any time, from the Action menu.

**How you are rated.** Your retirement bonus and "tycoon ranking" come from the value of your railroad,
the number of years you served, your **difficulty factor**, how many rival railroads you control, and
whether you were thrown out. The result is a post-retirement job ranging from **Hobo** (worst) to
**President of the United States** (best); the manual also mentions snake-oil salesman and circus
impresario. On the **England** map the top job is **Prime Minister** instead (TASVideos' England run
retires as Prime Minister; a game-database summary says President or Prime Minister "depending on which
continent"). The full ladder of intermediate jobs could not be sourced; the only middle rung found is
**Mayor**, which an Amiga-version reviewer says was the best he ever reached. Job offers arrive during play as
a hint to how you are doing. The top five games are kept in the **Railroader's Hall of Fame**.

**Game length.** The manual (p. 16) says 40/60/80/100 years by difficulty, but the IBM Technical
Supplement's "Manual Correction" overrides it: **you may play up to 100 years at any level**, and you
cannot raise the difficulty once a game has started. The number of years you served is one of the
rating factors; the manual does not say how it is weighted.

**Version notes.** The trainer in this repo targets `GAME.EXE` v455.00 (197,182 bytes,
EXEPACK-compressed). DOSDays lists 455.00, 455.01 and 455.02 as original releases; a later 455.03 patch
is mentioned on Usenet. *Railroad Tycoon Deluxe* (1993) adds new maps, cargo and rules and is a
different game for the purposes of this guide.

**Copy protection.** After the map is generated you must identify a pictured locomotive from a list
("RR President's Aptitude Test"). Get it wrong and "your future as a railroad president will be
severely handicapped" (an old FAQ says you are limited to two trains). The answer key is the locomotive
roster in §7.6.

**Running it today.** Install the files to a folder, mount it in DOSBox and run `RAILS` (the installer's
batch file) or `GAME`. The game supports mouse and keyboard (no joystick). Saved games are pairs of
ordinary DOS files, `RR0.SVE`/`RR0.MAP` to `RR3.SVE`/`RR3.MAP`.

---

## 2. Getting started

### 2.1 Pre-game options

| Step | Choices |
|---|---|
| Game | Start New RR · Load Saved RR · Load Tutorial |
| World | Eastern USA (1830) · Western USA (1866) · England (1828) · Europe (1900) |
| Difficulty | Investor · Financier · Mogul · Tycoon — affects revenue per delivery and your rating |
| Reality levels | Three toggles (below) |
| Aptitude test | Identify the locomotive (copy protection) |

**Reality levels** (each can be easy or hard, and can be changed later from the Action menu):

| Easy | Hard | What the hard setting does |
|---|---|---|
| No Collision Operation | Dispatcher Operation | Block signals control trains and collisions become possible. In No Collision mode the lower-class train pulls into a siding and waits. |
| Friendly Competition | Cut-Throat Competition | Rivals buy your stock, try to take you over and start rate wars at your stations. |
| Basic Economy | Complex Economy | Each station demands only what its local industries and population need, instead of every station in a moderate city demanding everything. |

**Difficulty factor.** Shown while you set reality levels: 25% to 100%. Each difficulty level has a base
value and each hard reality level adds to it; the easy reality settings add 0%, and 100% means Tycoon
with all three hard options. The factor multiplies your retirement rating. The manual does not publish
the individual values, and a targeted web search (December 2026) found no source that does; read them
off the set-up screen as you toggle the options.

### 2.2 Recommended first game

The manual's Player's Notes recommend:

- All three reality levels on the **easy** settings. Add Complex Economy first, then Dispatcher
  Operation, then Cut-Throat Competition as you learn.
- Start **between two areas with one or more cities each, about 20 squares apart or less**: they will
  generate passenger traffic that earns well immediately. Then extend the main line to more cities and
  run branches to industries and resources.
- A **harbor** on your line is valuable: harbors demand some cargo in every world and supply cargo in
  some.

You can also load the **tutorial railroad** (the Charlottesville & Richmond RR in the Eastern USA) to
see a working coal → steel → goods train.

### 2.3 Your starting position

- Cash: **$1,000,000** — a $500,000 bond at 4% plus $500,000 from selling 100,000 shares at $5.
- Your **first station comes with a free engine shop** (its cost is still deducted).
- Each new game generates a new map from the region's base geography, so city sizes and industries
  differ every time (New York may be a village).

### 2.4 The first hour

1. **Freeze time** (Game menu → speed → Frozen) while you survey and build.
2. Zoom to the Detail Display (F4), survey (F10) the route, and lay a line between two good cities.
3. Build stations big enough to cover each city (a Station or Terminal in a large city).
4. Buy a train (F7): a light locomotive with **mail and passenger cars** (three cars or fewer keeps an
   early engine fast).
5. Set the route, unfreeze, and watch the arrival messages for revenue.
6. Add a second train, then extend the line toward the next city or a resource cluster (coal + steel
   mill is the classic first freight chain).

---

## 3. Controls

From the IBM Technical Supplement.

### 3.1 General

| Function | Keyboard | Mouse |
|---|---|---|
| Selector 1 (select / confirm) | Enter | Left button |
| Selector 2 (cancel / centre map) | — | Right button |
| Open a menu | First letter of the menu name | Click the menu |
| Highlight a menu option | Letter key of the option (repeat to cycle) | — |
| Move cursor / Construction Box | Numeric keypad | — |
| Exit a menu without choosing | Esc | Right button |

### 3.2 Track construction

| Direction | Keys |
|---|---|
| North / NE / E / SE | Shift + keypad 8 / 9 / 6 / 3 |
| South / SW / W / NW | Shift + keypad 2 / 1 / 4 / 7 |

The same keys demolish when the Build menu is set to "Remove Track" (the Construction Box changes
colour).

### 3.3 Shortcut keys

| Key | Action |
|---|---|
| F1 | Regional display (whole map) |
| F2 | Area display (schematic of your railroad), centred on cursor |
| F3 | Local display, centred on cursor |
| F4 | Detail display (all construction happens here), centred on cursor |
| F5 | Income statement |
| F6 | Train income report |
| F7 | Build a new train (needs an engine shop) |
| F8 | Build a station (Construction Box on the spot) |
| F9 | Call the broker (not while time is frozen) |
| F10 | Survey elevations (Detail display only) |
| Shift+D / Shift+S | Double-track / single-track the section under the box |
| I (or Shift+?) | Get information about the icon in the box |
| S | Override the signal in the box |
| C | Centre the map on the cursor or pointer |
| Alt+Q | Quit the game |
| Esc | Leave a menu without choosing |

**Keyboard-only interface:** Tab switches the cursor between the map and the Train Roster; Enter opens
the Train Report of the train marked in the roster; **H** pauses (holds) that train.

**Train Report:** P goes to the priority row; 1–4 highlight scheduled stops 1–4; Shift+S opens the
route map; keypad 1–9 (not 5) move the highlight on the route map; Enter selects; Esc leaves without
changes.

**Sound cues:** a whistle means a train passed through a station without stopping; a clink of coins is
sounded for each $25,000 of revenue earned.

### 3.4 Menus

| Menu | Contents |
|---|---|
| Game | Game speed (Frozen, Slow, Moderate, Fast, Turbo), train messages, news reports, repeat message, save game |
| Display | Regional / Area / Local / Detail, Options (Shipping Reports, Resource Map), Find City |
| Reports | Balance Sheet, Income Statement, Train Income, Stocks, Accomplishments, Efficiency, History |
| Build | New Train, Build Station, Build Industry, Remove/Build Track, Improve Station, Upgrade Bridge |
| Action | Call Broker, Survey, Name RR, Reality Levels, Retire |

**Turbo** speed also stops the game pausing for messages and end-of-period reports. **Retire** shows the
bonus and job you would get if you retired now, and lets you go back to the game.

---

## 4. How the game works

### 4.1 Track, bridges and tunnels

- Track is built one section at a time on the Detail display, from the centre of one square to the next.
  After your first section, new track must branch off existing track.
- From a straight section you can turn 45° or 90°. Switches split off at 45° only, and either the switch
  or the original must be straight; no "Y" junctions. You cannot cross your own or a rival's track.
- Grades of 1.5% or more trigger a warning; trains slow on any upgrade and on tight curves. Survey first.
- **Bridges** cross one river square in a straight line:

| Bridge | Cost | Notes |
|---|---:|---|
| Wooden trestle | $50,000 | Very prone to washouts; cannot be double-tracked |
| Steel girder | $200,000 | Much harder to wash out; needs the technology |
| Stone masonry | $400,000 | Almost impervious to floods |

  A train on, or unable to stop before, a washed-out bridge is destroyed. Washouts repair themselves
  after a while.
- **Ferries** cross estuaries, lakes or the sea one square at a time; they are slow, cannot be
  double-tracked and cannot be damaged.
- **Tunnels** are offered when a straight section would be too steep. They are level and cannot be
  double-tracked.
- **Double track** doubles the number of trains that can safely use a section. 90° curves, tunnels and
  wooden trestles cannot be doubled; stations and signal towers are double-tracked automatically.
- Unused track still costs maintenance.

### 4.2 Stations

| Type | Cost | Economic radius | Area served |
|---|---:|---:|---|
| Signal tower | $25,000 | — | — (splits blocks) |
| Depot | $50,000 | 1 | 3 × 3 |
| Station | $100,000 | 2 | 5 × 5 |
| Terminal | $200,000 | 3 | 7 × 7 |

- Stations are the only places trains load and unload; laying track into a town does nothing by itself.
- Everything in the radius adds supply and demand. A single village has little effect; several together
  do.
- Station radii **may not overlap** your own stations, and you **cannot build within 5 squares of a
  rival's station**.
- Stations go on straight track (a station can end a line). Upgrade or downgrade by building a different
  type on top of an existing station.

### 4.3 Station improvements

| Improvement | Cost | Effect |
|---|---:|---|
| Engine Shop | $100,000 | New trains can start here; also acts as a maintenance shop |
| Switching Yard | $50,000 | Consist changes take 75% less time |
| Maintenance Shop | $25,000 | Trains passing through pay 75% less maintenance for the fiscal period |
| Post Office | $100,000 | Stores mail (no wastage) |
| Food Storage / Livestock Pens / Goods Storage | $25,000 each | Store that cargo (no wastage). England and Europe have storage for their own cargos. |
| Restaurant | $25,000 | Extra revenue from passengers delivered here |
| Hotel | $100,000 | Twice the extra revenue of a restaurant |

Each improvement can be built once per station; none can be built at a station involved in a rate war.

### 4.4 Trains

- A train is a locomotive plus up to **8 cars** at **$5,000 per car** (you only pay when the total
  number of cars on your railroad goes up).
- **Classes**, highest first: mail, passenger, fast freight, slow freight, bulk. A train's class is set
  by its most common car type. When trains compete for track, the higher class goes first.
- **Types:** Local (stops everywhere), Through (skips depots), Express (stops only at terminals between
  scheduled stops), Limited (scheduled stops only). New trains are Local.
- **Routes** have 2–4 scheduled stops; each stop can change the consist. **Priority Orders** send a
  train to a station not on its route; a **Priority Consist** replaces the cars at the next stop.
- **Wait Until Full** holds a train at a stop until every car is loaded — ideal for conversion trains.
- **Naming:** a train that sets a speed record between two stops may be named; a named train earns
  **+25% passenger revenue**.
- Locomotives age and their maintenance climbs; replace them from the Train Report.

### 4.5 Revenue and cargo

- You earn money by picking cargo up where it is supplied and delivering it where it is demanded.
- **Mail** is the most sensitive to speed and distance, then passengers, fast freight, slow freight;
  **bulk** pays a flat fee per ton regardless of speed or distance.
- Mail cars load fastest; bulk cars slowest. Bulk cars are heaviest full; mail cars lightest full.
- Each world has 11 cargos in 5 freight classes. Freight rates fall slowly over time.
- **Western USA only:** east–west deliveries earn **double**, north–south deliveries **half**, and
  connecting the east side of the Mississippi to the Pacific coast earns a **$1,000,000
  transcontinental bonus**.
- **Shipping Report borders:** normal rates, half rates (rate war) or double rates. A **new station
  earns double rates from opening until the end of the current fiscal period**, and the winner of a rate
  war gets double rates for one period.
- Unpicked cargo wastes away over time unless the station has the matching storage.
- A **train wreck** destroys the train and also makes every load of the same cargo vanish from your
  other trains and stations for a while.

### 4.6 Conversion industries

Some industries convert one cargo into another, so the same load pays twice or more. The manual's
example: coal delivered to a steel mill becomes steel; steel delivered to a factory becomes goods;
goods go to a city. **Conversion is 100% efficient** — 40 tons of coal becomes 40 tons of steel and then
40 tons of goods — so a single train that starts full stays full all the way (use Wait Until Full at the
first stop). The Technical Supplement's world notes add: cattle to stockyards (food), lumber to paper
mills; in England, harbors supply cotton and hops for textile mills and breweries; Europe sits between
the two economies.

You can also try to **build an industry** (Build menu, Detail display). Your engineers look for a site
within 3 squares of the Construction Box; you cannot choose the exact square. Built industries can later
close or change type.

### 4.7 Priority shipments

A message announces a cargo to be picked up at one station and delivered to another (P and D in the
Shipping Reports). The fee, shown at the bottom of the Train Roster, shrinks over time; at $20,000 the
shipment is cancelled. **Every** train with the right car type that stops at the pickup station loads
it, and a carrying train "stocks" any station it stops at so other trains can pick it up there.

### 4.8 Signals and collisions

With Dispatcher Operation on, every station has a signal tower; signals keep one train per block. You
can add signal towers ($25,000) to make shorter blocks, override a signal to **Proceed** (lets the next
train through) or **Hold** (stops everything), or pause an individual train. Overriding can cause
collisions.

### 4.9 Finance

- **Stock.** 2:1 split at the end of any fiscal period in which the price reaches **$100**. When you
  connect a **new city**, its leaders may offer to buy 10,000 new shares at market price (cash now, but
  dilution).
- **Treasury stock** is bought and sold through the broker in **10,000-share blocks**; you pay about 10%
  over the quote when buying and get about 10% under when selling.
- **Bonds** are sold and repaid in **$500,000** units. Interest is charged every December:

| Economic climate | 0 bonds | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
|---|---|---|---|---|---|---|---|---|
| Boom | 2% | 3% | 4% | 5% | 6% | 7% | 8% | no sale |
| Moderation | 3% | 4% | 5% | 6% | 7% | 8% | no sale | no sale |
| Normal | 4% | 5% | 6% | 7% | 8% | no sale | no sale | no sale |
| Recession | 5% | 6% | 7% | 8% | no sale | no sale | no sale | no sale |
| Panic | 6% | 7% | 8% | no sale | no sale | no sale | no sale | no sale |

  The rate is what you would pay on the next bond, given the bonds already outstanding. Rates are lower
  in the Western USA (government subsidies). Each bankruptcy adds 1% to the rate on new bonds.
- **Negative cash** (short-term loans) is allowed; at the end of each year you pay **12%** on the
  negative balance.
- **Stockholders** judge your 5-year average return on investment at the end of every fiscal period.
  Several periods without improvement make them angrier, and eventually they fire you — **unless at least
  50% of your stock is in your treasury**.
- **Bankruptcy** (broker → Cash menu): bonds that cash can cover are repaid, half of the rest are
  cancelled (rounded down), all treasury stock and **all your stock held by rivals is cancelled**, and the
  public is left with 100,000 shares. Afterwards you cannot lay track until cash is positive and every
  remaining bond is repaid.

### 4.10 The economic climate

Panic → Recession → Normal → Moderation → Boom. The trend is gradually upward, with sudden drops. Better
times mean more cargo but **higher costs** for track, double track and right-of-way, and different bond
rates. The manual's advice: refinance bonds in good times; **build in bad times**, when construction is
cheaper; run smaller, faster, full trains in a slump.

### 4.11 Competition

- **Rate wars** start when either side lays track into the other's station. Rates there are halved until
  it ends. At each fiscal period after the second, the town council votes on service (cargo delivered to
  and taken from that station); the first railroad to reach a **66%** majority wins a monopoly.
  - If a rival loses, all its track leading out of the station is torn up (and any stations it leaves
    isolated).
  - If **you** lose, everything of yours within **three squares** of the station is destroyed.
  - The winner gets double rates for the next fiscal period.
- **Takeovers.** Owning **over 50%** of a railroad's stock (public, treasury or yours) gives control.
  When the public has no shares left, you can **tender** for the rest of the treasury stock at **twice the
  market price**.
- **Controlled railroads** (broker → Operate RR): **Take $100,000** or **Give $100,000** (in $250,000
  steps when a treasury is large), order one bond repaid, or order track built between two named cities.
  A controlled railroad only builds when you tell it to. Building your track into a controlled railroad's
  station creates a **Union station**: you get a terminal ($200,000) for the price of a station ($100,000).
- A rival whose share price stays **below $5** too long may be **dissolved** (Technical Supplement).

### 4.12 Time

Fiscal periods last **two years** and end in December of odd-numbered years, when reports are shown.
The figures are extrapolated from one simulated day of train operations; the arrival time of a train
corresponds to the month in the fiscal period (12:00 AM = January of year one, 1:00 AM = February, and so
on).

---

## 5. Campaign & scenario guide

### 5.1 Opening (years 1–10)

1. **Pick the corridor.** Two cities (or clusters) within about 20 squares, ideally with a harbor or a
   coal/steel pairing nearby.
2. **Freeze, survey, build.** Minimise grades and 90° curves; avoid unnecessary bridges.
3. **Start passenger and mail trains** between the two cities, three cars or fewer behind your best early
   engine.
4. **Build new stations in January**, especially at the start of a fiscal period (January of an
   even-numbered year), to get the most out of the double-rate bonus for new stations.
5. **Add restaurants** wherever passengers are delivered; save hotels and post offices for busy stations.
6. **Add a maintenance shop** on every route so trains do not run up huge maintenance bills.

### 5.2 Expansion (middle game)

- Extend the main line city to city and run branch lines to resource clusters; concentrations of
  natural resources grow when served, so put several long "unit trains" on a big coal field.
- Build **conversion trains**: coal → steel mill → factory → city on one route, waiting until full at the
  start.
- **Double-track** only the busiest sections; use signal towers to shorten blocks first. Break blocks at
  junctions so main and branch lines don't share one long block.
- Put a **switching yard** where higher-class cargo joins trains.
- Replace starter engines (Grasshopper, Planet) on your better trains as soon as you can; elsewhere, only
  replace an engine when lower maintenance and better performance pay for it.

### 5.3 Finance and the stock market

- **Buy your own stock** when it is cheap or you can afford it. At **50% in the treasury you cannot be
  fired**, and rivals cannot take you over if they cannot get above 50%.
- Weigh the "new city buys 10,000 shares" offers: the cash helps, but dilution makes the price harder to
  raise.
- **Buy rivals' stock** when you can: the manual says it at least forces them to buy too, and a takeover
  "greatly improves your situation". Controlling rivals also raises your rating.
- Keep bonds modest; refinance in a Boom; never let the rate reach 9%.

### 5.4 Competition

- Plan **rate wars** carefully and try to win them quickly: dedicate trains to serving the contested
  station regardless of revenue, because votes come from cargo delivered and removed. Losing costs
  everything within three squares.
- A controlled railroad can be ordered to build track that blocks other rivals' expansion.

### 5.5 Late game and retirement

- Profits get harder to sustain as rates fall: run fast mail, passenger and fast-freight trains over long
  distances, or very large volumes of slow and bulk freight.
- Check **Action → Retire** regularly; it shows the bonus and job you would get now without ending the
  game. The rating rewards railroad value, a high difficulty factor and controlled rivals, and it also
  takes your years in office into account.

### 5.6 The four worlds

| World | Start | Notes |
|---|---|---|
| **Eastern USA** | 1830 | The tutorial's world. Starts with the 0-4-0 Grasshopper; replace it on your better trains as soon as you can (manual). The Technical Supplement's notes stress linking coal fields to steel mills, mills to factories and factories to cities. |
| **Western USA** | 1866 | East–west deliveries pay double, north–south half; **$1,000,000** for linking the east bank of the Mississippi to the Pacific coast. Cheaper bonds. |
| **England** | 1828 | Starts with the 2-2-0 Planet only — keep its trains to one or two cars and replace it with the Patentee as soon as possible. Link harbors (cotton, hops) to textile mills and breweries; coal and chemicals feed industry. |
| **Europe** | 1900 | Later, faster locomotives (up to the TGV). The Technical Supplement describes Europe's resources and industry as midway between the resource-rich US and industry-rich England, with vineyards and wineries among its industries. |

---

## 6. Maps

Railroad Tycoon has **no fixed maps**: each new game generates a map from the region's base geography and
then places resources and industries at random, so city sizes and industry locations change every game.
Use the **Resource Map** (Display → Options) to see supply and demand letters, and **Find City**
(Display menu) to jump to a city by typing the first few letters.

Cities that can appear in each world (from the Technical Supplement; useful with Find City and when
ordering a controlled railroad to build between two cities):

**Northeast USA:** Akron, Albany, Allentown, Altoona, Asheville, Ashland, Atlantic City, Baltimore,
Bangor, Binghamton, Bluefield, Boston, Bridgeport, Bristol, Buffalo, Burlington, Champaign, Charleston,
Charlotte, Charlottesville, Chattanooga, Chicago, Cincinnati, Cleveland, Columbus, Cumberland, Dayton,
Detroit, Dover, Elkhart, Elmira, Erie, Evansville, Florence, Fort Wayne, Fredericksburg, Gary, Grafton,
Grand Rapids, Green Bay, Greensboro, Greenville, Hagerstown, Harpers Ferry, Harrisburg, Hartford,
Huntington, Indianapolis, Jamestown, Johnstown, Knoxville, Lansing, Lexington, London, Louisville,
Manchester, Memphis, Milwaukee, Montreal, Morgantown, Nashville, New Haven, New York, Norfolk, Oil City,
Ottawa, Paterson, Pembroke, Philadelphia, Pittsburgh, Portland, Poughkeepsie, Providence, Raleigh,
Richmond, Roanoke, Rochester, Saginaw, Salisbury, Sault Ste Marie, Scranton, Sherbrooke, Springfield,
St Louis, Sudbury, Syracuse, Terre Haute, Toledo, Toronto, Traverse City, Trenton, Utica, Washington,
Watertown, Wheeling, Williamsport, Wilmington, Winchester, Winston-Salem, Youngstown.

**Western USA:** Abilene, Albuquerque, Amarillo, Austin, Barstow, Baton Rouge, Billings, Bismarck, Boise,
Bozeman, Burns, Butte, Calgary, Casper, Cedar City, Chicago, Chihuahua, Decatur, Denver, Des Moines,
Dodge City, Duluth, Durango, El Paso, Elko, Eugene, Evansville, Fargo, Flagstaff, Fort Smith, Fort Worth,
Fresno, Gary, Grand Junction, Grand Rapids, Great Falls, Green Bay, Hays, Hermosillo, Houston,
Indianapolis, Jackson, Kansas City, La Crosse, Lake Charles, Las Vegas, Lincoln, Little Rock,
Los Angeles, Memphis, Midland, Miles City, Milwaukee, Minot, Mobile, Monclova, Monroe, Nashville,
Needles, New Orleans, Ogallala, Oklahoma City, Omaha, Phoenix, Pierre, Pocatello, Portland, Pueblo,
Rapid City, Redding, Regina, Reno, Richland, Rock Island, Roswell, Sacramento, Salt Lake City,
San Antonio, San Diego, San Francisco, Saskatoon, Sault Ste Marie, Seattle, Shreveport, Sioux Falls,
Spokane, Springfield, St Louis, St Paul, Thunder Bay, Tonopah, Tucson, Tucumcari, Tulsa, Tuscaloosa,
Vancouver, Waterloo, Wausau, Wichita, Winnipeg.

**England:** Aberystwyth, Aldershot, Appleby, Banbury, Bangor, Barmouth, Barnstaple, Barrow, Bath,
Bedford, Birkenhead, Birmingham, Bletchley, Bolton, Boston, Bournemouth, Bradford, Brighton, Bristol,
Builth Wells, Cambridge, Canterbury, Cardiff, Carlisle, Carmarthen, Chatham, Cheltenham, Chester,
Colchester, Colwyn Bay, Coventry, Crewe, Croydon, Darlington, Derby, Doncaster, Dover, Durham, Exeter,
Gloucester, Great Yarmouth, Harrogate, Hastings, Hereford, Hexham, Holyhead, Horsham, Ipswich, Kendal,
Keswick, King's Lynn, Kingston, Lancaster, Leeds, Leicester, Lincoln, Liverpool, London, Ludlow, Luton,
Macclesfield, Manchester, Merthyr Tydfil, Middlesbrough, Minehead, Morpeth, Newcastle, Newport, Newtown,
Northampton, Norwich, Nottingham, Okehampton, Oxford, Penrith, Peterborough, Plymouth, Portsmouth,
Preston, Reading, Rugby, Salisbury, Scarborough, Sheffield, Shrewsbury, Southampton, Stockport, Stoke,
Sunderland, Swansea, Swindon, Taunton, Thetford, Torbay, Whitehaven, Winchester, Wolverhampton,
Worcester, Wrexham, York.

**Europe:** Adrianople, Amsterdam, Antwerp, Barcelona, Bari, Bayonne, Belgrade, Berlin, Bern, Bialystok,
Birmingham, Bologna, Bordeaux, Bremen, Breslau, Brest, Brest-Litovsk, Bristol, Brussels, Bucharest,
Budapest, Cologne, Copenhagen, Danzig, Debrecen, Dijon, Dresden, Essen, Florence, Frankfurt, Genoa,
Graz, Grenoble, Hamburg, Hannover, Innsbruck, Istanbul, Kaunas, Kiel, Kiev, Kishinev, Königsberg,
Krakow, Le Havre, Le Mans, Leipzig, Lille, Limoges, Liverpool, London, Lublin, Lvov, Lyons, Madrid,
Magdeburg, Marseilles, Metz, Milan, Minsk, Munich, Nantes, Naples, Nice, Nuremberg, Orleans, Osijek,
Osnabrück, Ostrava, Paris, Plymouth, Poznan, Prague, Regensburg, Reims, Rome, Rostock, Saint Etienne,
Salonika, Salzburg, Saragossa, Sarajevo, Sofia, Southampton, Split, Stettin, Strasbourg, Stuttgart,
Tirana, Toulouse, Tours, Trieste, Turin, Utrecht, Valencia, Varna, Vienna, Vinnitsa, Warsaw, Zagreb,
Zurich.

(Spellings normalised from an OCR copy of the supplement; the in-game spelling may differ slightly.)

**Map colours (16-colour modes):** dark blue oceans and lakes, light blue rivers, dark cyan woods, dark
green cleared land, light green farmland, light grey foothills, light cyan hills, white mountains/Alps,
brown swamp/desert, red villages, yellow cities, red/yellow industries, dark red harbors, black coal,
wood, chemicals and nitrates.

---

## 7. Reference

### 7.1 Costs at a glance

| Item | Cost |
|---|---:|
| Signal tower / depot / station / terminal | $25k / $50k / $100k / $200k |
| Wooden / steel / stone bridge | $50k / $200k / $400k |
| Car | $5k each (max 8 per train) |
| Engine shop / hotel / post office | $100k each |
| Switching yard | $50k |
| Maintenance shop, food storage, livestock pens, goods storage, restaurant | $25k each |
| Bond | $500k units |

### 7.2 Limits

32 trains, 32 stations and 64 signal towers per railroad (from the game's README as quoted in a 1994
FAQ); up to three rival railroads; up to 8 cars per train; 2–4 scheduled stops per train.

### 7.3 Freight classes and colours

| Class | 16-colour car | Sensitivity to speed and distance |
|---|---|---|
| Mail | White | Highest |
| Passengers | Light cyan | High |
| Fast freight | Yellow | Medium |
| Slow freight | Red | Low |
| Bulk | Black | None (flat fee per ton) |

Cars show a lighter or darker shade when they are more or less than half full. A green locomotive icon
in the roster means a priority shipment is on board.

### 7.4 Industries (Player Aid Card, partly legible)

Steel mill (all worlds), coal mine (all), paper mill and lumber mill (US), refinery and oil well (US),
stockyard (US), power plant (US, Europe), sheep farm and textile mill (England, Europe), vineyard and
winery (Europe), salt mine (England), chemical plant, food plant, harbors and river landings.

### 7.5 Game speeds

Frozen (nothing moves; broker unavailable) · Slow · Moderate · Fast · Turbo (fastest, and no pauses for
messages or fiscal reports).

### 7.6 Locomotive rosters (aptitude-test answer key)

Intro years and figures are from this repo's trainer tables (transcribed from the manual's roster and
cross-checked against a community remake); in the game intro years vary by a few years each game.
Usage notes are paraphrased from the manual.

**North America**

| Locomotive | Approx. intro | Speed (mph) | HP | Price | Manual's advice |
|---|---:|---:|---:|---:|---|
| 0-4-0 Grasshopper | 1820 | 20 | 500 | $10k | Only engine at the start in the Eastern USA; replace with the Norris |
| 4-2-0 Norris | 1833 | 30 | 1,000 | $20k | First "modern" engine; big improvement in speed and pulling power |
| 4-4-0 American | 1848 | 40 | 1,500 | $30k | Most long-haul trains, especially passengers and mail; keep to three cars or fewer |
| 2-6-0 Mogul | 1851 | 25 | 2,000 | $30k | Longer freight trains; add a car or two |
| 4-6-0 Ten-Wheeler | 1868 | 45 | 2,000 | $40k | Fast mail, passengers and fast freight; sets speed records on long runs |
| 2-8-0 Consolidation | 1877 | 40 | 2,500 | $40k | Long heavy freights and steep grades |
| 4-6-2 Pacific | 1892 | 60 | 3,500 | $60k | Fast trains over long distances, not too many cars |
| 2-8-2 Mikado | 1903 | 45 | 3,500 | $50k | Heavy freight; replaces Consolidations when you add cars |
| Mallet (Challenger) | 1911 | 50 | 4,500 | $70k | Most powerful US steam engine: heaviest freights, passenger trains on steep grades |
| 'F' Series Diesel | 1916 | 70 | 3,500 | $75k | Small fast trains; much lower maintenance than steam |
| 'GP' Series Diesel | 1930 | 60 | 4,000 | $75k | Replaces aging steam freight engines; low maintenance |

**England**

| Locomotive | Approx. intro | Speed | HP | Price | Manual's advice |
|---|---:|---:|---:|---:|---|
| 2-2-0 Planet | 1820 | 20 | 500 | $10k | Only choice at the start; one or two cars; replace with the Patentee |
| 2-2-2 Patentee | 1835 | 30 | 1,000 | $20k | Any train, but no more than three cars |
| 4-2-2 Iron Duke | 1845 | 40 | 1,500 | $30k | Express engine |
| 0-6-0 DX Goods | 1855 | 25 | 2,500 | $30k | Replace any freight engine pulling 3+ cars |
| 4-2-2 Stirling | 1870 | 45 | 2,000 | $40k | |
| 4-2-2 Spinner | 1880 | 50 | 2,500 | $50k | Fast trains |
| 0-8-0 Webb Compound | 1890 | 40 | 3,000 | $50k | |
| 4-4-0 Claud Hamilton | 1900 | 60 | 2,500 | $60k | High speed with 2–3 car trains |
| 4-6-2 Gresley (A1) | 1920 | 50 | 4,000 | $60k | Longer passenger trains and fast freights; grades |
| 4-6-2 Class A4 | 1930 | 70 | 3,000 | $70k | Best steam engine for crack passenger service; not for slow or bulk freight |

**Europe**

| Locomotive | Approx. intro | Speed | HP | Price |
|---|---:|---:|---:|---:|
| 0-8-0 Compound | 1880 | 40 | 3,000 | $50k |
| 4-4-0 Hamilton | 1890 | 60 | 2,500 | $60k |
| 4-6-2 Gresley | 1905 | 45 | 4,000 | $60k |
| 4-6-2 Class A4 | 1915 | 70 | 3,500 | $70k |
| 6/6 Crocodile | 1925 | 40 | 5,000 | $50k |
| Class E18 | 1935 | 80 | 5,000 | $80k |
| 4-8-4 242 A1 | 1945 | 60 | 6,000 | $70k |
| V200 | 1955 | 90 | 6,000 | $100k |
| Re 6/6 | 1968 | 70 | 7,000 | $100k |
| TGV | 1978 | 160 | 8,000 | $150k |

The manual's Re 6/6 entry calls it the locomotive for all heavy freight and passenger trains,
especially in mountains.

**Aptitude-test notes.** This repo's teardown found the test uses a separate list of short names: the
US Mallet appears as **"Challenger"** and the F unit as **"F3A-Series"**, and the answer list mixes US
and English engines. The manual itself calls the Mallet a "4-6-6-4 Mallet (Challenger class)" while the
in-game buy list says "2-6-6-2 Mallet". If you have no manual, the Whyte number is countable on the
picture: small leading wheels – large driving wheels – trailing wheels (a 4-4-0 has four small wheels in
front and four big ones, nothing behind).

---

## 8. Tips & strategy

From the manual's Player's Notes and the rules above, plus community advice where marked.

- **Short and dense first.** Two close cities with passengers and mail earn from day one; long low-value
  bulk routes do not.
- **Keep car types within one class per train**, in each direction. If a train runs empty one way, a
  bare locomotive is faster than empty cars.
- **Shorter trains move faster.** For slow and bulk freight, quantity matters more than speed.
- **Restaurants** are usually worth it wherever passengers are delivered; **hotels** only at busy
  stations; **post offices** only where several carloads of mail a year are generated.
- **Maintenance shops and engine shops** along every route keep maintenance under control; your staff
  warns you about trains that are not getting maintenance.
- **Signal towers at both ends of a bridge** let you hold trains if the bridge washes out.
- **Avoid negative cash**, keep bonds down, refinance in booms, and expand in slumps when building is
  cheap.
- **Don't replace every engine** just because a new model is out; often an older type does the job more
  efficiently.
- **Rate wars are expensive**; plan them, win them fast, or avoid them.
- **Buy your own stock**; aim for 50% in the treasury.
- **Common mistakes:** failing the aptitude test; overbuilding stations in small towns; wooden trestles
  on busy lines; mixing mail cars with bulk cars; letting rivals accumulate your stock on Cut-Throat;
  ignoring the climate when borrowing.

---

## 9. Cheats & exploits (no trainer needed)

### 9.1 Built-in cheat codes, debug modes and launch switches

| Cheat | How | Effect | Tag |
|---|---|---|---|
| **Money key ("embezzlement key")** | On the **Regional display (F1)**, type **`$`** (**Shift+4** on a US keyboard) | Adds **$500,000** cash each press | **[Verified]**. The key, the screen and the amount are confirmed by three independent sources: a 1993 Usenet poster (Shift+4 on the F1 map, "left in intentionally"); David Mitton's 1994 *RRT FAQ*, which answers "What is the cheat?" with "F1, $"; and Cyberly ("Go to the Regional Display and press Shift+4. It gives you $500,000"). A Mac-version guide agrees (`$` with the World View window active). Mitton's FAQ is written for the original game, with Deluxe covered separately. The Digital Antiquarian calls it the game's "worst-kept secret". Outliers: one Usenet poster says "ALT-$", SuperCheats says Shift+F4, and a Cyberly heading says "Shift, $, F1" for $3,000,000. Use `$` on the F1 map. On a non-US keyboard layout under DOSBox, type whatever key produces `$`. |
| **Don't use the money key near the top** | — | Cash is stored as a signed 16-bit count of thousands of dollars, so it tops out at **$32,767,000**, and this repo's teardown found the game clamping cash to **$30,000,000** in its accounting. A cheat site warns that pressing `$` above about $30M makes you *lose* $500,000; a 1994 FAQ notes "things go wrong over $32M" (16-bit bug, also in Deluxe). | **[Verified]** — repo RE plus two independent reports |

No debug menus or command-line switches are documented for the original game. Lists of "Railroad
Tycoon cheats" that mention TAB codes (Casey Jones, Cattle Futures, Bigfoot) are for *Railroad Tycoon II*;
a "Shift-click tunnel" money trick appears to come from *Transport Tycoon*.

### 9.2 Gameplay exploits and bugs

| Exploit | How it works | Tag |
|---|---|---|
| **Loot a controlled rival** | Take over a rival cheaply (players report around $4 a share), then use **Operate RR → Take $100,000** repeatedly to move its cash into yours. One variant: sell down until you lose control (the rival borrows to rebuild its treasury), buy back the 10% you need, and loot again. Players called this "too easy"; one warns against trying it in a depression. | **[Verified]** — several 1993 Usenet posters plus an unofficial (Mac) strategy guide; the Take/Give $100,000 option is in the manual |
| **Walling in a rival** | You cannot lay track across a rival's track, and nobody can build a station within 5 squares of another railroad's station. Surrounding a rival's network with your track (or buying up the land around its first station) leaves it no routes, and its share price collapses — making a takeover cheap. | Rules **[Verified]** (manual); the stock-crash effect is **[Reported]** (Usenet 1993; cyberly) |
| **New-station double rates** | New stations earn double revenue until the end of the current fiscal period. Open stations in January of an even-numbered year (the start of a two-year period) with trains ready, to get the longest double-rate window. | **[Verified]** — manual (rules and Player's Notes); the even-year timing is derived from the manual's fiscal calendar |
| **Freeze time to build** | Set the game speed to Frozen while you survey and lay track; nothing moves and rivals do nothing until you resume. | **[Verified]** — manual |
| **Unfireable with 50% treasury stock** | Hold at least 50% of your own shares in the treasury and stockholders cannot throw you out, however badly the stock does. | **[Verified]** — manual |
| **Defensive bankruptcy** | Declaring bankruptcy cancels all of your stock held by rivals (and half your remaining bonds) — a way to stop a hostile takeover in its tracks. The manual itself calls it "good defensive strategy" at times. Cost: +1% on future bond rates per bankruptcy, and no new track until you are solvent and bond-free. | **[Verified]** — manual and Technical Supplement |
| **Change reality levels mid-game** | The Action menu lets you switch to Friendly Competition at any time, which stops rival stock raids and rate wars. It almost certainly lowers your difficulty factor for scoring. | Option **[Verified]** (manual); its use against a takeover is **[Reported]** (Mac strategy guide); effect on score unconfirmed |
| **Tender for a rival** | Once the public holds none of a rival's shares, you can buy all of its treasury stock at twice market price and own 100%. | **[Verified]** — manual |
| **Conversion relay trains** | One full train carrying coal → steel → goods earns three deliveries from one load, because conversion is 100% efficient. | **[Verified]** — manual |
| **Naming two trains** | One player reported getting two trains named by running one with two cars and then a lighter one with a single car over the same stretch (each sets a new speed record). | **[Reported]** — Usenet 1993 |
| **Debt wrap-around** | Run your cash down past **−32,767** thousand and it wraps round to about **+32 million**. You cannot lay new track while in debt, but switching an existing stretch between double and single track still costs money (8,000 per toggle on the England map, as measured in the speed-run), and it can be repeated indefinitely. Build until you are broke, then toggle the same stretch until the counter wraps. The TASVideos speed-run of the DOS game uses exactly this to reach the top retirement job (Prime Minister on the England map) in under 40 seconds. Notes from that run: the job rating only updates at the end of a fiscal period, and on Turbo speed dialogs close by themselves. It works because cash is kept in a signed 16-bit counter. | **[Verified]** — Cyberly plus the TASVideos run and its forum thread, and consistent with this repo's finding that cash is a signed 16-bit count of thousands |

### 9.3 Save and file tricks

- **Back up saves.** Each saved game is two ordinary files, `RRn.SVE` and `RRn.MAP` (n = 0–3). Only four
  fit in one folder, but you can copy them elsewhere to keep more, or to save-scum before a rate-war vote
  or a big bond decision. **[Verified]** — Technical Supplement.
- **Saved games can only be loaded from the pre-game menu** ("Load Saved RR"), not mid-game.
- **Retire preview.** Action → Retire shows your bonus and job without ending the game.
- **Speed.** Game speed is set from the Game menu, not by DOSBox cycles; use Frozen to plan and Turbo to
  skip ahead. The Technical Supplement asks turbo-PC owners to use their normal speed.
- **Answering the aptitude test** from the manual (or §7.6) is the intended route; there is no need to
  bypass it.

For direct memory/save editing, see the [Railroad Tycoon trainer](../RailroadTycoonTrainer/README.md).

---

## 10. Sources

**Confidence legend.** **[Verified]** = confirmed by two independent sources or by this repo's own
reverse engineering. **[Reported]** = one source only. Outside §9, rules come from the manual and the
IBM Technical Supplement unless marked.

**This repository**

- `RailroadTycoonTrainer/docs/RailroadTycoon-ReverseEngineering.md` — cash storage (signed 16-bit, in
  thousands), the $30M clamp, the save files, the active aptitude test and its name aliases.
- `RailroadTycoonTrainer/src/RailroadTycoonTrainer/Game/LocomotiveBook.cs`, `GameFacts.cs` — locomotive
  and station tables.
- `RailroadTycoonTrainer/docs/RailroadTycoon-StrategyGuide.md` — the earlier guide (see corrections).

**Manuals (original 1990)**

- Manual: <https://www.dosdays.co.uk/media/games/rails/RailroadTycoon-Manual.pdf>
- IBM Technical Supplement: <https://www.dosdays.co.uk/media/games/rails/RailroadTycoon-TechnicalSupplement.pdf>
- Player Aid Cards: <https://www.dosdays.co.uk/media/games/rails/RailroadTycoon-PlayerAidCards.pdf>
- DOSDays overview and versions: <https://www.dosdays.co.uk/topics/Games/game_rails.php>

**Web**

- Usenet, comp.sys.ibm.pc.games.strategic, "Railroad Tycoon Help" (Sep–Oct 1993):
  <https://groups.google.com/g/comp.sys.ibm.pc.games.strategic/c/D6ZmUJ2wk3o>
- Usenet FAQ repost and discussion (1993–94):
  <https://groups.google.com/g/comp.sys.ibm.pc.games.strategic/c/au0J0SAHQA4>
- David Mitton, *RRT FAQ* (Rev 1 draft, 9 Feb 1994; original game, with a Deluxe section — its cheat
  answer is "F1, $"): <https://discmaster.textfiles.com/view/21544/11-Util.zip/gg2-aug.zip/GGUIDE2.ZIP/info/rrt.faq>
- TASVideos, *DOS Sid Meier's Railroad Tycoon* (debt wrap-around run to Prime Minister):
  <https://tasvideos.org/1642G> and the forum thread <https://tasvideos.org/Forum/Topics/16464>
- LaunchBox Games Database entry (search snippet only: "President or the Prime Minister (depending on
  which continent)"): <https://gamesdb.launchbox-app.com/games/details/33438>
- Amiga review on comp.sys.amiga.reviews (job range Hobo to President; the reviewer's best was Mayor):
  <https://ftp.fau.de/mirrors/aminet/docs/rview/RailRoadTycoon.txt>
- The Digital Antiquarian, "Railroad Tycoon": <https://www.filfre.net/?p=2743>
- Unofficial strategy guide (Mac version): <https://www.dosdays.co.uk/media/games/rails/Rails_Strategy_Guide.txt>
- Cyberly cheat page (version unlabelled; its TAB codes such as "Cattle Futures" belong to *Railroad
  Tycoon II*): <https://www.cyberly.org/game-cheats/pc/railroad-tycoon.html>
- SuperCheats (search snippet only): <https://www.supercheats.com/pc/railroadtycoon.htm>

**Corrections to earlier material in this repo** (`RailroadTycoon-StrategyGuide.md`):

- Game length is up to 100 years at every level (Technical Supplement correction), not 40/60/80/100.
- Post office costs **$100,000**, not $50,000; the storage building is **Food Storage**, not cold
  storage.
- Treasury stock trades in **10,000-share** blocks, not 10 shares.
- Western USA bonds are not $1,000,000 bonds; they are $500,000 bonds at **lower interest** (subsidies).
  The $1,000,000 is the transcontinental **bonus**.
- Construction is **cheaper in bad times**, not good times.
- The firing protection needs **50% of your stock in the treasury**.
- The retirement formula quoted from a community remake could not be confirmed and is omitted here.
