# Changelog

All notable changes to KSP Wingtip Vortex.

---

## 2.3.1 — Vapor and separated-craft fixes

### Fixed

* **Wing vapor cut off at a straight line or missing** when the craft sat off the centre of the screen, in close views and with two craft in view.
* **Faint haze over the fuselage ending in a hard vertical edge behind the cockpit** as vapor first builds in a pull.
* **Separable craft (several aircraft launched as one and released) had a single wingtip vortex or none.** A craft whose root part is rolled on its side now has its wingspan found from its lifting surfaces, for both vortices and wing vapor.
* **An armed aircraft with no weapon manager was skipped as a missile.** Anything with a cockpit, probe core or seat is now a craft.
* **Wing vapor stayed off a wide, flat fuselage for the whole flight** when the craft was measured the moment it arrived on the runway, before its parts had their final shape. The craft is now measured again from fresh part shapes once it takes off.

---

## 2.3.0 — Tabbed settings, sensitivity, scaled wakes and biplanes

### Added

* **Tabbed settings window.** The in-flight window now shows one effect at a time on three tabs, Vortices, Vapor and Contrails, under the shared Look presets. A tab is greyed while its effect is switched off, and the window keeps the same size on every tab.
* **Sensitivity sliders** for wingtip vortices and for wing vapor, 0 to 200%. Lower needs a harder pull before the effect appears; higher shows it in gentler turns. 0% doubles the load needed, 200% halves it.
* **Look presets**: Subtle, Default and Cinematic set the strength, length, width and sensitivity dials together.
* **Vortex Length and Width sliders**, and a **Natural wake breakup** switch: old high-altitude wakes grow long waves and pinch into segments.
* **The contrail Starts slider now reads in kilometres** on the body being flown, in place of a percentage.
* **The window follows the game's UI scale.**
* **Biplanes.** A second wing standing clear above or below the first sheds its own pair of tip vortices. Each wing's vortex follows the lift that wing carries, so it needs a harder pull to appear than a single wing's.

### Changed

* **Wakes scale with the aircraft.** A wider wing leaves a longer-lived, thicker vortex; craft with a span of 16 m or less look as before.
* **Wakes sink** behind a craft in near-level flight, at a rate set by its weight, span and speed.
* **Canards and second wings** show a vortex by how much lift they carry compared with the wing.
* **Rockets draw a trail from every fin** in the aft ring, up to eight.
* **Aircraft with the wing at the back of a long fuselage** now start the vortex at the wingtip, not on an inboard panel.
* **High-altitude contrails** build up over their first half second and thin out gradually toward the end, in place of starting at full strength and stopping short.
* Shorter tooltips, shown on a single line at the bottom of the window.

### Fixed

* A fault while drawing no longer repeats every frame: after five failures the affected effect stops for that craft and the full error is written to `KSP.log`.
* Effects that are switched off no longer do their per-frame work.
* Less per-frame work and memory churn when measuring the craft and its wing.
* **Wing vapor draws at half resolution unless a thin leading-edge vortex needs the full one.** A craft with no such vortex was drawn at full resolution almost all the time, four times the pixel work.
* The vapor's final blend covers only the part of the screen the vapor is in, not the whole screen.

---

## 2.2.2 — Seat-controlled and drone craft

### Fixed

* **Craft flown from an external command seat now get wingtip vortices and wing vapor.** A craft with no command pod was treated as torn-off debris and drew nothing. Any craft with a control part, a command module (cockpit, capsule or probe core, so crewed and drone craft alike) or an external seat, now counts as flyable.
* **A flyable craft is no longer skipped because of its vessel type.** A craft with a control part that KSP had typed as debris, a dropped part or unknown now draws vortices and vapor too. Debris and chunks with no control part still draw nothing.

---

## 2.2.1 — Hidden surfaces and airbrakes

### Fixed

* **Lifting surfaces inside a fairing or cargo bay no longer draw wingtip vortices.** A rocket with canards or fins sealed inside a fairing drew vortices off them as if they were out in the air. A surface is now a vortex source only while it is exposed to the airstream, so only the fins on the outside of the fuselage draw them.
* **Airbrakes no longer draw wingtip vortices.** Stock builds the airbrake on the control-surface module, so it was picked up like a canard or an elevon. Airbrakes are no longer counted as lifting or control surfaces.

### Known limits

* A surface uncovered in flight (a fairing jettisoned, a bay opened) starts drawing vortices only when the craft's lifting surfaces are next detected.

---

## 2.2.0 — High-altitude contrail sliders and combat fixes

### Added

* **High-altitude contrail settings, a group of their own in the in-flight window** (app-launcher button or Alt+V). Before, the contrails that form in cold air had no controls. A new **High-altitude contrails** toggle, with four sliders from 0 to 200% (100% is the default look):
  * **Strength**: how visible the contrail is.
  * **Length**: how long it hangs behind the aircraft (shortest 20%, longest twice the default).
  * **Width**: how wide it grows.
  * **Starts**: where the contrail begins. The window shows about how many kilometres up that is on the body you are flying; dragging right starts it higher, in colder air, and left lower, in warmer air (the warm edge of the temperature band moves by up to 15 K).
  The toggle off keeps the maneuver vortices at every altitude. The values are saved to `PluginData/settings.cfg` (`contrailEnabled`, `contrailStrength`, `contrailLength`, `contrailWidth`, `contrailStart`); an older settings file keeps working, and the defaults draw exactly what 2.1.1 drew.
* The `[VORTEX] contrail band on <body>` line in `KSP.log` now also lists the contrail settings in use.

### Fixed

* **The wing vapor no longer restarts from zero when a part it is not built from leaves the craft.** A released missile or a dropped tank changed the part count, which rebuilt the airframe and reset the vapor in the air to nothing in one frame, even at full load. The vapor is now rebuilt only when the lifting surfaces, command pods or flags change; any other change carries on the vapor that is already in the air.
* **A craft shot apart no longer draws long ribbons and loops.** The vortex strength is scaled by the measured wingspan, so a wreck that had lost its wings (span near 1.8 m) while some lift was still counted gave a swirl of about 190 where an intact craft peaks near 1, and the wake went into full breakdown on the wreck. The wake now fades out as the craft falls below 60% of the widest span seen in flight and is off at 35%.

### Known limits

* The span gate was written for one observed breakup and has not yet been tested against a jet shot completely apart; its thresholds (35% and 60%) are first guesses.
* The contrail sliders are new in this release: they are built and the defaults are unchanged from 2.1.1, but they have had little flying time at altitude, so please report anything odd at the extremes (0% or 200%).

---

## 2.1.1 — Volumetric vapor on macOS

### Fixed

* **macOS now gets the raymarched vapor.** The vapor shader asked for shader model 4.5, which macOS OpenGL (limited to GL 4.1) cannot supply, so Unity rejected it and the mod fell back to the legacy puffs. The shader now carries a second SubShader at shader model 4.0 that macOS OpenGL uses; Windows, Linux and Metal keep the 4.5 one.

---

## 2.1.0 — Moving and breaking wings

### Added

* **Swing wings (Breaking Ground hinges, Infernal Robotics).** The wing vapor is measured again when the wings move away from the pose it was built at, so it follows the sweep. Before, it kept the shape the craft had when the flight began.
* **Close to real time.** The new airframe is built on a worker thread, so a sweep no longer stalls a frame: the main thread spends about 5 ms per update, down from about 95 ms. The vapor catches up with the wing in about 70 ms instead of up to 0.75 s. Between measurements the wing shape is carried forward by the wing's own motion, and the step to each new measurement is eased out, so the vapor follows a sweep without stepping. Updates run back to back while the wings keep moving; a first update needs the wing to sit 0.1 m off the measured pose for 0.05 s, so ordinary flex does not trigger one.
* **Wingtip vortices follow a swinging wing.** A vortex anchor whose wing turns more than 1.5 degrees against the root part is re-taken at its current position, so the tip rope leaves the wing tip and not the place it was.

