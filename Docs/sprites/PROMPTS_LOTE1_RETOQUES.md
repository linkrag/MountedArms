# Retoques do lote 1 (Gemini Web)

**Feito em 30/dez/2026** (menos o ZU-23-2, que o usuário preferiu não mexer). Mandava-se cada prompt **na mesma conversa** em que a imagem foi feita (ou anexe a imagem numa conversa nova) e salve em `_dev/gemini_pics` por cima, com o mesmo nome. As outras 15 imagens do lote ficam como estão; as proporções são corrigidas em `tools/gemini_sprites.py`.

## `colt_base`

Motivo: caixas de munição vistas de frente (tampa, fechos e frente à mostra), rodas com os raios aparecendo de lado, furo do garfo visto de frente.

```text
Edit the last carriage image. The two ammunition chests, the wheels and the center yoke are drawn from the front; redraw them as seen from DIRECTLY ABOVE, like a map or a plan view:
- Each ammunition chest: show ONLY its flat rectangular wooden lid, with two iron straps running across it and two small hinges on one edge. No front panel, no latches hanging down, no side visible.
- Each wheel: a wheel standing upright seen from above is just a straight narrow strip, the flat iron tire tread, with parallel straight sides and slightly rounded ends. No spokes, no curved rim, no inner side visible. The hub is a short cylinder crossing the middle of the strip.
- Center yoke: two short dark iron forks, one on each side of the center line, with a flat round pivot plate between them. Remove the round open hole that faces the viewer.
Keep the axle, the wooden trail, its iron end and the towing ring exactly where they are, with the same sizes.
Keep exactly the same art style, colors, dark outline, soft light and flat uniform magenta (#FF00FF) background. No text, no ground, no cast shadow. Square image, highest resolution available.
```

## `bushmaster_top`

Motivo: caixas de munição vistas de lado e deitadas ao longo do cano, sem a mira, cano um pouco curto.

```text
Edit the last image of the 30 mm gun turret. Strict view from DIRECTLY ABOVE, no side faces. Changes:
- Replace the two ammunition boxes with two closed rectangular armored magazine boxes seen only from above: one flat lid with bolts around the edge and one lifting handle. No latches or side panels visible. Each box has its LONG side ACROSS the gun (vertical in the image), about 2.3 times longer than wide, one box above and one below the cradle, touching it. The whole unit becomes about 60% as wide (top to bottom) as the gun is long.
- Add one electro-optical sight: a boxy green armored housing on the TOP side, between the cradle and the upper box, in front of it, seen from above, with a narrow dark blue-green window strip on its RIGHT edge.
- Make the slim barrel longer, so that about 72% of the total gun length is to the right of the center of the cradle drum.
Keep the receiver, cradle drum, side arms and muzzle brake as they are. The gun stays perfectly horizontal and points RIGHT.
Keep exactly the same art style, colors, dark outline, soft light and flat uniform magenta (#FF00FF) background. No text, no ground, no cast shadow. Square image, highest resolution available.
```

## `b8v20_top`

Motivo: casulo desenhado de lado: olhais e conector na borda de cima, texto legível.

```text
Edit the last image of the rocket pod. It is drawn from the side; it must be seen from DIRECTLY ABOVE:
- Move the two suspension lugs and the connector from the top edge of the pod to its CENTER LINE (the spine, halfway between the top and bottom edges of the pod). Seen from above, each lug is a small oval steel ring on a square bolted plate, and the connector is a small round cap. Nothing sticks out of the top edge of the pod anymore.
- The brightest highlight runs along the center line, getting darker equally toward the top and bottom edges.
- Remove the red text completely; leave one tiny plain red mark without letters.
Keep the pod shape, the parallel rocket tubes at the right end, the green yoke and all sizes and positions exactly the same.
Keep exactly the same art style, colors, dark outline, soft light and flat uniform magenta (#FF00FF) background. No text, no ground, no cast shadow. Square image, highest resolution available.
```

## `mlhs_top`

Motivo: braços do suporte vistos de lado (alavancas com eixo redondo).

```text
Edit the last image of the box rocket launcher. The support arms are drawn from the side; redraw them as seen from DIRECTLY ABOVE:
- Replace both arm mechanisms (the levers with round pivots above and below the box) with two simple identical yoke arms: each one is a plain flat tan rectangular bar, parallel to the box and touching its side, about 18% of the box length, with a short trunnion pin joining it to the box and two small bolts. No levers, no round discs facing the viewer. One arm on the top side and one on the bottom side, both at the middle of the box length.
- Keep the small sight box on the top side, but show only its flat roof, with a thin dark lens strip on its RIGHT edge.
Keep the launcher box, its rivets, the black line and the notched front edge exactly the same.
Keep exactly the same art style, colors, dark outline, soft light and flat uniform magenta (#FF00FF) background. No text, no ground, no cast shadow. Square image, highest resolution available.
```

## `ZU-23-2_top`

Motivo: (opcional, é do lote 2) quebra-chamas em cone e mira no centro.

```text
Edit the last image of the ZU-23-2 upper part, seen from DIRECTLY ABOVE. Changes:
- Replace the two cone-shaped muzzle ends with straight cylindrical flash hiders, only slightly wider than the barrels, with a few narrow slots.
- Move the optical sight from the center line to the gunner's LEFT side (toward the TOP of the image), in front of the upper seat. Fill the center with the plain green mount structure.
Keep everything else exactly the same: seats, pedals, ammunition boxes, ring, barrels, sizes and positions.
Keep exactly the same art style, colors, dark outline, soft light and flat uniform magenta (#FF00FF) background. No text, no ground, no cast shadow. Square image, highest resolution available.
```
