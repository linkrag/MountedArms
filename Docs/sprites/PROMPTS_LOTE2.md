# Prompts do lote 2: defesa aérea (Gemini Web)

Escrito em 30/dez/2026 a partir de `research.json` (`corrections` vale por cima de `weapons`), com as lições do lote 1. Imagens geradas em 31/dez, menos as do Leonidas.

> **Bofors 2 e 4, Stinger e Leonidas: use `PROMPTS_LOTE2_ZU.md`** (estrutura preferida pelo usuário em 31/dez).

## Como usar
1. Siga a ordem do arquivo: topo, depois base **na mesma conversa**. Uma conversa por arma, com uma exceção: Avenger e Stinger entram na do Iron Beam. Não anexe nada.
2. Salve em `_dev/gemini_pics` com o nome do título (tamanho cheio).
3. Antes de seguir para a base, passe a lista **Conferir**. Peça desenhada de lado: use a correção abaixo. Só comprimento, escala ou centro errado: deixe, o script corrige.
4. ZU-23-2: já pronta (`ZU-23-2_top.jpeg`, `ZU-23-2_base.jpeg`), usar como está.

| Conversa | Arquivos |
|---|---|
| 1 | `phalanx_top`, `phalanx_base` |
| 2 | `goalkeeper_top`, `goalkeeper_base` |
| 3 | `bofors_twin_top`, `bofors_twin_base` |
| 4 | `bofors_quad_top`, `bofors_quad_base` |
| 5 | `ironbeam_top`, `ironbeam_base`, `avenger_top`, `avenger_base`, `stinger_item` |
| 6 | `leonidas_top`, `leonidas_base` |
| 7 (teste) | `leonidas_top_alpha.png` |

### Se sair vista de lado ou em perspectiva
Cole na mesma conversa. Se falhar duas vezes, gere do zero em conversa nova.

```text
Edit the last image. Some parts are drawn from the side or from the front. Redraw only those parts as seen from DIRECTLY ABOVE, like a roof plan, exactly as my data sheet describes them: a box shows only its flat lid; an upright plate, ring or disc is seen edge-on, as a thin strip; an opening that faces forward is only a thin line on the right edge. No front or side faces visible anywhere.
Keep everything else exactly the same: the parts that are already correct, their sizes and positions, the direction, the art style, colors, dark outline, soft light and the flat uniform magenta (#FF00FF) background. No text, no ground, no cast shadow. Square image, highest resolution available.
```

### Se o filtro barrar
O TOW só passou quando foi pedido junto com outra imagem; a causa não é conhecida, então isto reduz o risco, não garante. Por isso o Avenger e o Stinger vêm depois de duas imagens já aceitas. Se mesmo assim um deles for recusado:
1. Mande o mesmo prompt mais uma vez (a recusa varia de uma tentativa para outra).
2. Peça duas imagens numa mensagem só: cole o texto abaixo e, em seguida, o prompt barrado e o da `avenger_base` (se a base já existe, o da `ironbeam_base`).

```text
Generate TWO separate images in this reply, for the same set of 2D game sprites. They are air defense turrets and equipment for a top-down colony-building game: exterior only, no people, no action. Make one image for each of the two descriptions below, both in the same art style.
```

3. Continuou recusando: pule e me avise; desenho por script.

## Phalanx Mk 15 Block 1B

Conversa 1. Medidas em fração do diâmetro do domo (não achamos o valor em mm; margem de uns 15%).

### 1. `phalanx_top.jpeg`

```text
First, search the web for real reference photos and technical drawings of the Mk 15 Phalanx CIWS Block 1B. Most photos are taken from the side or the front: use them for details and colors, never for the camera angle. Then generate the image.

Image: a sprite for a top-down 2D colony-building game, exterior only, showing ONLY the rotating upper part of the mount, without its deck base. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. It is perfectly horizontal and its front points to the RIGHT edge of the image. The weapon's left side is toward the TOP edge and its right side is toward the BOTTOM edge. The whole object fits in the image, centered, its longest dimension using about 90% of the image.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- The biggest shape is a plain WHITE DOME: from above, a perfect smooth white circle in the middle of the unit. Its diameter is D, about half of the overall width. Shade it as a dome: soft highlight, slightly darker rim. No hub, no rings, no dish.
- To the right of the dome, on the center line, a SLIM bundle of six barrels. From above it shows three thin parallel dark barrels. The bundle is only 0.18 D wide and its tip is 0.9 D beyond the dome edge. A perforated clamp covers its last quarter.
- Between dome and barrels, an open X-braced grey gun frame, 1.1 D wide at the dome and tapering to a round collar at the barrels. It shows only for about 0.25 D in front of the dome.
- Under that frame, a dark crescent: the front of the ammunition drum with its black chain-like feed chute.
- Two haze-grey side arms flank the dome, one toward the TOP edge and one toward the BOTTOM edge. From above each is a long flat block, 1 D long (left to right) and 0.5 D wide, with chamfered corners, an access panel and small steps. Overall width across both arms: 2 D.
- On the TOP side only, a white camera ball (0.35 D) on a bracket, clearly visible over the top arm and reaching its outer edge. Its dark lens is a thin dark sliver on its RIGHT edge.
- At the left end, a small open electronics bay, almost hidden by the dome.
- Colors: dome and camera white RGB (238,240,240); arms and frame haze grey (125,134,142); barrels gunmetal (55,58,62).

Do NOT draw: a radar dish, thick barrels, holes at the muzzle, a second camera on the bottom side, the deck base.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- Domo branco liso, sem anel nem miolo, com cerca de metade da largura total.
- Feixe de canos fino: perto de 1/5 do domo. Se só o comprimento sair errado, o script corrige.
- Câmera **só em cima** (lado esquerdo da arma), com a lente na borda direita.
- Braços vistos como blocos planos; se aparecer a lateral alta deles, está de lado.

### 2. `phalanx_base.jpeg`

```text
Now search for reference photos of the deck mounting of the Mk 15 Phalanx CIWS and generate a second, separate image in exactly the same style as the previous one.