### Fixed

* **Broken parts.** The vapor is measured again when the set of parts changes, not only their count. A lost wing's vortex fades out over 1.5 s from the tip instead of being cut or redrawn where the wing was.
* **No vapor where a wing used to be.** The vapor airframe is mirrored from one wing, so a craft that lost a wing kept drawing vapor over the empty air. When one side's wing reach is under 45% of the other's, or under 85% of the ratio the craft started with (the stabilisers are not counted), the wing, edge, tip and canard vapor now fades out past the root on the lost side. A change found while flying must be read twice, so one odd reading mid-sweep cannot blank a side.
* **A lost wing leaves its side bare of vortices.** Under the same rule, that side has no vortex, so a stump such as a wing root or strake no longer carries a full-strength one, and the surviving side is not mirrored over. A wing missing only its last few percent keeps a vortex from the end of what is left.
* **Tail surfaces and elevators never carry a vortex.** Aft surfaces are remembered as tail by part ID, so a fresh controller on a damaged craft, or a tail section that broke off, cannot pick an elevator as the wing. A craft loaded already damaged falls back to treating the aft quarter as tail when something else is left on that side.
* **Nothing forms on a torn-off piece.** A piece that is debris, a dropped part, a kerbal, or a chunk with no command part (cockpit or probe core) gets no wing vapor and no vortices, from the first frame it exists. Before, only the vortices were filtered, and a detached wing could draw vapor until the next scan.

---

## 2.0.0 — Raymarched vapor

### Night lighting fix (October 27, 2026)

* Wing vapor now keeps a neutral gray floor at night, matching the vortices' nighttime tone instead of becoming nearly black.

The wing vapor is rebuilt as a raymarched volume, ported from
[aeronautic](https://github.com/Romainlg29/aeronautic) by Romain Le Gall (MIT) and fitted to KSP.

### Added

* **Raymarched wing vapor.** One soft cloud over the wings, computed every frame from the measured
  airframe (wing planforms, strakes, canards and fuselage) and the pressure drop over each wing
  station, and marched through on the GPU. It forms on the skin first and stands up from it as the
  pull tightens, and it is lit by the sun, warm at sunrise and sunset.
* **Angle of attack.** Cobras and other high-alpha moves condense from the angle the wing meets the
  air, not only from g.
* **LEX ropes.** Aircraft with strakes draw a cord of vapor from the strake's vortex, flowing
  straight back along the airframe.
* **Vapor over the fuselage** in the hardest pulls, spreading across the body between the wing roots.
* **Vapor on other aircraft.** Up to three aircraft within 2 km of the camera get their own vapor.
* **Settings window.** In flight, the app launcher button or Alt+V: vortices and vapor on or off,
  vortex strength, vapor density and height from 0 to 200%, and a switch back to the legacy
  particle puffs. Saved to `PluginData/settings.cfg`.
* **Missiles and wing stores** are left out of the vapor's outline (BDArmory recognised by module
  name; still no dependency).

### Fixed

* **Legacy particle vapor placement and cleanup.** Puff origins stay inside the measured wing
  outline, velocity respects transform scale, and root changes and on-rails warp clear old particles.
  Missing raymarch shaders now select the legacy puffs consistently.
  Upper-surface gating and real-collider buried-face checks from 1.5 are retained.
* **Lost wing, no false vortex.** When a wingtip anchor is broken off or destroyed, the vortices are
  rebuilt only from what is left of the original wing; they no longer move to the tail elevators or
  rudders or mirror the other wing's tip into empty air.
* **The vortex line no longer allocates** two gradient key arrays per line every frame.

### Changed

