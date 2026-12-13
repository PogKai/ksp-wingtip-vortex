# Design notes

Rationale for constants and rules that the code only names. Symbols: `b` span, `b0 = pi/4 * b`
the spacing of the rolled-up tip pair, `Gamma0 = L / (rho * V * b0)` its circulation,
`t0 = 2*pi*b0^2 / Gamma0` the characteristic wake time.

## Span scaling of the wake

- **Life** is multiplied by `(b / 16 m)^0.65`, never below 1 and never above 3. Visible condensation
  lasts longer behind a wider wing, but less than in proportion. Craft at or below the 16 m
  reference keep the look they had.
- **Tube width** per unit of strength is the larger of the older length-based curve and
  `0.021 * b`, capped at 2 m. With typical strengths of 0.5 to 1 this gives a visible radius of 1 to
  2 % of span, in line with tracer measurements of full-scale wakes (about 4 % of span in diameter).
  Below roughly 37 m of span the older curve still wins.
- **Head ramp**: the tube reaches full width over 40 % of the wake's length, divided by the life
  scale squared, so a long-lived wide wake is wide near the wing and not only far behind it.

## Sink

A pair carrying the craft's weight descends at `Gamma / (2*pi*b0)` with
`Gamma = m*g / (rho * V * b0)`, held between 0.2 and 4 m/s. Weight is used, not lift, because in a
turn the extra lift moves the pair sideways, not down. Each tube ring keeps the rate it was shed
with; near the ground the rate is cut by the same image-vortex factor that drives the outboard drift.
Sink applies in near-level flight only: full up to 1.5 g, fading to none at 3 g, and eased over a
second. In a tight loop the rate changed from ring to ring with speed and measured span, which drew
a zigzag tube.

The rate is scaled by the g-load up to 1, so wings carrying no weight shed a wake that does not
sink, and it is zero for a rocket. Near the ground it is also held to what would leave the wake
0.15 b0 above the surface at the end of a manoeuvre wake's life.

## Secondary surfaces

A secondary source (canard, second wing) shows by its own circulation relative to the
wing's: lift per metre of reach, counted only along the wing's lift direction. It starts to show at
5 % of the wing's value and is full at 25 %. A surface pushing against the wing stays dark.