Image: a sprite for a top-down 2D colony-building game, showing ONLY the empty deck base of the mount. This is the static part, seen empty, without the weapon. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. The front points to the TOP edge of the image. The point where the weapon rotates is at the exact center of the image. The whole object fits in the image with a small margin.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- A square flat deck frame with cut corners, haze grey, with a line of bolts along the edge.
- Four round dark shock mounts, one near each corner: from above, simple dark discs with a bolt in the middle.
- In the exact center, a round flat turntable ring; its diameter is 78% of the width of the square frame. Smooth grey plate inside the ring, with a few bolts and one round cable opening.
- Colors: haze grey RGB (125,134,142), light edges (150,158,164), dark parts (88,96,104).

Do NOT draw: an octagonal platform, ammunition cans, steps, a ship, the gun, the dome.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- Quadrado de cantos cortados com anel redondo centrado; nada de octógono.
- Quatro amortecedores redondos, sem latas de munição.

## Goalkeeper SGE-30

Conversa 2. Largura e comprimento da torre em mm não foram encontrados; as proporções vêm de fotos (margem de uns 20%).

### 3. `goalkeeper_top.jpeg`

```text
First, search the web for real reference photos and technical drawings of the Thales Goalkeeper SGE-30 CIWS. Most photos are taken from the side or the front: use them for details and colors, never for the camera angle. Then generate the image.

Image: a sprite for a top-down 2D colony-building game, exterior only, showing ONLY the rotating turret, without its deck ring. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. It is perfectly horizontal and its front points to the RIGHT edge of the image. The weapon's left side is toward the TOP edge and its right side is toward the BOTTOM edge. The whole object fits in the image, centered, its longest dimension using about 90% of the image.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- Two light grey armored cabins side by side, one toward the TOP edge and one toward the BOTTOM edge, with an open slot between them along the center line. From above each cabin is a flat roof panel with a darker sloped strip on its right and outer edges. The two cabins together form a block slightly longer (left to right) than wide.
- The gun lies in the slot and points RIGHT. Its muzzle is ahead of the cabins by about 0.8 of the length of the cabin block.
- Visible gun, from the cabins to the muzzle: first half, an X-braced cradle that narrows to a round collar; second half, a slim bundle of seven bare barrels (from above, three or four thin parallel dark barrels) ending in a thick dark muzzle clamp.
- The tracking antenna stands over the center of the turret, between the cabins, and faces RIGHT. From above it is seen EDGE-ON: a thin pale grey lens shape standing across the gun (long axis top to bottom), slightly bulging to the right, its front about level with the front of the cabins. A dark electronics block is just left of it, with a small camera box on top.
- The search radar is at the REAR (left end): one long NEAR-BLACK horizontal cylinder with rounded ends and a clamp ring near each end, lying across the turret (long axis top to bottom). It is about 7 times longer than thick, and twice as long as the tracking antenna. The mast that holds it is at the TOP-LEFT corner.
- On the outer edge of the BOTTOM cabin, a shallow rounded bulge (a domed cover seen edge-on).
- Colors: light grey RGB (178,186,192), sloped strips (140,148,155), search radar (45,48,54), tracking antenna (205,208,206), barrels (62,64,68).

Do NOT draw: a round dish facing the viewer, a white dome, one single box-shaped turret, ammunition boxes on the sides, holes at the muzzle.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- Cilindro preto atravessado **atrás** (à esquerda da imagem). É a marca da arma.
- Antena de rastreio de perfil, fina, no **centro** da torre. Disco redondo de frente para você = errado.
- Duas cabines com fenda no meio, e não uma caixa só.
- Metade do canhão visível é cano nu; a outra metade, berço em X.

### 4. `goalkeeper_base.jpeg`

```text
Now search for reference photos of the round deck ring of the Goalkeeper CIWS and generate a second, separate image in exactly the same style as the previous one.