* **Afterburner plumes**, previewed in pre-release builds, are now a separate mod,
  [AeronauticAfterburner](https://github.com/PogKai/ksp-aeronautic-afterburner). WingtipVortex 2.0.0 draws no plumes and has no plume setting.
* **The shader bundles** (`Shaders/wingvapor-<platform>.bundle`) ship with the mod and are required
  for the raymarched vapor; without them it falls back to the legacy puffs.
* **Upgrading:** delete the old `WingtipVortex` folder before copying the new one. Remove the older
  optional Volumetric Wing Vapor add-on; its Waterfall integration is replaced by the built-in renderer.

---

## 1.5.0 — In-game settings

An in-game settings window, and no more wing vapor under the wings.

### Added

* **In-game settings.** In flight, a button on the app launcher (or **Alt+V**) opens a window to
  switch the wingtip vortices and the wing vapor on or off and set each one's intensity from 0 to
  200%. The settings scale what is drawn and move none of the physics, so 100% looks exactly as
  before. They are saved to `PluginData/settings.cfg` in the mod's folder; deleting that file
  restores the defaults.
* **Support for the Volumetric Wing Vapor add-on.** [Volumetric Wing Vapor](https://github.com/PogKai/ksp-volumetric-wing-vapor)
  is a separate, optional mod that draws the wing vapor as a soft volumetric cloud with Waterfall's
  shader. When it is installed, the settings window gains a switch to turn the cloud on or off and
  a thickness slider for it. Nothing changes for players without it. For mod authors: another mod
  can draw the vapor this mod computes in place of the puffs and add rows to the settings window
  (`VaporRenderer.Drawer`, `ModSettings.VaporRows`), and the DLL now declares itself to KSP as
  `WingtipVortex` 1.5, so such a mod can depend on it.

### Changed

* **No wing vapor underneath.** A wing section whose suction side faces the craft's belly now makes
  no vapor, so nothing forms under the wings or in a negative-g push. A style choice, like the rule
  for surfaces lifting against the aircraft.
* **Wing panels laid along a fuselage can make vapor.** Whether a wing face is buried inside a body
  was judged by the body's bounding box, which a round fuselage fills well under, so panels beside
  it were wrongly ruled out. It is now judged by the body's colliders.

---

## 1.4.1 — Smooth wake

### Fixed

* **The vortex rope zigzagged in a hard pull, seen from the side.** Each frame lays several rings
  between the last frame's position and the wingtip, and the rope's inward curve was aimed
  separately for each of them. Behind the tip the flight path is angle-of-attack off the
  airframe's axis, so every frame's rings were tipped toward the belly by an amount that reset
  each frame: a sawtooth as wide as the rope, growing with speed and angle of attack, so it
  showed in every 7+ g pull. The direction is now taken once per frame at the wingtip and
  blended across the rings in between. 1.4.0's rigid-anchor fix removed wing flex, but not this.
* **Spiral breakdown re-wound every frame at jet speed.** Its phase was recomputed from the whole
  flight's distance against a wavelength that moves slightly with frame time, so any spiral
  already drawn jumped to a random phase every frame. The phase is now set when each stretch of
  rope is laid.
* **Wing vapor is spread evenly over the wing and sits on its suction surface.** Puffs were drawn
  in independent random draws, so the sheet clumped and left gaps, and each was centred on the skin,
  so half of every puff hung below the wing. They are now placed one per equal slice of the part's
  vapor, thin vapor still gets faint puffs, and each puff starts resting on the skin and rises as it
  grows so its lower edge stays on the surface.

---

## 1.4.0 — FAR

Ferram Aerospace Research is now supported. Under FAR the vortices and the wing vapor read FAR's
own per-wing forces, so both follow the angle of attack, stall and lift FAR actually flies the
wing at. High-altitude contrails now spread wide and soft toward their end, and a sideways
zigzag that showed on fast, hard-pulling jets is gone.

### Added

* **Ferram Aerospace Research support.** FAR replaces the stock lifting modules the mod used to
  find wings by, so under FAR no vortex ever spawned and no vapor appeared. Wings are now found by
  FAR's own modules as well (`FARWingAerodynamicModel`, `FARControllableSurface`), and each wing's
  force is read from it by reflection: **FAR is still not a dependency**, and without it nothing
  changes. Tested with FAR 0.16.2. Under FAR:
  * **Vortex strength comes from the wings' lift only.** It used to read FAR's whole-vessel force,
    fuselage body lift included, which set the vortices off at a lower wing loading than the same
    craft under stock.
  * **Wing vapor reads each wing's own lift and stall.** A stalled wing loses its leading-edge
    suction peak, so vapor thins out past the stall instead of deepening.
  * **The suction peak is capped where the flow over the wing goes supersonic** (local Mach 1.35,
    where a shock separates the flow), a ceiling that falls with flight Mach. The stall ceiling used
    under stock rises with Mach and let a 5 g pull at Mach 0.6 condense nearly all the water in the air.
  * **Clipped wing panels are read at FAR's own lift coefficient.** FAR credits every clipped panel
    with its full area, so the wing really flies at a modest angle of attack; reading the lift over
    only the unshared chord made a heavily clipped wing fog in level flight.
  * **The tail roll rule is off.** Stock needs it because it gives a small, fully deflected tail
    surface far more lift than a real one, with no downwash from the wing; FAR models both, so a
    FAR tail surface condenses from its own load.

* **Contrails spread near their end.** A real high-altitude contrail stays a tight, sharp line
  while the wake's vortex pair holds the ice in its cores, then widens fast and thins once the pair
  breaks up. In the contrail band the last half of the trail now does the same, to about 3x its
  width by the end, fading as it spreads. Low-altitude trails are unchanged.

### Fixed

* **Vortices zigzagged, seen from the side, on a fast jet in a hard pull.** KSP's springy part
  joints let a wing built from many parts flex up and down by up to 2 m at the tip, and the wake
  recorded every wobble. The wake now follows the wingtip on the rigid airframe (its offset from the
  root part), so it keeps every real motion of the aircraft and none of the flexing. The end-of-flight
  `session peaks` line reports how much flex was removed.
* **The tube's twist aliased at jet speed.** A ring is laid each frame, so at 250 m/s they sit
  4-8 m apart and the twisting cross-section turned up to two radians between neighbours, which
  drew a sawtooth. Where the spacing gets near that limit the section now rounds off.
* **The tube's inward curve followed the live load**, so any wobble in the load shifted
  neighbouring rings inward by different amounts. It now follows the source's fixed strength.

### Unchanged under stock

Everything the FAR support changed in the wing vapor is chosen by whether FAR is running; with
stock aerodynamics the vapor behaves exactly as in 1.3.0.

---

## 1.3.0 — Wingmen

Until now the mod drew one aircraft: the one you were flying. This release draws every aircraft in
the air around you, so an AI wingman or a BDArmory opponent trails its own vortices. The vortices
also form more like real ones, starting as a thin, faint thread at the wingtip, and the corkscrew
breakdown is much less exaggerated.

### Added

* **Vortices on every aircraft, not just yours.** Each craft now gets its own vortex controller,
  bound to it for its whole life, and a manager hands them out: always the craft you fly, plus
  other loaded aircraft with lifting surfaces, nearest first, up to ten in all. Debris, EVA kerbals,
  flags and BDArmory missiles are skipped. Because each wake belongs to its own craft, **switching
  vessels no longer touches any wake**: the craft you leave keeps its trails, and the one you take
  over already has its own. Previously a switch tore down the old craft's wake and rebuilt one on
  the new craft from scratch. Wing vapor is not handed out the same way: it runs a per-part
  aerodynamic solve every physics step, where the vortices only read each part's lift, so it stays
  on the craft you fly and moves with you when you switch.

* **BDArmory awareness, with no dependency.** BDArmory makes a fired missile the active vessel to
  follow it. The wing vapor no longer follows it there: it stays on the aircraft that fired it,
  which keeps drawing its own vapor while you watch the shot. A fired missile is recognised as a
  craft carrying one of BDArmory's missile modules and no weapon manager, by class name, so the mod
  still loads without BDArmory.

### Changed

* **Vortices start thin and faint at the wingtip.** The rope used to leave the anchor already at
  full brightness: a thin thread, but a white one, which read as a line stuck onto the wingtip
  rather than vapour forming behind it. Real tip-vortex condensation starts wispy and thickens as
  the core rolls up and its pressure drop deepens, and how opaque a condensed tube looks goes with
  the path length through it, its width, so a thread should also be faint. Width and opacity now
  both build up over the first 40% of the rope, and the brightest stretch sits mid-rope instead of
  at the tip. The look follows bimo1d's KerbalFX AeroFX.

* **Spiral breakdown toned down.** A hard pull only ever takes a vortex just past breakdown onset,
  where the spiral was already at full size but faded very slowly, so it laid a regular corkscrew
  hundreds of metres long; seen along the rope it read as loops. A real spiral breakdown is a kink
  that throws a turn or two and then disperses. The spiral is now a third the amplitude and twice
  the wavelength, and its displacement falls away over a turn or two, whatever the depth.

* **Rolling no longer puts vapor on the tail.** A control surface that responds to roll (a
  taileron, an elevon, an all-moving stabilator) now makes vapor only from the load it shares with
  its mirror twin. A pure roll deflects the two halves equal and opposite, so neither fogs; a pull
  loads both alike, so both fog as before. Stock gives a small, fully deflected surface a lift
  coefficient no real tail reaches, with no downwash from the wing ahead, so the half deflected with
  the aircraft's lift used to fog at every roll input while the wing stayed clear. A style rule,
  like the one for surfaces lifting against the aircraft: a real stabilator can fog briefly in a
  hard, loaded roll. The vortices still shed from the full lift.

* **Log lines name their craft**, now that several craft log at once:
  `[VORTEX] [Su-33 Flanker-D] measured: span=12.0m ...`. Stock craft show their display name rather
  than a `#autoLOC_` key. The wing vapor logs each move between craft
  (`[VORTEX] wing vapor: now on <craft> (off <craft>)`), and each missile it declines to follow.

### Fixed

* **Vortices and wing vapor dimmed every afternoon, not just at night.** Both dim on the night side,
  and they read how lit the air is from stock's solar flux, which includes the atmosphere's
  absorption along the sun's path. With the sun low it fell steeply: a late afternoon at KSC read
  as 20-45% lit under a still-bright sky, which drew the vortices at a half to a third of their
  midday strength, just where a bright sky washes out a trail, and tinted the vapor grey. The light
  now follows the sun's height above the craft's own horizon: full with the sun up, fading through
  twilight, and the horizon dips with altitude so a high wake stays lit after the ground goes dark.

* **Span was measured wrong on a craft that was not level.** The airframe was measured from
  world-aligned bounding boxes, which fit only while the craft is lined up with the world axes, as
  it roughly is on the runway. Switched to in flight, banked or turned, span came out as much as
  1.8 times too wide (an Su-33 at 19.7 m against 12.1 m). Span sets the circulation, the core size
  and the swirl, so the same jet looked different depending on how it was sitting when measured,
  and BDArmory spawns every AI craft in the air. It is now measured in the craft's own frame, from
  each mesh's own bounds, so it no longer depends on attitude.

* **Wingtip anchors could land on the wrong part**, from the same cause: the candidates for the
  wingtip were ranked by that inflated reach. On a BDArmory-spawned F-22 a part that ties with the
  wingtip when level read a metre further out than the half-span, and both anchors moved onto it.
  The ranking and the check that confirms a part is the tip now use the same craft-frame
  measurement.

* **Every wake was drawn twice at flight start.** The per-frame vessel check built the sources
  before start-up had finished, and start-up then added a second set on top (four sources on a
  two-tip craft). On the runway a re-check three seconds later removed the extra set; a craft that
  started in the air kept double-bright trails for the whole flight.

* **Wing vapor could switch itself off in combat.** It takes a snapshot of every part's volume and
  reads it up to a few physics steps later; a part shot off in between left the snapshot pointing
  at a destroyed part, and the `NullReferenceException` counted toward the five errors after which
  the wing vapor turns itself off for the flight.

### License

* **1.3.0 is the first release under CC BY-NC-SA 4.0.** Free to use, change and share with credit,
  never to sell, and anything shared that's built from it goes under the same license. Versions up
  to 1.2.0 stay under the MIT License they were published with. See [license.md](license.md).

---

## 1.2.0 — Wing Vapor

1.1.0 taught the mod rockets. This release adds the other thing a fighter leaves in a hard pull, the
white sheet over the wings, and gives the vortices themselves three pieces of real physics: their
cores spread the way a real wake's do, the ground changes where they go, and a strongly loaded core
can burst.

### Added

* **Wing vapor.** A second, independent effect in the same mod, worked out from the physics of the air
  over each wing section rather than from thresholds. Every lifting part is treated as a wing section.
  How hard it is working (its lift, corrected for the other parts around it), how that load is spread
  along the chord (smoothly with the camber, and piled into a suction peak behind the leading edge as
  the angle of attack grows, sharpened toward Mach 1), the local pressure and temperature, and how
  moist the air is give the cooling the air goes through crossing the wing. Where that takes it past
  its dew point, water condenses and the vapor is drawn: a thin haze along the leading edge first,
  spreading back over the wing as the pull tightens, thinner toward the tips, different on each wing
  in a bank.

* **Wing vapor is hard to get, and the reasons are physical.** A passenger jet at its structural limit
  shows a faint trace at most; a fighter needs a real pull in humid air; a takeoff roll, cruise and a
  slow approach show nothing. Slow, hard-working wings condense sooner than fast ones at the same
  load, the way real ones do.

* **A wing is many parts.** Stacked, clipped and canted parts are one wing; control surfaces are part
  of the section they sit in, so a hard-deflected aileron shifts its section by its share rather than
  acting as a whole airfoil. Parts buried inside a fuselage or an engine nacelle make no vapor.

* **Hard altitude cutoff for wing vapor.** In air thinner than 10% of the body's sea-level density
  (about 14 km on Kerbin, measured) there is no vapor and the wing-vapor code does no work at all, so
  orbit, space stations and rockets cost nothing. Body-relative, like the vortices.

* **Viscous core growth.** Both renderers already spread the wake with age through a tuned lerp; the
  spreading now follows the real law. A vortex core grows as Lamb-Oseen says, r(t) = sqrt(r0² + 4αν t),
  fed not by molecular viscosity (which is invisible, about two centimetres in five seconds) but by
  Squire's eddy viscosity, proportional to the vortex's own circulation, so a heavy aircraft's wake
  holds together as a tight rope while a light one goes soft in seconds. The molecular term uses
  Sutherland's law on the real ambient temperature, and the lower atmosphere stirs the wake harder.
  Circulation is conserved as the core spreads, so the widening is paired with a dimming: a core that
  has doubled in radius is fainter, not a glowing cone. There is no laminar/turbulent switch, on
  purpose: across every flight case that draws anything, the vortex Reynolds number is 10⁶ to 10⁸, so
  the wake is always turbulent.

* **Ground effect.** A wall is modelled exactly by a mirror vortex of opposite sign beneath it. Near
  the ground that cancels the pair's self-induced descent, pushes each vortex outboard (the reason
  wake turbulence migrates onto parallel runways, and the visible signature: behind a low pass the two
  ropes splay apart instead of running parallel), and raises near-ground diffusion. Trails settle
  toward the runway instead of sinking through it. It changes where the rope goes and how fast it
  diffuses; it never decides whether it is drawn, so short-final vapor is unaffected. Height comes
  from the raycast where it agrees with radar altitude, and from the sea surface over an ocean.

* **Vortex breakdown, in two modes.** A core with too much rotation for its axial flow stagnates on
  its axis and bursts, as delta-wing vortices do. The swirl ratio (peak tangential over axial
  velocity, from quantities the mod already has) sets when: a **spiral** near onset, where the core
  kinks into a precessing corkscrew and disperses, and a **bubble** at higher swirl, an abrupt bulge
  after which the core is gone. The burst point moves toward the tip as swirl rises, and everything
  scales with depth past onset, so there is no step between neighbouring stretches of rope. Thresholds
  are from Spall, Gatski and Grosch (1987).

* **FAR: lift is read from FAR's own force.** When Ferram Aerospace Research is running, the load factor
  is read from the vessel's aerodynamic force through FARAPI (bound by reflection, no dependency)
  instead of from stock lift modules FAR removes, which used to degrade it silently to felt G. A missing
  or incompatible FAR leaves the mod exactly as before. **FAR remains unsupported**: vortex placement
  and the wing vapor still detect the stock lifting and control-surface modules.

* **Lit by the scene.** Wing vapor is white in sunlight and dimmed on the night side from the star's
  actual flux, using the same measure and night floor as the vortices.

* **Diagnostics.** Wing vapor logs only a few `[VORTEX] wing vapor:` lines when a flight starts; an
  empty `verbose.txt` in the mod's folder turns on the detailed log (part loading, step times, which
  parts are condensing, each crossing of the altitude limit). The wake physics logs a one-shot line
  per effect when it first engages (`core growth`, `ground effect`, `breakdown engaged`), and a
  `session peaks` summary on leaving the flight scene, so the thresholds can be checked against real
  flights.