A canard built onto the wing (joined to it through strakes or flaps) is split off as its own
station when it is hinged, its centre stands forward of the leading edge of the wing's wide panels
(those reaching at least 60 % of the wing's reach), and it reaches between 25 % and 80 % of the wing.
Fixed strakes and leading-edge flaps on the wing do not qualify.

A tailplane or stabiliser aft of the wing never gets a source; only a surface forward of the wing, or
an aft wing of at least 80 % of the main wing's reach, does. With FAR there is no per-part lift to
read, so the load gate is 1.

## Wake breakup

The tip pair's long-wave (Crow) instability: lateral amplitude `0.015 * b0 * exp(0.8 * t / t0)`,
wavelength `8 * b0`, capped at `0.25 * b0`, where the two tubes dim as they pinch. The growth rate
is held to 1.2 per second so a hard turn does not buckle at once. The displacement follows each
ring's stored inward direction, so the two tips move together. Rockets and secondary sources are
left out, as they are not a counter-rotating pair.

The offset is scaled by the contrail blend, so only the long-lived high-altitude wake breaks up. A
manoeuvre wake at low level stays smooth: with breakup on it, a hard low-speed pull drew visibly
wavy trails. An earlier rule that shortened the life of weakly condensed wake was removed for the
same reason: it thinned and dimmed manoeuvre trails that looked right before.

## Contrail build-up

Rocket fins and secondary surfaces draw through the trail path, which had no brightness ramp at the
surface, so a high-altitude trail started at full strength and read as engine plume. In the
contrail band the trail's brightness and width now build up over its first half second of age, so
the shape is the same at any speed (a length in metres is behind a fast rocket at once), and the
contrail's minimum brightness builds from zero through the bottom quarter of the band. All of it is
scaled by the contrail blend, so low-altitude trails are unchanged.

## Contrail tail

A contrail spreads to three times its width in the second half of its life while its brightness
fell only linearly, so the widest part was still plainly visible just before the end and the trail
read as a fat blob that stopped, most of all seen end-on from the aircraft. Manoeuvre wakes keep the hold-then-drop curve.

The tube is drawn additively, so on a bright daytime sky it reads full white until its alpha is
below roughly 0.08; a fade that only gets there near the end looks like a cut (seen in a
test flight at 800 m/s, where a square-law fade over the last 55 % left the trail white to its tip).
In the contrail band the fade therefore starts at 15 % of life (`contrailPeakFraction`) and falls as
the cube of the remaining life, which puts the visible thinning across about the middle 60 to 85 %
of the trail.

A distant tube thinner than a pixel is drawn widened to cover pixels, at unchanged brightness. Seen
from the aircraft looking back along a fast contrail (capped at 2.5 km, so three seconds long at
800 m/s) the far half stayed a full-bright line and then stopped. In the contrail band the fading
tail now loses brightness in proportion to that widening.

## Rocket fins

A rocket gets one source per fin in its aft ring, up to eight. With the aircraft limit of four, a
six-fin rocket drew trails from four fins and left two bare. Fin sources draw through the trail
renderer, not the ring tube, so the extra sources add no tube mesh.

## Wing in the aft quarter

The tail rule drops lifting surfaces in the craft's aft quarter when there are surfaces ahead of them.
On a long-nosed craft with its wing at the back (an SR-71 layout) that removed the outer wing panels
and the vortex started on an inboard part. An aft panel is now kept when it is joined to the surfaces
ahead and reaches further out than any of them: it continues the wing outward. A tailplane is
narrower than the wing ahead of it, so conventional craft are unaffected.

A joined foreplane must also be a live control surface. Elevons with every control axis ignored and
not deployed are used by builders as fixed leading-edge structure and are not a canard.

## Cost of secondary sources

A source the load gate holds dark sheds no rings; its tube mesh is cleared once and then skipped.
What remains each frame is its anchor and flow update, and one pass over the lifting parts of the
wing and the secondary surface to read their lift.

## Not done

- Condensation onset from humidity and pressure drop, in place of the g-load threshold.
- Wake rebound off the ground.
- Ice contrails as a separate effect from the tip tubes.
- Sources from spanwise loading (flap edges, strakes, leading-edge vortices) instead of geometry.

## Sensitivity sliders

Each slider (0 to 200 %) is a factor of 2^(s-1) on the load its effect reads: half at 0 %, double at
200 %. Wing vapor: applied to the measured load before the driver, so every vapor threshold moves
together. Vortices: the onset scale is divided by it, which moves the main and secondary gates alike.
Offline grids on four airframes (reference fighter, straight-wing, swept transport, delta) put first
wing vapor near 12, 8.5, 6, 4.2 and 3 g at 0, 50, 100, 150 and 200 %. A wider top end would show
vapor in ordinary turns. Vortex onset at sea level and 250 m/s runs 6 g, 3 g, 1.5 g at 0, 100, 200 %.

## Settings window tabs

The window shows one effect at a time (Vortices, Vapor, Contrails) under the shared Look presets,
since the three groups repeat the same dial names and are never adjusted together. A tab label
is greyed while its effect is switched off, so the state of the hidden tabs is
still visible. The tab area has a fixed height so the window does not resize between tabs. The
chosen tab is kept for the session and is not saved.

## Stacked wings (biplanes)

A second fixed wing standing clear above or below the main wing sheds its own tip pair, so a
biplane gets four wing sources (six with a canard pair). Source: the research report
`biplane-research-report.md` (NACA TR-445, NASA TM-78760, Prandtl TN-182).

Detection (`FindStack`, `StackPartner`), per side against the main-wing winner:
- a fixed lifting part, not a control surface and not on a servo or rotor branch;
- reach at least 0.55 of the winner's (`StackSpanRatio`): admits sesquiplanes, rejects inboard panels;
- chord overlap at least 0.45 of the longer chord (`StackChordOverlap`): canards and tandem wings
  stay with the fore/aft stations;
- lateral overlap at least half the narrower part (`StackLateralOverlap`): spanwise panels of one
  wing with dihedral do not overlap laterally, so they cannot pass;
- clear vertical gap between the two parts' exact mesh extents of at least
  max(0.35 m, 4 % of the span, 18 % of the shorter chord): clipped or layered skins fail.
Both sides must find a partner and agree on the two heights. After damage a side may keep one wing.

Load: each tier's share of the stack's lift is read from its own lifting modules (area share under
FAR or with no lift). A tier's onset uses g x share x (widest span / its span)^2, i.e. its
circulation over a core that scales with span: two equal wings each start at twice the craft's
onset load. Brightness is weighted by circulation share so two tips do not double the side.

Not done: the two trails on a side do not orbit or merge (the report puts merger at 13 spans or
more, often past the visible wake); closed box wings and triplanes are treated as two tiers or as
one wing; the wing vapor still measures one wing.

## Rolled root parts

A craft released from a carrier can have a root part lying on its side, so the root's right axis
is the craft's vertical. The root is treated as rolled when the lifting surfaces spread least along
its right (by a factor of 1.2 against both other axes). A wing is flat, so that axis is the
vertical; span against length is then settled by the control point's nose direction, because a
wide short craft has more part spread across its span than along its length.

## Measuring again at takeoff

A craft launched from the SPH can be measured the moment it unpacks, before its parts have their
final shape; a Su-57 read its fuselage at about half its real cross-section and kept it all flight.
The ground measurement is therefore replaced once the craft leaves the ground, from freshly read
meshes, on the background worker so the takeoff has no hitch.