Image: a sprite for a top-down 2D colony-building game, showing ONLY the empty round deck ring of the mount. This is the static part, seen empty, without the weapon. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. The front points to the TOP edge of the image. The point where the weapon rotates is at the exact center of the image. The whole object fits in the image with a small margin.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- Concentric circles centered in the image: a flat outer flange with evenly spaced bolts; a conical grey collar (from above, a smooth shaded ring); a thin dark gap; a flat round turntable plate in the middle.
- Six small lifting eyes on the outer flange: from above, each one is a short thick bar.
- One round cable opening in the turntable plate.
- Colors: light grey RGB (178,186,192), shade (140,148,155), dark gap (45,48,54).

Do NOT draw: an octagon, a square platform, steps, a ship, the cabins, the gun.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- Só círculos concêntricos, centrados. Sem octógono e sem degrau.

## Bofors 40 mm duplo (Mk 1)

Conversa 3.

### 5. `bofors_twin_top.jpeg`

```text
First, search the web for real reference photos and technical drawings of the US Navy 40 mm Bofors twin mount Mark 1. Most photos are taken from the side or the front: use them for details and colors, never for the camera angle. Then generate the image.

Image: a sprite for a top-down 2D colony-building game, exterior only, showing ONLY the rotating upper part of the twin mount: guns, seats and loaders' platform, without the fixed base ring. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. It is perfectly horizontal and its front points to the RIGHT edge of the image. The weapon's left side is toward the TOP edge and its right side is toward the BOTTOM edge. The whole object fits in the image, centered, its longest dimension using about 90% of the image.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- TWO parallel guns on the center line, ALMOST TOUCHING: the distance between their axes is only 6.5% of the gun length, so both guns together form one narrow band about 12% as wide as it is long. Only a thin dark gap separates them. Nothing fits between them.
- Each gun, from the RIGHT end (muzzle) to the left, in fractions of the gun length: a short cone-shaped flash hider of bright LIGHT STEEL, widest at the muzzle (0.08); a smooth light grey water jacket (0.28); a fat BLACK coil spring with about 10 coils, clearly fatter than the jacket (0.17); then the grey breech casing with a small lever on its top cover.
- The muzzles are at the right end of the image. The gun breeches are over the middle of the carriage, which fills the left half.
- On top of each breech, near the rear, two upright black clip guides holding brass cartridges. From above only the uppermost cartridge is visible: a short brass bar parallel to the barrel.
- The two operators' seats are OUTSIDE the guns: one round metal seat toward the TOP edge, one toward the BOTTOM edge, both empty. In front of each seat (to its right) are two small foot pedals and a thin arm that reaches forward with a ring sight; the upright ring is seen edge-on, as a thin short line.
- On the BOTTOM side, between guns and seat, a grey gearbox and a cylindrical electric motor. Curved hoses loop from the breeches to both sides.
- At the left end, a flat loaders' platform of dark tread plate across the full width, edged by a pipe handrail that looks like one thin line.
- Colors: naval haze grey RGB (138,146,150), light (168,175,178), springs and clip guides black (32,33,36), flash hiders light steel (175,178,178), tread plate (80,86,92), brass (190,150,62).

Do NOT draw: a seat or a sight between the guns, widely separated guns, olive green paint, black flash hiders, wheels, people.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- Canos quase encostados. Se vierem afastados, peça de novo (o script estica faixas inteiras, não aproxima canos).
- Bancos **fora**, um em cima e um embaixo; nada entre os canos.
- Mola preta mais grossa que a camisa do cano; quebra-chamas claros em cone.
- Cinza naval, não verde.

### 6. `bofors_twin_base.jpeg`

```text
Now search for reference photos of the base ring of the US Navy 40 mm Bofors twin mount and generate a second, separate image in exactly the same style as the previous one.

Image: a sprite for a top-down 2D colony-building game, showing ONLY the empty fixed base. This is the static part, seen empty, without the weapon. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. The front points to the TOP edge of the image. The point where the weapon rotates is at the exact center of the image. The whole object fits in the image with a small margin.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- A flat square light grey concrete pad with slightly worn edges.
- On it, centered, a round haze-grey steel base ring with evenly spaced bolts; its diameter is about 75% of the pad width.
- Inside, a slightly smaller toothed training ring, and a flat round plate in the middle.
- Colors: haze grey RGB (138,146,150), dark (95,103,108), concrete (150,150,145).