### Changed

* Line mode reuses one gradient instead of allocating a new one per source per frame.

### Notes

* **Wing vapor needs stock aerodynamics** (`ModuleLiftingSurface`), as the vortices do.
* KSP has no weather, so how moist the air is a stand-in for wing vapor: a fixed dew-point spread
  (12 K in the humid lowest layer, 18 K above it).
* A surface lifting against the aircraft's net lift (a tailplane trimming the aircraft, a canard set
  against the wing) makes no wing vapor. KSP loads these far harder than a real aircraft would, and
  they looked like artifacts. This is a style choice, not physics.
* Wing vapor cost: on a 137-part fighter in hard turns its physics averaged under 2.5 ms per physics
  step, and drawing it about a quarter of a millisecond a frame. Larger craft are updated every 2 to 4
  physics steps, which its own smoothing hides. One particle system per aircraft, capped, with no
  extra assets: KSP's own particle shader and a texture generated in code.
* The breakdown thresholds are literature values applied to a swirl estimate built on an assumed core
  size. The `session peaks` line reports what real flights reach, which is what will say whether they
  are in the right place.

---

## 1.1.0 — Rockets

1.0.1 handled aircraft. This release makes the mod work on vertically-launched craft, and fixes a
class of bug that only appears once you stop treating "the vessel" as something decided at load.

### Added

* **Rocket and booster support.** A vertically-launched craft gets its own source rule: the
  lifting surfaces at the bottom of the stack, one vortex each, up to four. The aircraft rule
  could not express this. It is `{left, right} x {main, secondary}` picked by reach from the
  centreline, and that rests on "left" and "right" being real — which they are on a wing and are
  not on a cruciform tail. Roll a Redstone 45 degrees and the same four fins swapped between
  qualifying and being rejected as centre sections, because `minLateralOffset` was written to
  throw away an aircraft's *rudder*. Offset is now measured radially from the roll axis, which is
  the only thing that had to change to make it roll-invariant.

* **Craft type is decided by shape, not launch attitude.** Nose-up only exists while the craft is
  on the pad, so it could not answer the question after a mid-flight vessel switch — and it
  silently answered "not a rocket", dropping a booster into the aircraft rule. A rocket is
  *slender*: measured from part positions, a MiG-29 reads 14.0 m along by 11.6 m across (ratio
  1.2) and a Mercury-Redstone 15.3 m by 1.2 m (ratio ~13). Attitude is kept only as an extra way
  to say yes while still on the pad.

* **Sector selection, shipped inert.** Candidates are clustered by angle about the roll axis and
  logged on every detection; nothing consumes them unless `useSectorSelection` is set. This is
  the generalisation that would retire the two separate rules — `{left, right}` is one sector axis
  with the count hard-coded to 2 — and it ships switched off so the model can be validated from
  logs across a fleet before anything depends on it.

### Fixed

* **Switching craft in flight left the mod pointed at the craft you left.** `vessel` was captured
  once in `Start()` and never re-read, so the new craft got nothing. The staleness check could not
  catch it either: it compares each anchor's part against `vessel`, and both were still the old
  craft, so they agreed perfectly. Only recovering and re-launching fixed it, because that is what
  finally ran `Start()` again.

* **Magenta trails.** The shared materials are static, so they outlive the addon but not the
  scene — a `Material` never marked `DontDestroyOnLoad` is destroyed on scene load and the static
  reference then holds a destroyed object. `Start()` checked for that; the vessel-switch path added
  in this release did not. Materials now come from accessors that rebuild on demand, with shader
  fallbacks, so a missing shader degrades to a working material rather than to magenta.

* **The wake ended abruptly on ascent, twice.** Crossing `lineModeSpeed` cleared the accumulated
  trail in a single frame, because the handover fired the moment line mode became *eligible*
  rather than when the trail had actually faded. And the line renderer was then switched off
  outright with no fade at all. Both are now genuine cross-fades.

* **The two renderers shut down at different speeds.** Leaving the atmosphere they stop together —
  both gate on the same visibility test — but the line faded in about a third of a second while
  the trail held up to five seconds of geometry aging out. One vanishing while the other was
  visibly still going reads as a cut even though neither was cut. They now share one time
  constant, and the trail retracts rather than holding full length and dimming.

* **The tube's inward curve alternated direction on cruciform tails.** It picked between
  `+lateral` and `-lateral` on the sign of the ring's lateral offset, and two of four fins sit at
  offset ~0 by construction — so ordinary airframe wobble flipped it ring to ring, and since the
  displacement grows with distance from the head, the alternation opened into a widening sawtooth.
  It now points at the roll axis directly: no sign test, and correct for a fin pointing straight
  up where neither lateral direction was ever right.

* **Wake smoothing.** A real vortex core has inertia and does not record every twitch of the tip
  that made it. Laplacian smoothing over a bounded window near the head, so the head stays welded
  to the tip and each ring is smoothed a fixed number of times rather than compounding.

### Changed

* **Every source renders through the tube** — main wings, canards, and (optionally) rocket fins.
  The objection to tubes on secondaries was about the inward *curve*, and that handles itself:
  the displacement is already scaled by shed strength, so a gated-down surface curves
  proportionally less.

* **Rockets use the trail renderer and skip line mode entirely.** Line mode is the *short*
  renderer — its length tops out at a procedural per-point offset and is shortened further by
  stress at exactly the speeds a booster flies, while the trail is `speed * time` capped at 2.5 km.
  Its original justification, that trail geometry outran its own resampling at extreme velocity,
  was really the Krakensbane bug fixed in 0.6.1.

* **Wake brightness falls off across the whole length instead of sitting flat.** `trailAlphaGain`
  at 1.25 against a shed strength near 1.0 meant `Clamp01` saturated, so roughly the first 60% of
  a wake rendered as a flat plateau at pure white and the curve's top was simply thrown away.
  There is now an explicit peak window (~12%) and a taper over everything after it, shared by the
  tube and the trail.

* **Secondary surfaces are much harder to activate, and look right once they are.** The onset is
  now a *multiple* of the main wing's own onset rather than an absolute figure — the old 6.0 g
  against a 3.0 g main pinned the handicap at exactly 2.0x at every speed and altitude, so at
  150 m/s a canard fired at 3.6 g. The multiple is `1/spanRatio`, which is what the circulation
  argument gives: a canard carrying ~15% of the lift over ~50% of the span needs proportionally
  more load to reach the wing's condensing circulation. Strength now falls off quadratically with
  span (core pressure drop goes as circulation *squared*) but is anchored near 1, so a surface
  that has cleared its onset is actually worth looking at.

* **Canard wakes are short.** A canard's vortex on approach is real and, on a close-coupled
  canard-delta, strong by design — pitch stability requires the foreplane to stall first, so it is
  flown at a higher lift coefficient than the wing. What it does not do is *trail*: it passes over
  the wing and is entrained into the wing's vortex system, usually bursting within a chord or two.
  So the error was never brightness or threshold, it was length. Secondary wakes are capped at a
  fixed ~25 m of cord scaled by span, at every speed.

---

## 1.0.1

Fixes found while flight-testing 1.0.0 on a heavily modded install.

### Fixed

* **Anchors stay on the wingtip across a Revert to Launch.** The guard that decides whether an
  anchor climbs to a part above it compared the wing's lateral reach against the widest reach on
  the aircraft, read from raw renderer bounds. Effect meshes inflated that comparison, so the real
  wingtip could not clear it, the climb ran, and the anchor was relocated inboard — and because
  effect renderers vary per scene load, it happened on some launches and not others. Every
  renderer read in the file now goes through one filtered path.

* **Source detection waits for a vessel that is ready to be measured**, not merely loaded. A
  vessel is `loaded` while still packed, with parts not yet at their flight positions; on a
  modded install this took over 16 seconds. Detection also runs a second confirmation pass while
  the craft is still on the ground, so a mistimed first pass is self-healing.

* **Night is applied to every path, including high-altitude contrails.** The contrail floor is
  applied with `Max()` and so bypassed the light term entirely, leaving high-altitude wakes at
  full brightness on the night side. Illumination is also normalised against the unoccluded flux
  at the vessel's own distance from the star, so "full daylight" means the same thing on every
  body rather than varying more than 2x between Duna and Eve.

---

## 1.0.0 — First Stable Release

Everything below this section is the development history that led here. 0.6.0 was the last
public release, so every 0.6.x entry that follows ships for the first time as part of 1.0.0.

### The headline changes since 0.6.0

* **The above-200 m bug is fixed.** Trails no longer spike forward during high-G manoeuvres. It
  was a Krakensbane / floating-origin frame mismatch, root-caused by decompiling KSP's own
  `Assembly-CSharp.dll` and reading the IL rather than by guesswork. The 200 m threshold was
  never about altitude at all — `Krakensbane.SafeToEngage()` gates the velocity frame on ground
  clearance, so below it the frame simply never engaged and the bug could not appear.

* **Vortex strength follows circulation, not G-force.** Γ ≈ L/(ρ·V·b), with lift read per-surface
  from KSP's own `ModuleLiftingSurface.liftForce`. Vortices now appear on a slow, high-alpha
  landing approach as well as in a hard break turn — a 96 m/s approach at 1 g sits at roughly 88%
  of a 3 g break turn at 250 m/s, which is why real approach photographs look the way they do.

* **Altitude is gone from the effect model entirely.** The contrail band is drawn by ambient
  temperature against physical anchors, and the fade-out by air density. Behaviour is correct on
  every planet with no per-body tuning, and each body's own temperature curve is sampled at load.

* **A procedural tube mesh replaces the trail for main vortices**, curving inward under mutual
  induction the way a real counter-rotating pair does. Where a tube exists it is the only
  renderer for that source at any speed.

* **Source selection rewritten.** One rule, four slots: {left, right} × {main, secondary}, capped
  structurally rather than by heuristics agreeing. Fixes duplicate vortices on multi-part wings,
  anchors drifting off canted tips, and canard vortices spawning at the root instead of the tip.

* **Robust on heavily modded installs.** Visual mods give their meshes enormous bounds to defeat
  frustum culling; one such renderer parented under a part used to poison the whole airframe
  measurement and collapse every vortex to zero width and alpha.

### Known limitations

* Highly canted or unconventional wing setups may still have slight placement offsets.
* Front vortex detection depends on parts carrying valid stock aero modules.
* **FAR is not supported.** Confirmed by test, not assumed: FAR removes the stock lifting-surface modules (`!MODULE[ModuleLiftingSurface]`), and those are what surface detection matches on, so no vortices spawn at all. FAR's own lift data does read correctly through its API, so support is feasible — detection just has to be taught FAR's module names. Not in this release.