Do NOT draw: clip racks, ammunition, wheels, legs, the guns, seats.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- Anel redondo centrado sobre laje quadrada, sem munição solta.

## Bofors 40 mm quádruplo (Mk 2)

Conversa 4 (nova: a do duplo puxaria o desenho para dois canos). Na escala real o topo tem uns 3,8 x 3,3 m e cobre quase toda a base 3x3: a parede do anel de proteção vai aparecer mais nos cantos.

### 7. `bofors_quad_top.jpeg`

```text
First, search the web for real reference photos and technical drawings of the US Navy 40 mm Bofors quad mount Mark 2, including the near-overhead 1944 photo taken aboard USS New Jersey. Most photos are taken from the side or the front: use them for details and colors, never for the camera angle. Then generate the image.

Image: a sprite for a top-down 2D colony-building game, exterior only, showing ONLY the rotating upper part of the quad mount: guns, shield, seats and loaders' platform, without the fixed base. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. It is perfectly horizontal and its front points to the RIGHT edge of the image. The weapon's left side is toward the TOP edge and its right side is toward the BOTTOM edge. The whole object fits in the image, centered, its longest dimension using about 90% of the image.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- FOUR parallel guns arranged as TWO TIGHT PAIRS with a wide empty space between the pairs. One pair is toward the TOP edge, the other toward the BOTTOM edge, symmetrical about the center line.
- Spacing, in fractions of the gun length: inside a pair, the two gun axes are only 0.065 apart (almost touching); from the center of one pair to the center of the other, 0.40. The complete mount is about 0.85 as wide as it is long.
- Each gun, from the RIGHT end (muzzle) to the left, in fractions of the gun length: a short cone-shaped flash hider of bright LIGHT STEEL, widest at the muzzle (0.08); a smooth light grey water jacket (0.28); a fat BLACK coil spring with about 10 coils, clearly fatter than the jacket (0.17); then the grey breech casing with a small lever on its top cover.
- Behind the breeches (to their left), one sloped grey box cover per pair, spanning both guns of the pair: from above, a plain rectangle.
- Upright shield plates stand across the mount, in line with the springs. Seen from above they are EDGE-ON, just narrow grey strips running top to bottom: one between the pairs, one outside each pair, and one angled piece at each outer end, with gaps where the guns pass.
- The space between the pairs is an open, EMPTY floor of dark tread plate.
- The two operators' seats are at the OUTER ends: one round metal seat at the far TOP side, one at the far BOTTOM side, both empty. A thin tube with a ring sight reaches from each pair toward the seat; the ring is seen edge-on, as a short line.
- Curved hoses loop on both sides of each pair. At the left end, a full-width loaders' platform of tread plate, edged by a pipe handrail that looks like one thin line.
- Colors: naval haze grey RGB (138,146,150), light (172,178,181), springs black (30,31,34), flash hiders light steel (175,178,178), floor (72,78,84).

Do NOT draw: four evenly spaced barrels, a seat or a sight in the center, the front face of the shield, olive green paint, people.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- **Dois pares** bem juntos com vão largo; quatro canos igualmente espaçados = refazer.
- Centro vazio, bancos nas pontas de fora.
- Escudo como tira fina; se der para ver a chapa de frente, está de lado.
- Quebra-chamas claros, molas pretas.

### 8. `bofors_quad_base.jpeg`

```text
Now search for reference photos of the circular gun tub around a US Navy 40 mm Bofors quad mount and generate a second, separate image in exactly the same style as the previous one.

Image: a sprite for a top-down 2D colony-building game, showing ONLY the empty circular gun position. This is the static part, seen empty, without the weapon. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. The front points to the TOP edge of the image. The point where the weapon rotates is at the exact center of the image. The whole object fits in the image with a small margin.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- A square dark grey steel deck plate that fills most of the image.
- On it, a large circle: the low round wall of the gun tub. From above the wall is only a narrow ring, as wide as 3% of the image. Its diameter is about 95% of the plate width.
- Along the INSIDE of the wall, short groups of brass cartridges in racks, with regular gaps, forming a dotted brass ring.
- In the center, a round bolted base ring, about 55% of the plate width, with a smaller toothed training ring inside it.
- Colors: haze grey RGB (138,146,150), deck (92,100,106), brass (190,150,62).

Do NOT draw: the outer or inner side of the wall, an armored square turret, the guns, seats, a ship.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- Parede = anel fino; se aparecer altura, está em perspectiva.
- Munição só na face de dentro do anel.

## Iron Beam (Or Eitan)

Conversa 5. **Deixe esta conversa aberta: o Avenger continua nela.** Só há fotos de frente; o topo e a traseira são inferidos.

### 9. `ironbeam_top.jpeg`