---

## 0.6.41 — Tube Exclusive

### Fixed

* **On re-entry a second renderer grew to full length and size before the tube took over.** Not
  the `TrailRenderer` — on a tube source that is already cleared and disabled in the same frame
  the trail block enables it, so it cannot draw. It was **line mode**:

  1. Re-entry runs well past `lineModeSpeed`, so `useLineMode` engages
  2. `trailFade` goes to 0, so `shouldUseTrail` goes false
  3. the tube's own point feed was gated on `shouldUseTrail`, so the tube was starved and aged out
  4. the `LineRenderer` drew instead, growing to full length
  5. dropping under the hysteresis speed handed the rope back to the tube

  Where a tube exists it now owns the source outright — line mode is suppressed for it, and the
  tube is fed by visibility alone with no `trailFade` term, so the line-mode blend can no longer
  starve it.

  Dropping the handover is safe rather than merely convenient: line mode exists because
  accumulated `TrailRenderer` geometry outruns its own resampling at extreme speed, and that
  reasoning does not transfer to the tube — ring spacing already scales with speed against a
  fixed ring budget.

* **The tube's lifetime would have frozen.** It read `life` from `tr.time`, which was only ever
  updated inside the trail block — the block that no longer runs for a tube source. `stability`
  and `targetTime` are now hoisted so both renderers read the same lifetime curve.

### Added

* `ribbonMaxLength` (2500 m). Line mode was also what stopped a hypersonic wake running away, and
  a time-based lifetime gives no length bound — at 2 km/s a 5 s rope is 10 km long. Expressed as
  length rather than as a speed-dependent lifetime fudge, because length is what matters
  visually. Below ~500 m/s the lifetime binds first and nothing changes; above it the rope simply
  stops getting longer.

---

## 0.6.40 — Vacuum Fade

### Fixed

* **Trails were left hanging in the air after the tubes had gone, on the way out of the
  atmosphere.** The vacuum early-out returned from the update loop the instant density crossed
  0.01, cutting it off in the middle of a fade that `atmFactor` was already running smoothly —
  and the two renderers did not survive that cut the same way:

  * A tube had been rebuilt on its last live frame with visibility near zero, so its rings were
    already closed to no radius and no alpha. It vanished cleanly.
  * A `TrailRenderer` had not. `ApplyShedAppearance` is what walks its recorded shed history and
    slides that profile toward the tail as the wake ages, and it stopped being called entirely.
    The trail froze at the width and colour of its last live frame and simply sat there, so
    secondary vortices hung in the air after the main ones had gone.

  There was never a fade to special-case: `atmFactor` already takes visibility to zero across the
  0.01–0.10 density band and both renderers close out through their own normal paths when it
  does. The early-out now fires only once there is genuinely nothing left to draw, keeping the
  cost saving in orbit without ever truncating a fade. Both ropes now age out together.

* **The contrail floor bypassed the density fade.** It is applied with `Mathf.Max`, so it never
  saw `atmFactor`. That was masked by the hard early-out above, but ambient temperature outside
  the atmosphere is cold, so `contrailBlend` reaches 1 there — without the cliff, the floor would
  have relit every vortex at half strength **in orbit**. Now scaled by `atmFactor`: no air, no
  condensation, whatever the temperature says.

---

## 0.6.39 — Bounds Sanity

The headline fix: **the effect went completely invisible on heavily modded installs.**

### Fixed

* **Rogue renderers poisoned every vessel measurement.** `ComputeVesselBounds` used
  `part.GetComponentInChildren<Renderer>()`, which walks a part's entire transform subtree.
  Visual mods deliberately give their meshes enormous bounds so Unity's frustum culling never
  discards them — Scatterer, EVE, Singularity and Deferred all do this — and one such renderer
  parented under any part was encapsulated as if it were airframe geometry. `Bounds.Encapsulate`
  has no tolerance for a single bad member, so the whole airframe measurement was destroyed:

  ```
  [VORTEX] axes resolved — span=1373763000000000000.0m
  ```

  `vesselSpan = 1.37e18` → `sizeRatio ≈ 1.5e-16` → `sizeFactor ≈ 3e-16` → `circFactor ≈ 3e-16`
  → `visible ≈ 0`. Every vortex source spawned correctly and then rendered at zero width and
  zero alpha. A stock install has nothing that does this, which is why it was invisible in
  testing.

  A shared `TryGetPartBounds` now filters every renderer before it is measured, and is used by
  the vessel measurement, candidate gathering *and* the inventory diagnostic so the three can
  never disagree. It rejects:
  * renderers belonging to an attached **child part** (the same exclusion `TryFindTipVertex`
    already used — a wingtip-mounted pod is not part of the wing)
  * `TrailRenderer` / `LineRenderer` / `ParticleSystemRenderer`, **including this mod's own** —
    a trail's bounds cover the entire wake, so measuring an aircraft with one in scope grows
    without limit
  * NaN and infinite bounds
  * anything over 200 m, far above any real part and far below the garbage

  Part **origins** always count toward the measurement, so it can never come back empty even if
  every renderer on a craft is rejected, and `vesselSpan` / `vesselSize` are clamped as a last
  line of defence — anything that gets past the filter degrades to wrong-looking rather than to
  invisible.

* **Multi-mesh parts were measured short.** The old code took only the *first* renderer per
  part. All valid renderers are now merged.

* **Bogus atmosphere temperature samples.** Kopernicus and rescale mods can leave a body's
  temperature curve undefined at the top of its atmosphere, reporting `air 0.0-288.2K`.
  Harmless on Kerbin, but on a body whose true minimum sits above the physical anchor it would
  have made the reachability guard inert. Non-positive and non-finite samples are discarded.

### Added

* Diagnostic logging for both of the above:
  ```
  [VORTEX] measured <craft>: span=20.0m size=31.4m mass=48.2t sizeFactor=1.66
  [VORTEX] ignoring oversized renderer '<name>' on part=<part> size=...m
  ```

---

## 0.6.38 — Tip Likeness

### Changed

* **"Main wing" and "secondary surface" were slots in the selection pass, not aerodynamic
  facts** — and the code treated the slot as the fact. The widest surface on each side got full
  strength and the base onset; a surface 1 cm narrower got 40% strength and a 3.5–6 g onset.
  Nothing physical happens at that boundary.

  Strength and onset now come from **how much of the widest span a surface actually reaches**
  (`MainLikeness`, smoothstepped 0.80 → 0.95 of the widest span), not from which slot it won.
  If a canard is canted or long enough that its tip is the widest point of the airframe, that
  tip *is* the wingtip: it is the last place the pressure difference between upper and lower
  surface can escape around, which is the entire mechanism, and sitting ahead of the wing
  changes nothing about it.

  At full likeness the strength reaches exactly `1f`, which makes the secondary gate skip
  entirely — such a surface runs the *identical code path* as a main wing rather than a
  secondary path tuned to imitate one.

  | Canard reach vs wing | Before | After |
  |---|---|---|
  | 101% (widest) | strength 1.0, onset 3.0 g | unchanged |
  | 99% | strength 0.4, onset 3.5 g | strength 1.0, onset 3.0 g |
  | 90% | strength 0.4, onset 3.6 g | strength 0.75, onset ~3.2 g |
  | 33% (nose canard) | strength 0.4, onset 5.2 g | unchanged |

  This also fixes the mirror case: when a canard *is* widest it takes the main slot and the real
  main wing is demoted to the secondary slot, where it would previously have rendered at 40%
  strength behind a raised onset.

* Small nose canards are untouched — they reach a third of the span, so they stay fully gated
  and the 0.6.26 secondary tightening is preserved.

---

## 0.6.37 — Ground Roll

### Fixed