```text
First, search the web for real reference photos and technical drawings of the Rafael Iron Beam (Or Eitan) beam director. Most photos are taken from the side or the front: use them for details and colors, never for the camera angle. Then generate the image.

Image: a sprite for a top-down 2D colony-building game, exterior only, showing ONLY the rotating beam director, without the container it stands on. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. It is perfectly horizontal and its front points to the RIGHT edge of the image. The weapon's left side is toward the TOP edge and its right side is toward the BOTTOM edge. The whole object fits in the image, centered, its longest dimension using about 90% of the image.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- A compact, blocky, sand-tan machine, almost square from above, slightly longer (left to right) than wide. W is its overall width (top to bottom).
- The big main optic faces RIGHT, so its glass is NOT visible as a circle. From above you see only the top of a short, wide barrel sticking out at the right end, 0.41 W wide, with a black rim with small silver bolts and a very thin teal line of glass at its extreme right edge.
- A smaller black-rimmed optic barrel, 0.18 W wide, also facing RIGHT, sits on top of the main barrel's shoulder on the BOTTOM side, overlapping about a quarter of the main barrel's width. Dark glass, again only a thin line.
- Behind them (to the left), the optical head: a block with chamfered corners and one flat stepped cover plate with screws, 0.43 W wide.
- BOTTOM side: an upright support seen from above as a narrow tan block, with a short silver bar on its outer edge (a trunnion disc seen edge-on), a small hand crank, and a BLACK SEGMENTED CABLE CHAIN running straight left to right over it, like a flat black ladder strip.
- TOP side: a plainer tan box-shaped support with one loose black cable.
- Left end: a flat cover and a bundle of black cables.
- Colors: sand tan RGB (172,144,104), light (200,172,130), shade (128,105,74), black (34,34,36), silver (176,178,176), glass teal (38,150,160).

Do NOT draw: a round lens facing the viewer, a glowing light, a laser beam, a long gun barrel, white paint, the container.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- Nenhuma lente redonda virada para você: só um fio azul-esverdeado na borda direita.
- Óptica pequena e esteira preta **embaixo** (lado direito da arma).
- Bege-areia, sem brilho nem raio.

### 10. `ironbeam_base.jpeg`

```text
Now search for reference photos of the container roof under the Rafael Iron Beam beam director and generate a second, separate image in exactly the same style as the previous one.

Image: a sprite for a top-down 2D colony-building game, showing ONLY a square section of the container roof. This is the static part, seen empty, without the weapon. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. The front points to the TOP edge of the image. The point where the weapon rotates is at the exact center of the image. The whole object fits in the image with a small margin.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- A square flat olive-tan metal roof panel with parallel cross ribs.
- A thin tubular guard rail runs along the edges, held by small clamps: from above it is a single thin line just inside the border.
- In the exact center, a round dark turntable collar with bolts, about 50% of the panel width.
- One lifting eye at each corner: from above, a small thick bar on a square plate.
- Colors: olive tan RGB (128,114,74), dark (92,82,54), collar (60,58,50).

Do NOT draw: blue lights, coolant ports, the side walls or doors of the container, a truck, the beam director.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- Painel de teto plano, sem paredes nem portas.
- Corrimão como linha fina na borda; colar redondo no centro.

## Avenger AN/TWQ-1 (torre desmontada) e míssil Stinger

**Continue na conversa 5**, depois das duas imagens do Iron Beam (prevenção contra o filtro; ver "Se o filtro barrar"). São as armas do lote com mais chance de recusa.

### 11. `avenger_top.jpeg`

```text
First, search the web for real reference photos and technical drawings of the AN/TWQ-1 Avenger air defense turret, shown dismounted. Most photos are taken from the side or the front: use them for details and colors, never for the camera angle. Then generate the image.

Image: a sprite for a top-down 2D colony-building game, exterior only, showing ONLY the rotating turret by itself, dismounted, without any vehicle. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. It is perfectly horizontal and its front points to the RIGHT edge of the image. The weapon's left side is toward the TOP edge and its right side is toward the BOTTOM edge. The whole object fits in the image, centered, its longest dimension using about 90% of the image.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- The plan is nearly square: 2.20 m long (left to right) by 2.16 m wide.
- CENTER: the operator's cab, 0.45 of the overall width, with straight riveted sides. Its front half (right) is one large sloping dark-tinted canopy with a heavy frame. Its rear half (left) is a flat roof with equipment boxes. The cab is empty.
- OUTER EDGES: one long closed rectangular launcher pod along the TOP edge and an identical one along the BOTTOM edge. Each is 0.19 of the overall width and 0.72 of the overall length, with a small gap to the cab, joined to it by one short arm at mid-length.
- Each pod shows only its SMOOTH CLOSED ROOF: camouflage paint, one lengthwise seam, rivets, chamfered corners. The tubes open on the upright front face, so they are not visible; only a thin black strip marks the right end of each pod.
- BOTTOM side only: a slim machine-gun barrel, partly hidden under the inner edge of the bottom pod, pointing RIGHT and reaching a little beyond the pod.
- TOP side only: a small dark sensor box, partly hidden under the inner edge of the top pod, near its right end; its window is a thin line on the right edge.
- Colors: NATO three-tone camouflage in green RGB (80,96,62), brown (104,78,64) and black (42,44,46); canopy blue-grey (70,84,98).

Do NOT draw: circles or tubes on top of the pods, flying missiles, smoke, a truck or any vehicle, wheels, a person in the cab.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- Teto dos casulos **liso**, sem círculos.
- Casulos nas bordas de fora, mais estreitos que a cabine.
- Metralhadora só embaixo; caixa de sensores só em cima. Se vierem trocadas, espelhe na vertical em vez de gerar de novo.
- Nenhum pedaço de Humvee.

### 12. `avenger_base.jpeg`

```text
Now search for reference photos of the turret ring under the AN/TWQ-1 Avenger turret and generate a second, separate image in exactly the same style as the previous one.