* **Vortices spawned during the takeoff roll.** Introduced by the humidity floor in 0.6.36. The
  lift coefficient proxy `L/(q·b²)` is a **ratio** whose numerator and denominator both fall as
  V², so it does not shrink with speed at all — it just reports the gear-attitude CL, which for
  a low aspect ratio stock wing can sit right on the threshold. A craft accelerating down the
  runway therefore read as "slow and working hard".

  The physical discriminator is not speed and not CL, it is **what is carrying the aircraft**.
  On the runway the gear does and the wing carries a fraction of the weight, so there is no
  developed tip vortex to condense; once airborne the wing carries all of it by definition. Two
  independent gates now:
  * `airborneBlend` from `vessel.LandedOrSplashed`, smoothed over ~0.4 s so vapour appears at
    rotation rather than popping. Gates the load-factor path as well as the humidity floor.
  * A lift-share term on the humidity floor requiring load factor ≥ ~0.8→1.0. A steady approach
    is `L = W·cos γ` ≈ 1 g and passes; any roll where the gear takes load fails. This also
    covers a bounce or touch-and-go where `LandedOrSplashed` flickers.

### Notes

* Deliberately **not** suppressed by ground proximity or ground effect. The classic short-final
  wingtip-vapour photograph is taken deep in ground effect, typically under half a wingspan, so
  a height-above-terrain test would kill the exact case the feature exists to produce. This is
  recorded in the source so it does not get "fixed" later.

---

## 0.6.35 / 0.6.36 — Circulation Onset

The single largest behavioural change since 0.6.0.

### Added

* **Vortices on a slow, high-alpha landing approach.** Previously impossible: the gate was
  `Clamp01((g - 3f) / 10f)`, a hard zero below 3 g, and a stabilised approach is 1 g by
  definition.

  Load factor is not circulation. Γ = L/(ρ·V·b) and n = L/W, so Γ ∝ n·m/(ρ·V·b) — the *same*
  lift makes proportionally *more* circulation as speed and density fall. That is why a slow
  approach vortexes despite pulling no g. For a 20 t / 12 m fighter: a 3 g break turn at 250 m/s
  at sea level gives Γ ≈ 159 m²/s, and a 96 m/s approach at 1 g gives ≈ 140 m²/s — **88% of the
  break turn, from an aircraft doing nothing but flying straight.**

  Rather than rescale `g` and invalidate every threshold tuned against it, the **thresholds
  move**: required load scales with ρ·V. At the reference condition (sea level, 250 m/s) the
  scale is exactly 1, so all prior tuning is preserved untouched.

  | Condition | Scale | Onset |
  |---|---|---|
  | Sea level, 250 m/s | 1.00 | **3.00 g** (unchanged) |
  | Sea level, 400 m/s | 1.60 | 4.80 g |
  | Sea level, 96 m/s approach | 0.40 | 1.20 g |
  | 8 km, 250 m/s | 0.40 | 1.20 g |

  The onset *span* scales with it too, or the curve would be stretched across a range the
  aircraft cannot reach at approach speed.

* **Humid boundary layer floor.** Circulation alone undersells how photogenic approach vapour
  is, and the reason is not aerodynamic: the ground and ocean are the moisture source, so
  relative humidity in the bottom kilometre or two runs 70–90% and very little core pressure
  drop is needed to reach dew point. A visibility floor mirroring the cold-air contrail floor,
  requiring both:
  * **depth in the atmosphere** — `ρ / body.atmDensityASL`, measured against the body's *own*
    sea-level density, so it is per-planet for free
  * **a wing working near its lift limit** — `L/(q·b²)`, which is CL/aspect-ratio. Needs no wing
    area and no angle of attack, which matters because KSP does not expose one.

### Changed

* Secondary (canard) load gates scale by the same ρ·V factor, so the 0.6.26 tightening still
  holds exactly where it was tuned (cruise) while a slow approach is judged on circulation.
* `secondarySpeedMin` / `secondarySpeedFull` dropped from 120/200 m/s to 45/90 m/s. That floor
  was an instrument-noise guard, not a physical circulation term, and it silently vetoed every
  canard on a landing approach regardless of how hard the foreplane was working.

### Fixed

* **A parked aircraft would have sprouted vortices.** `rawLiftG` falls back to `vessel.geeForce`
  when the wings make no lift, and a craft sitting on its gear reads 1 g — so any onset floor
  below 1 g fires on the runway. The floor is 0.40 (onset 1.20 g, unreachable parked or in level
  cruise) plus a `flyingGate` ramp over 20→40 m/s.

* **`contrailBlend` could never reach 1.0 on any body.** The cold anchor sat at 220 K, below the
  coldest air any KSP body actually has, so the fully-developed contrail look was unreachable by
  construction. Anchors are now the real atmospheric-science numbers — 233 K (−40 °C, where
  homogeneous ice nucleation is certain) and 253 K (−20 °C) — and `RefreshContrailBand` samples
  the body's own temperature curve at load, lifting the cold anchor if the body's true minimum
  is warmer. Full development is now reachable on every body by construction, while never being
  handed out warmer than the physics allows. Logs the result:
  ```
  [VORTEX] contrail band on Kerbin: air 233.0-293.2K, band 233.0->253.0K, rho_ASL 1.225
  ```

---

## 0.6.34 — Body Relative

### Changed

* **Altitude removed from the effect model entirely.** The 8000–15000 m contrail band only ever
  meant anything on Kerbin: altitude is a property of the craft and says nothing about whether
  there is air outside it. What decides whether a persistent contrail forms is that the ambient
  air is already near saturation — i.e. cold enough. It is temperature, not height, that draws
  the line between the G-gated manoeuvre vortex down low and the essentially default-on contrail
  up high. Keyed off `vessel.atmosphericTemperature`, per-planet behaviour falls out with no
  per-body tuning.

* **The altitude ceiling is gone.** Fading out on leaving the atmosphere is now air density's
  job (`atmFactor`), which is the physically right reason for the effect to stop and is
  body-relative for free — a metres-based ceiling could only ever be correct on one planet.

* **Circulation model simplified to size alone, soft-saturated.** Γ ∝ (n·m)/(ρ·V·b): load factor
  is the g curve, density is already handled as visibility, leaving m/b — and that is *one*
  quantity, not two knobs. Real aircraft hold roughly constant wing loading, so m ∝ b² and m/b
  ∝ b. Bigger simply means stronger, which is exactly why wake-turbulence categories are drawn
  by size.

  The old hard clamp at `[0.5, 2.0]` was found by measurement to be pinning `circFactor` at its
  ceiling below 333 m/s for a 20 t craft and below 500 m/s for a 50 t one — so mass, span **and**
  speed were all inert across the entire normal envelope. Replaced with `2x/(1+x)`, which
  saturates (condensation *is* a threshold effect) without destroying the ordering above it:

  | Craft | Before | After |
  |---|---|---|
  | Light 3 t / 8 m | 0.86 | 0.86 |
  | Fighter 20 t / 12 m | **2.00** | 1.54 |
  | Heavy 50 t / 20 m | **2.00** | 1.67 |
  | Airliner 150 t / 35 m | **2.00** | 1.79 |

---

## 0.6.33 — Contrail Flow

### Fixed

* **The ribbon stopped flowing and appeared to drag at altitude.** Down low, brightness tracks
  G, so variation along the rope sits still in the air while the aircraft pulls away from it —
  that variation *is* the cue that says "this is being left behind". Up high the contrail floor
  pinned brightness near-constant, every ring came out identical, and a uniform straight line
  translating along its own axis has no visible motion at all. Nothing was actually dragging;
  there was simply nothing on the rope to see moving.

  Longitudinal brightness variation is now sampled against the per-ribbon birth odometer, so the
  pattern is frozen in the wake exactly like the helix phase and streams backward for free.
  Scaled by contrail blend, so the low-altitude look is untouched.

* **Ribbon ring budget bound before its lifetime.** Contrail lifetime runs to 5 s and a ring is
  committed once per frame, so at 200 m/s and 60 fps the 200-ring buffer held 660 m while the
  lifetime wanted 1000 m. Raised to 320.

---

## 0.6.32 — Tail Fade

### Fixed

* **The ribbon tail dragged behind the aircraft instead of fading.** Age-based fade never
  reached zero once the ring budget bound rather than the lifetime, so the rope ended on a blunt,
  still-visible face — and a new ring pushed the oldest out every frame, so that blunt end jumped
  forward. Close-out is now keyed to **position in the buffer**, which always closes whichever
  constraint happens to bind, and closes **radius as well as alpha** (without it the tube keeps
  full cross-section to the last ring — wider than the middle at altitude, since the tail ratio
  runs to 1.6 — and no amount of alpha fade hides a blunt tube end).

---

## 0.6.31 — Main Tubes

### Changed

* Tube (ribbon mesh) restricted to **main wing sources**; secondary surfaces keep their
  `TrailRenderer`. Not just to save frames: the inward curve models a free counter-rotating
  *pair* converging under its own induced flow, and a canard's vortex does not get to do that —
  it passes straight over the main wing and is entrained into the wing's own vortex system, so
  drawing it as an independent converging rope actively misrepresents it.

---

## 0.6.29 / 0.6.30 — Inward Curve, All Tubes

### Added

* **Procedural ribbon/tube mesh** replacing `TrailRenderer` for main vortices. Real vortex pairs
  curve *inwards* under mutual induction before evening out; the tube models that instead of
  spiralling.
* Unit-circle lookup table for the cross-section: 2 transcendentals per ring instead of 2×K,
  which matters once four tubes rebuild every frame rather than one.

### Fixed

* **The ribbon appeared to pull the previous trail when it restarted.** Helix phase was keyed to
  arc-length-from-head, which changes as the head moves. Replaced with a per-ring birth odometer,
  so shape is frozen in the wake at the moment each ring is laid.

---

## 0.6.14 – 0.6.28 — Shape, Jitter and Gating

### Fixed

* **Jitter around the wingtip anchor** — three separate discretisation faults:
  * the wake sink was batched at 10 Hz, producing a 12 cm teleport per application
  * shed history used `RoundToInt`, snapping at 12.5 Hz
  * raw lift was fed in unfiltered

* **A square trail head at the wingtip anchor.** The roll-up ramp was expressed as a *fraction of
  trail length*, which on a 500 m wake meant 500 m of taper — invisible. Reworked as a
  metres-based roll-up.

* **Anchor drift under high AoA.** The helix used to displace the *emitter*, so the trail's
  origin orbited the wingtip and was never actually welded to the anchor. It is now applied to
  stored vertices with a radius growing from zero, so the origin stays fixed.

* **Canted wingtip and canard detection.** Vortices spawned in mid-air near canted tips, and at
  the *root* of nose canards rather than the tip. Root causes:
  * Fore/aft was measured against the root part, whose orientation is a build-order accident.
    KSP parts are authored rocket-style with the stack along +Y, so on an aircraft built from a
    cockpit the root's local Y is the **nose** and local Z is **vertical** — the exact opposite
    of what the geometry code assumed. Measured on the test airframe: local Z spanned 3.9 m (the
    fuselage's height) while local Y spanned 21 m (its length). Only the lateral axis was ever
    safe, which is why wingtips still worked and this stayed hidden.
  * Tip search included the chordwise term, so the most-forward vertex of a nose canard beat its
    actual tip. Distance is now measured from the roll axis only.

* **Duplicate vortices on large multi-part wings.** Three defects, all putting several sources on
  one swept wing:
  1. The main-wing pass read `isLift`/`isControl` and then never tested them, so any large
     off-centre part — nacelle, pylon, tank — could win the slot.
  2. The canard pass excluded the main wing by *part identity*, which does nothing when the wing
     is several parts. On a swept wing an inboard panel legitimately sits further forward than
     the tip panel, so an inner section of the same wing became a bogus "canard".
  3. Fore/aft measured against the root part again.

  Replaced with **one rule, four slots**: {left, right} × {main, secondary}. The winner in each
  slot is simply the part reaching furthest from the centreline. Membership of a surface is
  decided by whether a part belongs to the same physically connected aero structure (part-tree
  *and* bounds adjacency flood fill), never by "is this forward of some plane". This is what caps
  an aircraft at four vortices structurally rather than by heuristics agreeing.

### Changed

* **Secondary / canard gating tightened** (0.6.26) — secondaries were persistent during mild
  manoeuvres. Onset is now interpolated by span ratio: a full-size canard is held near the main
  wing's onset, a small nose canard to 6 g. These are genuinely different aerodynamic cases — a
  primary canard sits in clean air ahead of the wing and canard pitch stability *requires* the
  foreplane to stall first, so it is deliberately flown at a higher lift coefficient than the
  main wing; a small nose canard carries a few percent of total lift over a short span.

* **Aft surfaces are no longer treated as equivalent to forward ones** (0.6.7 was wrong here).
  Every finite lifting surface sheds tip vortices, tailplanes included, so "does it shed one" is
  the wrong question. This mod draws *condensation*, which needs the core pressure drop to cool
  air past dew point, and that drop scales with circulation **squared**. A conventional stabiliser
  carries a few percent of the aircraft's lift over a much shorter span inside the wing's
  downwash — roughly a tenth of the circulation is a hundredth of the core pressure drop, nowhere
  near condensing. This is why photographs of hard-manoeuvring jets show vapour off wingtips,
  LERX and flap edges and essentially never off stabiliser tips. The one aft case kept is a true
  tandem wing, separated cleanly by span ratio.

* **Gradual fade at the atmospheric ceiling**, in both directions — the effect no longer pops out
  of existence in one frame on the way up or back in on the way down.

* **Memory leak fixed** — `OnDestroy` now destroys trail objects, anchors and ribbons.

### Removed

* **Particles (twice).** `velocityOverLifetime.orbital` orbits the *system transform*, so emitted
  particles kept spinning with the aircraft's roll long after they were shed and far behind it.
  `orbitalOffset` is a single scalar, not per-particle, and `simulationSpace = World` does not fix
  it. Unrealistic and easy to spot; reverted in favour of the trail renderer.

* **The visible corkscrew via `TrailRenderer`** (0.6.14–0.6.17). Diagnosed rather than
  re-attempted: a `TrailRenderer` is camera-billboarded and cannot twist, and a cross-section
  twist on a symmetric polygon is invisible by definition. At 1.8 rad/s and 200 m/s one turn
  spanned ~700 m at 0.1 m amplitude — a ratio of 1:7000. Retained as a wake-space helix, off by
  default.

---

## 0.6.1 — The Above-200 m Fix

The bug that started this branch: trails produced a violent forward spike during high-G
manoeuvres, but only above roughly 200 m altitude.

### Fixed

* **Krakensbane / floating-origin frame mismatch.** `FloatingOrigin.setOffset()` moves
  *world-anchored* geometry by one offset and the vessel frame by another, and the mod was
  compensating with the wrong one. Trail vertices, line history and ribbon points are all stored
  in world space, so they must be shifted by `offsetVessel + nonFrame`, while anchor positions
  belonging to a loaded, unpacked, flying vessel shift by `offsetVessel` alone.

  The 200 m threshold was never about altitude: `Krakensbane.SafeToEngage()` gates the velocity
  frame on being clear of the ground, so below ~200 m the frame simply never engaged and the bug
  could not appear.

  Root-caused by decompiling KSP's `Assembly-CSharp.dll` with Mono.Cecil and reading the actual
  IL, rather than by guesswork.

* **Teleport guard rewritten** from a frame-time test to a distance test. Origin shifts are now
  compensated properly, so anything left is a real teleport (vessel switch, docking, kraken):
  the anchor moved further than its own Unity-space velocity can account for. The bound uses
  `rb_velocity`, which is the Krakensbane-relative velocity that actually carries the anchor
  through Unity world space, so it stays correct whether or not the velocity frame is engaged —
  unlike true surface velocity, which would flag every frame above the gate.

---

## 0.6.0 and earlier

See the repository history.