Image: a sprite for a top-down 2D colony-building game, showing ONLY a plain ground platform with the empty turret ring. This is the static part, seen empty, without the weapon. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. The front points to the TOP edge of the image. The point where the weapon rotates is at the exact center of the image. The whole object fits in the image with a small margin.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- A flat square riveted steel plate lying on the ground, dark olive green, with a simple reinforced border.
- In the exact center, a round turret ring with bolts, about 65% of the plate width, with a flat dark plate inside it.
- In the lower left corner of the plate, one closed rectangular battery box: from above only its flat lid with a handle, joined to the ring by a black cable.
- Colors: green RGB (80,96,62), dark (50,58,42), black (42,44,46).

Do NOT draw: a vehicle, a truck bed, wheels, an octagon, the turret, launcher pods.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- Placa no chão, sem carroceria. (A base real em terra não foi vista em foto: é nossa solução.)

### 13. `stinger_item.jpeg`

```text
Now search for reference photos of the FIM-92 Stinger launch tube, and generate another separate image in exactly the same style as the previous one.

Image: an inventory item icon for a top-down 2D colony-building game, exterior only: ONE single closed launch tube lying flat on its side, with its sight, seen from directly above. No perspective, no tilt. It is perfectly horizontal and its front points to the RIGHT edge of the image. The whole object fits in the image, centered, using about 90% of its width.

Follow this data sheet; where a photo is ambiguous, the sheet wins:
- One long, straight, SLIM tube, very dark olive drab: the tube diameter is about 8% of the total length.
- RIGHT end (front): a short round cap wider than the tube, about 2.1 tube diameters. From above it is a short upright rectangle with rounded corners, dull olive.
- LEFT end (rear): a black cap, a little smaller than the front one, about 1.7 tube diameters.
- Two or three darker wrap bands around the tube near the front, one near the rear, and a faint lengthwise seam.
- Along the TOP edge of the front (right) half: a slim black sight bar, 0.3 of the total length, raised on two small feet, with a small hinged piece at its left end.
- Colors: tube RGB (62,64,46), highlight (92,94,68), front cap (84,82,58), black parts (28,28,30).

Do NOT draw: a pistol grip, a trigger, a square antenna, a visible missile, a second tube, open tube ends facing the viewer.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- Tubo fino, com as duas pontas alargadas e a da **direita maior**.
- Mira preta na metade da frente, sem punho nem gatilho.
- É a única imagem do lote em que o objeto está deitado de lado; aqui, ver a mira de perfil é o certo.

## Leonidas (micro-ondas)

Conversa 6. Toda a proporção vem de um único render do fabricante (margem de uns 20%).

### 14. `leonidas_top.jpeg`

```text
First, search the web for real reference photos and technical drawings of the Epirus Leonidas high-power microwave system. Most photos are taken from the side or the front: use them for details and colors, never for the camera angle. Then generate the image.

Image: a sprite for a top-down 2D colony-building game, exterior only, showing ONLY the rotating upper part: the antenna panel and the equipment frame behind it. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. It is perfectly horizontal and its front points to the RIGHT edge of the image. The weapon's left side is toward the TOP edge and its right side is toward the BOTTOM edge. The whole object fits in the image, centered, its longest dimension using about 90% of the image.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- P is the width of the big panel, measured top to bottom in the image.
- RIGHT end (front): one large, flat, SMOOTH, featureless dark panel, standing up and leaning slightly backward (to the left). Because it is almost upright, from above it is strongly foreshortened: a strip P tall (top to bottom) and only about 0.28 P wide (left to right), with rounded corners and a slim raised border.
- At the extreme right, the lower lip of the panel box: a very thin strip with three small dark vents.
- On the left side of the panel strip, its upper edge: the brightest line of the sprite, with a small lifting lug at each end, then a narrow dark shadow line on the machine itself.
- Behind the panel (to the left), a low equipment frame about 1.4 P long: two long perforated side rails running left to right, one toward the TOP edge and one toward the BOTTOM edge, each with a row of small bolt holes and a rounded hinge plate at the panel end.
- Between the rails, four or five dark rectangular electronics boxes of different sizes, seen as flat lids, with a few cables.
- The frame is as wide as the panel or slightly narrower.
- Colors: black-green body RGB (38,43,42) with clearly lighter edges (66,73,71) so it stays readable; panel slightly smoother grey (50,53,53).

Do NOT draw: slots or a grille on the panel, the full front face of the panel, any glow or light, a dish antenna, a gun barrel, a trailer, wheels, letters or logos.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- Painel à direita como **faixa estreita** e lisa. Se der para ver a face inteira, está de frente.
- Dois trilhos furados com caixas no meio, atrás do painel.
- Sem brilho e sem ranhuras; bordas claras o bastante para ler em chão escuro.

### 15. `leonidas_base.jpeg`

```text
Now search for reference photos of the platform and outriggers of the Epirus Leonidas system and generate a second, separate image in exactly the same style as the previous one.

Image: a sprite for a top-down 2D colony-building game, showing ONLY the empty ground platform. This is the static part, seen empty, without the weapon. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. The front points to the TOP edge of the image. The point where the weapon rotates is at the exact center of the image. The whole object fits in the image with a small margin.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- A flat rectangular dark platform, longer (top to bottom) than wide, about 1.6 to 1, standing directly on the ground.
- In the exact center, a round turntable ring with bolts, almost as wide as the platform, with a flat dark plate inside it.
- Four outrigger jacks, one just outside each corner: from above, a short arm ending in a round flat foot pad.
- Small round tie-down points in a row along the two long edges.
- Colors: black-green RGB (38,43,42) with lighter edges (66,73,71); foot pads (90,96,94).

Do NOT draw: wheels, tires, a tow bar, a truck, cooling fins, a mast, the antenna panel.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Background: perfectly flat uniform magenta (#FF00FF), also visible through any opening. No ground, no cast shadow, no people, no text labels, no watermark. Square image, highest resolution available.
```

**Conferir:**
- Anel giratório no centro e quatro sapatas redondas nos cantos.
- Sem rodas nem engate (regra do módulo no chão).

## Teste de fundo transparente: Leonidas

Por que ela: é a mais escura do lote, onde a franja rosa do magenta mais aparece, e tem silhueta simples. Faça **depois** do prompt 14, em **conversa nova** (não misture com pedido de magenta). A versão com magenta continua sendo a oficial, então o teste não atrasa o lote.

### Teste. `leonidas_top_alpha.png`

```text
First, search the web for real reference photos and technical drawings of the Epirus Leonidas high-power microwave system. Most photos are taken from the side or the front: use them for details and colors, never for the camera angle. Then generate the image.

Image: a sprite for a top-down 2D colony-building game, exterior only, showing ONLY the rotating upper part: the antenna panel and the equipment frame behind it. Camera: exactly overhead, looking straight down, strict orthographic plan view, like a roof plan. Only surfaces that face upward are visible; upright faces are seen edge-on, as thin lines. No perspective, no tilt. It is perfectly horizontal and its front points to the RIGHT edge of the image. The weapon's left side is toward the TOP edge and its right side is toward the BOTTOM edge. The whole object is centered, its longest dimension using about 80% of the image.

Follow this data sheet, which describes each part as it looks from above; where a photo is ambiguous, the sheet wins:
- P is the width of the big panel, measured top to bottom in the image.
- RIGHT end (front): one large, flat, SMOOTH, featureless dark panel, standing up and leaning slightly backward (to the left). Because it is almost upright, from above it is strongly foreshortened: a strip P tall (top to bottom) and only about 0.28 P wide (left to right), with rounded corners and a slim raised border.
- At the extreme right, the lower lip of the panel box: a very thin strip with three small dark vents.
- On the left side of the panel strip, its upper edge: the brightest line of the sprite, with a small lifting lug at each end, then a narrow dark shadow line on the machine itself.
- Behind the panel (to the left), a low equipment frame about 1.4 P long: two long perforated side rails running left to right, one toward the TOP edge and one toward the BOTTOM edge, each with a row of small bolt holes and a rounded hinge plate at the panel end.
- Between the rails, four or five dark rectangular electronics boxes of different sizes, seen as flat lids, with a few cables.
- The frame is as wide as the panel or slightly narrower.
- Colors: black-green body RGB (38,43,42) with clearly lighter edges (66,73,71) so it stays readable; panel slightly smoother grey (50,53,53).

Do NOT draw: slots or a grille on the panel, the full front face of the panel, any glow or light, a dish antenna, a gun barrel, a trailer, wheels, letters or logos.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline around every part, light wear, no heavy rust, soft even light from directly above. Isolated on a transparent background, crisp edges, generous margin on all sides, no cast shadow, keep the gaps between the parts transparent. No people, no text labels, no watermark. Square PNG image, highest resolution available.
```

**Conferir:**
- Baixe em tamanho cheio e **não converta**: precisa continuar `.png`.
- Abra sobre um fundo colorido: quadriculado **desenhado** na imagem = falhou.
- Mande mesmo se falhar; eu meço o alfa no arquivo. Se passar, adapto o `gemini_sprites.py` (hoje só lê `.jpeg` com magenta) e o lote 3 já sai transparente.

## Texturas que cada arma usa hoje (conferido nos Defs)
Topo = `graphicData` da arma em `1.6/Defs/Weapons.xml`; base e ícone = prédio em `1.6/Defs/Buildings.xml`. Tudo em `1.6/Textures/MountedArms/`. A camada CE não troca a textura das torretas. O ícone é montado pelo script a partir de base + topo.

| Prédio | Textura (`_Top`, `_Base`, `_Icon`) | Casas | Base / topo (drawSize) | Imagens novas |
|---|---|---|---|---|
| `MA_Turret_CIWS_Vulcan` | `CIWS` | 2x2 | 2 / 2,06 | `phalanx_*` |
| `MA_Turret_Goalkeeper` | `Goalkeeper` | 2x2 | 2 / 2,06 | `goalkeeper_*` |
| `MA_Turret_Bofors_Twin` | `BoforsTwin` | 2x2 | 2 / 2,24 | `bofors_twin_*` |
| `MA_Turret_Bofors_Quad` | `BoforsQuad` | 3x3 | 3 / 2,19 | `bofors_quad_*` |
| `MA_Turret_Avenger` | `Avenger` | 2x2 | 2 / 2,40 | `avenger_*` |
| `MA_Turret_LaserCIWS` | `LaserCIWS` | 2x2 | 2 / 2,38 | `ironbeam_*` |
| `MA_Turret_Microwave` | `Microwave` | 2x2 | 2 / 2,62 | `leonidas_*` |
| `MA_Ammo_FIM92_Stinger` (item, só CE) | `Stinger_Item` | – | – | `stinger_item` |

O míssil do Stinger **em voo** usa a textura do jogo (`Things/Projectile/Rocket_Big`), com e sem CE; não faz parte deste lote.

## Descrições que contradizem a arma real (nada alterado ainda)
| Onde | Hoje | Arma real | Sugestão |
|---|---|---|---|
| Bofors duplo: `Buildings.xml` (vanilla) e `MountedArms_CE.xml` (CE) | "The gunner sits between the guns" | Os canos ficam a 243 mm um do outro; os operadores sentam **fora**, um de cada lado | "Its operators sit on either side of the guns" |
| Emissor do Leonidas: `Weapons.xml`, `MA_Gun_Microwave` | "burns out electronics" | Contradiz o próprio mod: o pulso só **atordoa** (texto do prédio) | "disables electronics" |
| Avenger sem CE: `Buildings.xml` | "Fires pairs of light guided missiles at long range", contra alvos no chão | O Stinger é antiaéreo; com CE o texto já diz que não ataca o chão | Escolha de jogo: manter |
| Avenger, com e sem CE | Não cita a metralhadora M3P | A torre real tem uma .50 à direita, que vai aparecer no sprite sem atirar | Manter, ou citar como decorativa |

- A frase do assento veio do pedido original do Bofors (`Docs/DECISIONS.md`); vale para os dois, mas só a descrição do duplo a repete.
- `README.md` diz que o Avenger com CE "só abate drop pods"; os Defs já interceptam também mísseis e granadas. Desatualizado, não é erro da arma.

## Onde os prompts se afastam da ficha (dedução nossa, não vista em foto)
- **Peças em pé de perfil:** o disco prateado do Iron Beam, a tampa redonda do Goalkeeper e as miras em anel dos Bofors ficam em faces verticais; vistos de cima são só um traço. A ficha os descreve como discos.
- **Munição nas guias do Bofors:** de cima se vê o cartucho deitado (barra de latão), não a ponta redonda.
- **Leonidas sem reboque:** o real vai sobre carreta de dois eixos. Pela regra do módulo no chão, a base virou plataforma com sapatas. Para voltar às rodas, peça e eu refaço o prompt da base.
- **Avenger:** a base no chão é inventada; não achamos foto da torre apoiada em terra.
- **Tamanho dos anéis nas bases** (Bofors, Iron Beam, Avenger, Leonidas) e da plataforma do Leonidas: chute de composição, porque a medida real não foi encontrada. Ajusta-se por script.
