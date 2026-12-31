# Lote 3: Mounted Arms: Strategic (prompts para o Gemini Web)

Escrito em 31/dez/2026, na estrutura do ZU-23-2 (`PROMPTS_LOTE2_ZU.md`). Fichas: `research.json`. Andamento: `Docs/STATUS.md`.

## Imagens completas (31/dez)
Todas estão em `_dev/gemini_pics`; os estados foram salvos como `_fill`/`_empty` (HIMARS, Patriot, M270), `_vazio`/`_carregado` (silos) e `mk41_top_open`. Os prompts abaixo ficam para refazer alguma.

## Correções (31/dez, `tools/lote3_fix.py`, saída em `gemini_pics/lote3`)
Quatro revisores compararam as imagens com `research.json` e fotos reais. Originais intactos.
- HIMARS: painéis laterais mais largos (comprimento/largura 2,19 -> 1,93). Casulo GMLRS 3,3 -> 3,85.
- Foguete GMLRS: nariz oliva com ponta preta (o vermelho não existe nas fotos); aletas da frente levadas para o nariz.
- Patriot: 13 nervuras -> 7 por contêiner; carga 1,77 -> 2,1. Contêiner PAC-3 mais fino (medida externa sem fonte, estimada pela foto).
- PAC-3 MSE: aletas fixas mais curtas, com vão até a cauda.
- ATACMS: cauda em perspectiva refeita de perfil; envergadura 1,8 -> 2,2 diâmetros; corpo 7,0 -> 6,5.
- Mk 41: cinza naval claro (a tampa escura se confundia com célula vazia); exaustão com placa lisa, não grade.
- Tomahawk: envergadura 67% -> 48%, asas sem enflechamento, corpo 9,4 -> 10,7.
- Minuteman: míssil 7,1 -> 10,9; porta mais larga que os trilhos (tamanho estimado pelo peso). Tubos dos dois silos com luz igual em toda volta, porque o topo gira.
- Sarmat: 9,4 -> 11,8, sem os tocos de aleta. **Cor em aberto:** a figura do fabricante (missilethreat.csis.org/missile/rs-28-sarmat) mostra corpo quase preto com nariz cinza-claro; a ficha dizia corpo branco com nariz preto.
- M777: furo do anel da base fechado.
- Estados: cheio e vazio agora só diferem nas bocas.
- Sem mudança: `m777_top`, `himars_base`, `patriot_base`, M270, `tomahawk_canister` (encurtado de propósito), `sarmat_base` (tampa aberta vista inclinada).

## Como usar
1. **Uma conversa nova por arma**, na ordem deste arquivo (da menos para a mais sujeita ao filtro). Não anexe nada.
2. Dentro da conversa, siga a ordem dos blocos: topo, estado vazio, base e, só depois de imagens aceitas, os mísseis.
3. **Baixe o topo antes de editar**: a edição substitui a imagem na conversa. Só edite um topo já aprovado, porque todos os estados saem dele.
4. Blocos marcados "comando de edição" vão na própria imagem indicada; os outros, na conversa.
5. Salve em `_dev/gemini_pics` com o nome do título e guarde as fontes e proporções que ele listar.

## O que entra
| Textura atual | Prédio (células) | Imagens deste lote |
|---|---|---|
| `M777_*` | 3x3 | topo, base |
| `MLRS_*` (HIMARS), Top0..6 | 3x3 | topo cheio, topo vazio, base, casulo (item), foguete |
| `Interceptor_*` (Patriot), Top0..4 | 3x3 | topo cheio, topo vazio, base, contêiner (item), míssil |
| `TacticalLauncher_*` (M270), Top0..2 | 3x3 | topo cheio, topo vazio, base, míssil (item e projétil) |
| `CruiseVLS_*` (Mk 41), Top0..4 | 2x2 | topo fechado, topo aberto, base, contêiner (item), míssil |
| `ICBMSilo_*` (Minuteman), Top0..1 | 3x3 | tubo vazio, tubo carregado, base, míssil (item e projétil) |
| Sarmat (hoje usa as texturas do Minuteman) | 4x4 | opcional: tubo vazio, tubo carregado, base, míssil |

- **Fora: `RailgunHeavy` e `HVP`.** Refeitas na 1.1.1 a partir das fotos da BAE; o usuário achou arma, munição e projétil "ótimos" (29/dez). A ficha aponta só um detalhe no HVP: o sabot real é prateado, não cobre. Dá para trocar a cor por script, se ele quiser.
- **Fora: `Filament*`** (efeito, não arma) e os **ícones** (o script monta com base + topo).
- **Texturas novas, exigem mudar `texPath` na integração:** foguete do GMLRS e míssil do PAC-3 (hoje os dois usam o projétil do ATACMS) e tudo do Sarmat.

## Estados Top0..N: duas imagens, o resto por script
Pedir cada estado ao Gemini mudaria o desenho a cada imagem. Por isso:
1. O Gemini gera **um** topo e, por edição nele, o estado oposto (cheio e vazio).
2. O script alinha a edição ao original e copia dela **só o retângulo de cada tubo ou célula**. Fora desses retângulos, todo estado é o mesmo original, pixel a pixel.
3. Top *k* = topo com *k* posições cheias. Escala, pivô e tela são calculados uma vez (pela união dos dois) e valem para todos: um só `turretTopDrawSize`.
4. Se a edição falhar ou sair torta, o script pinta as bocas de escuro no topo cheio. Só as tampas abertas do Mk 41 precisam mesmo da edição.

| Lançador | Partida | Edição | Derivados por script |
|---|---|---|---|
| HIMARS | Top6 | Top0 | Top1 a Top5 |
| Patriot | Top4 | Top0 | Top1 a Top3 |
| M270 | Top2 | Top0 | Top1 |
| Mk 41 | Top4 (fechado) | Top0 (aberto) | Top1 a Top3 |
| Silos | Top0 (vazio, passa melhor no filtro) | Top1 | nenhum |

**Faixa da boca:** com o lançador na horizontal, as bocas quase não aparecem de cima. O prompt pede uma faixa fina na ponta direita (uns 5% do comprimento), só para mostrar a munição. É concessão de leitura, não erro de vista.

## Se algo der errado
**Saiu de lado ou de frente** (tampas redondas grandes, laterais visíveis). Mande na própria imagem, trocando o trecho entre colchetes; se falhar duas vezes, gere do zero:

```text
Redraw this same object as a strict orthographic plan view from directly above, with the camera pointing straight down, so that only the upper surfaces are visible: [the box shows only its flat roof, and its front end is only a thin strip along the right edge]. Keep the same object, the same parts, the same length and width, the same colors, art style, horizontal orientation pointing right and flat magenta background.
```

**O filtro recusou.** Tente de novo uma vez (a recusa varia). Depois, separe em duas mensagens: primeiro a pesquisa (até "key proportions you found"), depois o parágrafo "Image" com o "Style". Se ainda recusar, pule e siga: míssil, tubo e tampa podem ser desenhados por script. Não disfarce o assunto.

**Proporção, tamanho ou eixo fora do lugar:** não gaste edição, o script corrige.

## 1. M777 (obuseiro de 155 mm)

Exceção à estrutura: não pede o eixo no centro. Três quartos do obuseiro ficam à frente do eixo, então centrar o eixo encolheria a arma; o script põe o pivô. As rodas ficam: são do obuseiro, não de um veículo.

### `m777_top.jpeg` (conversa nova)

```text
First, search the web for real reference photos, walkarounds and technical drawings of the M777 155 mm lightweight towed howitzer in firing position, including its real dimensions. Briefly list the sources and the key proportions you found (overall length in firing position, length of the bare barrel ahead of the cradle, size of the muzzle brake, length and width of the cradle, position of the recoil cylinder, equilibrators and breech, position of the pivot). Then generate the image.

Image: a 2D game sprite of ONLY the elevating gun (long slim barrel with a wide double-baffle muzzle brake, open cradle made of thick parallel tubes on both sides of the barrel, recoil cylinder on top, equilibrator cylinders with black bellows at the rear, screw breech, small sight on one side), without the carriage, stabilizers, trails, spades or wheels. Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible. The barrel is level and perfectly horizontal, muzzle pointing RIGHT, breech at the left end. The gun spans almost the full width of the image. Do not shorten the barrel: about half of the total length is bare barrel. Real proportions. Everything must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: olive green cradle, dark steel breech and muzzle brake. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

### `m777_base.jpeg` (mesma conversa)

```text
Now search for reference photos of the carriage of the M777 howitzer emplaced for firing, list the key proportions, and generate a second, separate image: ONLY the static part (low compact central body with a round traverse ring, two long slim flat stabilizer legs spread toward the TOP edge, two short thick trails spread toward the BOTTOM edge, each ending in a flat spade wider than the trail, and two road wheels, one on each side of the body, seen from above as narrow straight black tire strips), without the gun, barrel, cradle, ammunition or towing vehicle (the gaps between the legs show the plain background). Same scale and same style as the first image, strict orthographic view from directly above, no perspective, no side faces visible. The front points UP. The rotation axis must be at the exact center of the image. Everything must fit in the image with a margin. Colors: olive green, black tires, dark steel spades. Same flat uniform magenta background (#FF00FF), no ground, no cast shadow, no text, no watermark. Square image, same resolution.
```

**Conferir:** cano fino e comprido, freio de boca largo, tubos grossos do berço dos dois lados; na base, duas pernas longas para cima e duas curtas com pá para baixo (nunca um X de quatro iguais); rodas como faixas estreitas, não círculos.

## 2. M142 HIMARS (casulo de 6 foguetes)

### `himars_top.jpeg` (conversa nova)

```text
First, search the web for real reference photos, walkarounds and technical drawings of the launcher-loader module of the M142 HIMARS, carrying one six-round GMLRS pod, including its real dimensions. Briefly list the sources and the key proportions you found (length and width of the launcher module, width of the open central cradle, length and width of the pod, tube diameter, position of the hoist rods, cross-bars and boom heads, rotation axis). Then generate the image.

Image: a 2D game sprite of ONLY the rotating launcher module (two long side panels that narrow slightly toward the front, one bright steel hoist rod lying lengthwise along each side, and an open central cradle where the top of the pod is visible as THREE long parallel olive tubes under a few cross-bars), without the truck, cab, wheels, chassis or turntable. Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible. The module is level and perfectly horizontal, launch end pointing RIGHT, much longer than wide. The tubes are seen lengthwise from above, so the upper surface has no circles. Only at the far right end, the front edge of the pod shows as one very thin strip, about one twentieth of the module length, with six closed olive tube caps flattened into small dashes: two rows of three. The vertical rotation axis must be at the exact center of the image. Real proportions. Everything must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: olive green, bright steel rods. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

### `himars_top_vazio.jpeg` (comando de edição no `himars_top`)

```text
Change only the six small olive tube caps in the thin strip at the far right end of the launcher: make all six of them open, empty and almost black inside, each with the same size, shape and place as the cap it replaces, with a thin olive rim. Keep everything else in the image exactly the same, including the outline, the three long tubes, cross-bars, side panels, steel rods, positions, sizes, colors, art style, view from directly above and flat magenta background.
```

### `himars_base.jpeg` (mesma conversa)

```text
Now search for reference photos of the turntable and rear frame section that carry the launcher module of the M142 HIMARS, list the key proportions, and generate a second, separate image: ONLY the static part (a low open steel frame made of two long beams and cross-beams, standing on the ground on four square foot plates, one at each corner, with a round bolted turntable ring in its center and one small equipment box), without the launcher module, pod, truck, cab, wheels or tires (the openings of the frame show the plain background). Same scale and same style as the first image, strict orthographic view from directly above, no perspective, no side faces visible. The front points UP. The rotation axis must be at the exact center of the image. Everything must fit in the image with a margin. Colors: olive green, dark steel turntable ring. Same flat uniform magenta background (#FF00FF), no ground, no cast shadow, no text, no watermark. Square image, same resolution.
```

### `gmlrs_pod.jpeg` (mesma conversa)

```text
Now search the web for real reference photos and technical drawings of the six-round launch pod container of the 227 mm GMLRS rocket, including its real dimensions. Briefly list the sources and the key proportions you found (overall length, width, tube diameter, number and position of the cross frames). Then generate a new, separate image in the same style as the previous one.

Image: a 2D game inventory item sprite of ONLY one closed pod: a long open rectangular frame with THREE parallel olive tubes visible inside, two or three cross frames and thin diagonal braces, without any launcher or vehicle. Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible. The pod is perfectly horizontal, front end pointing RIGHT, about four times longer than wide, with no circles on its upper surface. Real proportions: do not shorten or thicken it. The whole object is centered and must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: olive green tubes, slightly darker frame, small orange-brown corner blocks. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

### `gmlrs_rocket.jpeg` (mesma conversa)

```text
Now search the web for real reference photos and technical drawings of the M31 GMLRS 227 mm guided rocket, including its real dimensions. Briefly list the sources and the key proportions you found (overall length, diameter, length of the nose, position and size of the nose fins and tail fins). Then generate a new, separate image in the same style as the previous one.

Image: a 2D game inventory item sprite of ONLY one very slim rocket with a pointed nose, four small fins just behind the nose and four small fins at the very tail, exterior only, not in flight, no flame or smoke. The rocket lies flat, strict orthographic profile view, like a technical drawing: no perspective, nozzle opening not visible. It is perfectly horizontal, nose pointing RIGHT, about seventeen times longer than thick. Real proportions: do not shorten or thicken it. The whole object is centered and must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: olive body, darker reddish-brown nose. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

**Conferir:** três tubos compridos no meio e nenhum círculo no teto; seis tampas só na faixa da direita; vazio idêntico, só com as tampas escuras; base sem cabine nem pneus.

## 3. MIM-104 Patriot (4 contêineres PAC-3 MSE)

### `patriot_top.jpeg` (conversa nova)

```text
First, search the web for real reference photos, walkarounds and technical drawings of the Patriot M903 launching station loaded with single-round PAC-3 MSE canisters, including its real dimensions. Briefly list the sources and the key proportions you found (length and width of one canister, gaps between canisters, number and spacing of the ribs, width of the full row of four, launcher platform behind and under the canisters, rotation axis). Then generate the image.

Image: a 2D game sprite of ONLY the rotating part (FOUR long narrow ribbed box canisters side by side in one layer, parallel, with small gaps between them, on a narrow launcher platform that barely shows at the sides, and a bundle of black cables at the rear), without the trailer, wheels, outriggers, generator or turntable. Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible. The canisters are level and perfectly horizontal, launch end pointing RIGHT; the row of four is about twice as long as it is wide. From above each canister shows only its long flat ribbed roof, without windows or circles. Only at the far right end, the front covers show as one very thin strip, about one twentieth of the canister length: one plain light cover per canister. The vertical rotation axis must be at the exact center of the image. Real proportions. Everything must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: tan canisters with slightly darker ribs, small blue and black end fittings, olive green platform. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

### `patriot_top_vazio.jpeg` (comando de edição no `patriot_top`)

```text
Change only the four light front covers in the thin strip at the far right end of the canisters: remove all four of them, so that each canister shows an open, empty, almost black end with the same size, shape and place as the cover it replaces, with a thin tan rim. Keep everything else in the image exactly the same, including the outline, the four canister roofs, ribs, gaps, fittings, cables, platform, positions, sizes, colors, art style, view from directly above and flat magenta background.
```

### `patriot_base.jpeg` (mesma conversa)

```text
Now search for reference photos of the turntable, deck and outriggers of the Patriot M903 launching station, list the key proportions, and generate a second, separate image: ONLY the static part (a flat rectangular olive deck section standing on the ground, a round bolted turntable ring in its center, two electronics boxes near the TOP edge of the deck, and four outriggers, two on the left side and two on the right side, extending straight sideways and ending in round foot pads), without the canisters, missiles, trailer gooseneck, wheels, tires or towing vehicle (nothing radiates from the center). Same scale and same style as the first image, strict orthographic view from directly above, no perspective, no side faces visible. The front points UP. The rotation axis must be at the exact center of the image. Everything must fit in the image with a margin. Colors: olive green, dark steel turntable ring, black foot pads. Same flat uniform magenta background (#FF00FF), no ground, no cast shadow, no text, no watermark. Square image, same resolution.
```

### `pac3_canister.jpeg` (mesma conversa)

```text
Now search the web for real reference photos and technical drawings of the single-round launch canister of the PAC-3 MSE interceptor, including its real dimensions. Briefly list the sources and the key proportions you found (overall length, width, number and spacing of the ribs, size of the end frames). Then generate a new, separate image in the same style as the previous one.

Image: a 2D game inventory item sprite of ONLY one closed long square-section canister with five or six transverse ribs, heavier end frames and small blue fittings. Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible. The canister is perfectly horizontal, front end pointing RIGHT; its front cover shows only as a thin light strip at the right end. Real proportions: do not shorten or thicken it. The whole object is centered and must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: tan with slightly darker ribs. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

### `pac3_missile.jpeg` (mesma conversa)

```text
Now search the web for real reference photos and technical drawings of the PAC-3 MSE interceptor, including its real dimensions. Briefly list the sources and the key proportions you found (overall length, diameter, length of the nose, position of the ring of small dark dots behind the nose, position and length of the fixed fins and tail fins). Then generate a new, separate image in the same style as the previous one.

Image: a 2D game inventory item sprite of ONLY one very slim interceptor with a sharp pointed nose, a ring of small dark dots behind the nose, long low fins on the rear half and four small clipped tail fins, exterior only, not in flight, no flame or smoke. It lies flat, strict orthographic profile view, like a technical drawing: no perspective, nozzle opening not visible. It is perfectly horizontal, nose pointing RIGHT, about eighteen times longer than thick. Real proportions: do not shorten or thicken it. The whole object is centered and must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: uniform dark green-grey, nose included. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

**Conferir:** quatro caixas compridas lado a lado (não 2x2), tampas só na faixa da direita; base com dois apoios de cada lado, sem rodas nem braços em X.

## 4. M270 (2 mísseis ATACMS)

O míssil real nunca aparece: fica dentro do casulo, sob o teto blindado.

**Topo resolvido (31/dez):** a vista de cima do `m270_top` está certa; faltava a faixa com as bocas. o usuário refez o topo com uma abertura por baia (`m270_top_v2`, 2 no total); `tools/m270_pods.py` grava dela o vazio e o cheio (tampas por script). Não gere o `m270_top_vazio`.

### `m270_top.jpeg` (conversa nova)

```text
First, search the web for real reference photos, walkarounds and technical drawings of the launcher-loader module of the M270 MLRS (the armored box launcher, seen without its tracked carrier), including its real dimensions. Briefly list the sources and the key proportions you found (length and width of the armored box, length of the two boom frames that project at the front, width of the central spine, roof details, rotation axis). Then generate the image.

Image: a 2D game sprite of ONLY the rotating launcher module (a plain flat rectangular armored roof with riveted edges and one long narrow raised strip along its centerline, and at the front two short open rectangular boom frames side by side, separated by a solid central spine), without the tracked vehicle, cab, tracks or turntable. Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible. The module is level and perfectly horizontal, launch end with the two boom frames pointing RIGHT, clearly longer than wide. The roof is closed: no holes, no circles and no missiles visible. Inside each of the two boom frames, against the front edge of the roof, the closed front of one launch pod shows as a thin olive strip with small flat caps. The vertical rotation axis must be at the exact center of the image. Real proportions. Everything must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: olive green, darker olive in the recesses. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

### `m270_top_vazio.jpeg` (comando de edição no `m270_top`)

```text
Change only the two thin olive pod fronts visible inside the two boom frames at the right end: make both of them open, empty and almost black, each with the same size, shape and place as the pod front it replaces, with a thin olive rim. Keep everything else in the image exactly the same, including the outline, the armored roof, rivets, central raised strip, boom frames, central spine, positions, sizes, colors, art style, view from directly above and flat magenta background.
```

### `m270_base.jpeg` (mesma conversa)

```text
Now search for reference photos of the turntable and mounting deck under the launcher module of the M270 MLRS, list the key proportions, and generate a second, separate image: ONLY the static part (a heavy square armored deck plate with beveled corners and large bolts along its edges, lying on a slightly larger square concrete pad, with a large round toothed turntable ring in its center), without the launcher module, tracked vehicle, cab, tracks, jacks or hazard stripes. Same scale and same style as the first image, strict orthographic view from directly above, no perspective, no side faces visible. The front points UP. The rotation axis must be at the exact center of the image. Everything must fit in the image with a margin. Colors: olive green steel, dark steel ring, light grey concrete. Same flat uniform magenta background (#FF00FF), no ground, no cast shadow, no text, no watermark. Square image, same resolution.
```

### `atacms_missile.jpeg` (mesma conversa)

```text
Now search the web for real reference photos and technical drawings of the MGM-140 ATACMS missile, including its real dimensions. Briefly list the sources and the key proportions you found (overall length, diameter, length of the nose, position and size of the tail fins). Then generate a new, separate image in the same style as the previous one.

Image: a 2D game inventory item sprite of ONLY one missile with a long smooth pointed nose, a plain cylindrical body with thin darker joint rings and four small clipped fins only at the extreme tail, exterior only, not in flight, no flame or smoke. It lies flat, strict orthographic profile view, like a technical drawing: no perspective, nozzle opening not visible. It is perfectly horizontal, nose pointing RIGHT, about six and a half times longer than thick. Real proportions: do not shorten or thicken it. The whole object is centered and must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: olive green overall, no colored bands. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

**Conferir:** teto liso e fechado, sem míssil à vista; duas janelas na ponta direita; míssil verde-oliva, com aletas pequenas só no fim.

## 5. Mk 41 VLS (4 células, Tomahawk)

Não gira nem aponta: as células são verticais. No jogo o topo é fixado em 0°, que é a direita da imagem virada para cima; por isso o arranjo é simétrico.

### `mk41_top.jpeg` (conversa nova)

```text
First, search the web for real reference photos, walkarounds and technical drawings of the deck hatches of the Mk 41 vertical launching system, including its real dimensions. Briefly list the sources and the key proportions you found (size of one cell hatch, gap between hatches, width of the exhaust uptake strip between the two rows, size of the hinge housings, deck coaming and bolts). Then generate the image.

Image: a 2D game sprite of ONLY a block of four closed cell hatches (two rows of two square hatches, with one long narrow exhaust uptake hatch running horizontally between the rows), without the surrounding deck plate, ship or trailer. Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible. Each hatch is one single square lid with rounded corners, a smooth raised rim and a rough dark anti-skid square in the middle, not split in two. Each lid has a thick cylindrical hinge housing along its outer edge: the TOP edge for the upper row, the BOTTOM edge for the lower row. The four hatches are identical and the block is symmetrical and square. The center of the block must be at the exact center of the image. Real proportions. Everything must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: naval haze grey, darker anti-skid squares, very small red placards without lettering. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

### `mk41_top_aberto.jpeg` (comando de edição no `mk41_top`)

```text
Open all four square cell hatches: replace each closed lid with a square, empty, almost black opening of the same size and in the same place, with a thin black gasket and a narrow cream inner frame, and show each opened lid standing upright on its hinge, which from directly above is only a thin straight grey bar along the hinge housing, inside the current outline of the block and not covering the opening. Keep everything else in the image exactly the same, including the outline, the hinge housings, the central uptake hatch, bolts, frame, positions, sizes, colors, art style, view from directly above and flat magenta background.
```

### `mk41_base.jpeg` (mesma conversa)

```text
Now search for reference photos of the deck plate and coaming around a Mk 41 vertical launching system module, list the key proportions, and generate a second, separate image: ONLY the static part (a flat square haze-grey steel deck plate with a raised coaming around its border, a row of bolts along the edge and a plain dark recessed square area in the middle where the hatches will sit), without any hatches, missiles, ship or vehicle (no round elements). Same scale and same style as the first image, strict orthographic view from directly above, no perspective, no side faces visible. The front points UP. The rotation axis must be at the exact center of the image. Everything must fit in the image with a margin. Colors: naval haze grey, dark grey recess. Same flat uniform magenta background (#FF00FF), no ground, no cast shadow, no text, no watermark. Square image, same resolution.
```

### `tomahawk_canister.jpeg` (mesma conversa)

```text
Now search the web for real reference photos and technical drawings of the launch canister of the BGM-109 Tomahawk for the Mk 41 vertical launching system, including its real dimensions. Briefly list the sources and the key proportions you found (overall length, width, number and spacing of the ribs, size of the end frames). Then generate a new, separate image in the same style as the previous one.

Image: a 2D game inventory item sprite of ONLY one closed long square-section canister with evenly spaced transverse ribs and heavier end frames. Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible. The canister is perfectly horizontal, front end pointing RIGHT, about ten times longer than wide. Real proportions: do not shorten or thicken it. The whole object is centered and must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: light grey with darker grey ribs, no colored bands. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

### `tomahawk.jpeg` (mesma conversa)

```text
Now search the web for real reference photos and technical drawings of the BGM-109 Tomahawk cruise missile with its wings deployed, including its real dimensions. Briefly list the sources and the key proportions you found (overall length, diameter, wingspan, wing position and chord, size of the tail fins). Then generate a new, separate image in the same style as the previous one.

Image: a 2D game inventory item sprite of ONLY one cruise missile with a rounded blunt nose, a long cylindrical body, two straight narrow unswept wings at mid-body, a tapered tail and small tail fins, exterior only, without booster, no flame or smoke. Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible. The missile is perfectly horizontal, nose pointing RIGHT; the wings extend straight toward the TOP and BOTTOM edges, with a total span of a little less than half of the length. Real proportions: do not shorten or thicken it. The whole object is centered and must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: light grey body, darker grey tail, no colored bands. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

**Conferir:** tampa inteiriça (não dupla), dobradiça grossa do lado de fora, faixa estreita no meio; aberto: tampa em pé como barra fina, buraco quadrado preto; asas retas, não enflechadas.

## 6. Silo do Minuteman III

O topo é só a boca do tubo, e **gira** no jogo (o prédio não usa `FixedTopExtension`): precisa ser igual em toda direção, sem sombra de um lado.

### `minuteman_top_vazio.jpeg` (conversa nova)

```text
First, search the web for real reference photos, walkarounds and technical drawings of the launch tube of a Minuteman III launch facility, seen from above with the closure door open (for example the Delta-09 historic site), including its real dimensions. Briefly list the sources and the key proportions you found (inside diameter of the tube, thickness and color of the steel liner, shape and size of the closure door, details of the wall near the rim). Then generate the image.

Image: a 2D game sprite of ONLY the round mouth of the empty launch tube (an off-white steel liner ring and a few small dark brackets evenly spaced around the wall, darkening smoothly to black in the middle), without the missile, closure door, rails or concrete. Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible. The camera looks straight down into the tube, so the object is a set of perfect concentric circles. Lighting is even all around, with no highlight or shadow on one side. The center of the tube must be at the exact center of the image. Real proportions. Everything must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: off-white liner, black center. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

### `minuteman_top_carregado.jpeg` (comando de edição no `minuteman_top_vazio`)

```text
Add one missile standing upright inside the tube, seen exactly from above, nose toward the camera, so it appears only as concentric circles in the exact center of the tube: a bronze-brown metallic outer ring, a dull grey-green rounded nose cone inside it and a small bright tip in the middle. Its diameter is about half of the tube opening, with an even dark gap all around it. Keep everything else in the image exactly the same, including the outline, the liner ring, wall brackets, dark depth of the tube, even lighting, positions, sizes, colors, art style, view from directly above and flat magenta background.
```

### `minuteman_base.jpeg` (mesma conversa)

```text
Now search for reference photos of the closure door, rails and concrete apron of a Minuteman III launch facility with the door open, list the key proportions, and generate a second, separate image: ONLY the static part (a square weathered concrete slab with a round, empty, dark opening in its exact center, and near the TOP edge the thick hexagonal concrete-and-steel closure door, slid fully clear of the opening on two wide parallel steel rails that run straight up from the opening, seen from above as a flat hexagon, plus one small round access hatch), without any missile, fence, vehicle or yellow and black hazard ring. Same scale and same style as the first image, strict orthographic view from directly above, no perspective, no side faces visible. The front points UP. The rotation axis must be at the exact center of the image. Everything must fit in the image with a margin. Colors: weathered light concrete, pale blue-grey door edge, rusty dark rails, thin faded yellow alignment lines. Same flat uniform magenta background (#FF00FF), no ground, no cast shadow, no text, no watermark. Square image, same resolution.
```

### `minuteman_missile.jpeg` (mesma conversa)

```text
Now search the web for real reference photos and technical drawings of the LGM-30G Minuteman III missile, including its real dimensions. Briefly list the sources and the key proportions you found (overall length, diameter of the first stage and of the upper stages, length of each stage and of the nose section). Then generate a new, separate image in the same style as the previous one.

Image: a 2D game inventory item sprite of ONLY one three-stage missile with a wider first stage, a short tapered interstage, narrower upper stages, thin joint rings and a smooth pointed nose, with NO fins anywhere, exterior only, not in flight, no flame or smoke. It lies flat, strict orthographic profile view, like a technical drawing: no perspective, nozzle openings not visible. It is perfectly horizontal, nose pointing RIGHT, about eleven times longer than thick. Real proportions: do not shorten or thicken it. The whole object is centered and must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: museum paint scheme with green first stage, white upper stages, dark brown nose and interstages, no colored bands. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

**Conferir:** tubo perfeitamente redondo e sem luz lateral; porta hexagonal que corre em trilhos, sem cobrir o buraco; míssil sem aletas, com o primeiro estágio mais largo.

## 7. Silo do RS-28 Sarmat (opcional)

Hoje ele reaproveita o silo do Minuteman; com a porta hexagonal americana, ficaria errado. A forma da tampa russa **não está confirmada** na ficha (tampa redonda é suposição): veja o que a pesquisa do Gemini listar. Se não quiser fazer agora, o Sarmat continua com o silo do Minuteman.

### `sarmat_top_vazio.jpeg` (conversa nova)

```text
First, search the web for real reference photos, walkarounds and technical drawings of the launch silo of the R-36M family and RS-28 Sarmat missiles, seen from above with the lid open (for example the Strategic Missile Forces museum at Pervomaisk, Ukraine), including its real dimensions. Briefly list the sources and the key proportions you found (inside diameter of the silo, details of the wall near the rim, shape and size of the lid and how it opens). Then generate the image.

Image: a 2D game sprite of ONLY the round mouth of the empty silo tube (a dark grey steel rim with evenly spaced bolts and a grey inner wall darkening smoothly to black in the middle), without the missile, lid or concrete. Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible. The camera looks straight down into the tube, so the object is a set of perfect concentric circles. Lighting is even all around, with no highlight or shadow on one side. The center of the tube must be at the exact center of the image. Real proportions. Everything must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: dark grey steel, black center. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

### `sarmat_top_carregado.jpeg` (comando de edição no `sarmat_top_vazio`)

```text
Add one large missile standing upright inside the tube, seen exactly from above, nose toward the camera, so it appears only as concentric circles in the exact center of the tube: a white outer body ring and a blunt rounded black nose inside it. Its diameter is about half of the tube opening, with an even dark gap all around it. Keep everything else in the image exactly the same, including the outline, the steel rim, bolts, inner wall, dark depth of the tube, even lighting, positions, sizes, colors, art style, view from directly above and flat magenta background.
```

### `sarmat_base.jpeg` (mesma conversa)

```text
Now search for reference photos of the concrete collar and open lid of an R-36M type missile silo, list the key proportions, and generate a second, separate image: ONLY the static part (a square weathered concrete pad with a thick round concrete collar around a round, empty, dark opening in its exact center, and near the TOP edge the heavy silo lid, fully clear of the opening, drawn as the reference photos show it from directly above), without any missile, vehicle, fence or hazard stripes. Same scale and same style as the first image, strict orthographic view from directly above, no perspective, no side faces visible. The front points UP. The rotation axis must be at the exact center of the image. Everything must fit in the image with a margin. Colors: weathered grey concrete, dark green-grey steel lid. Same flat uniform magenta background (#FF00FF), no ground, no cast shadow, no text, no watermark. Square image, same resolution.
```

### `sarmat_missile.jpeg` (mesma conversa)

```text
Now search the web for real reference photos and technical drawings of the RS-28 Sarmat missile, including its real dimensions. Briefly list the sources and the key proportions you found (overall length, diameter, length of the nose fairing, position of the joint rings). Then generate a new, separate image in the same style as the previous one.

Image: a 2D game inventory item sprite of ONLY one large missile with a blunt rounded black nose, a long constant-diameter white body with thin dark rings and a short dark tail skirt, with NO fins, exterior only, not in flight, no flame or smoke. It lies flat, strict orthographic profile view, like a technical drawing: no perspective, nozzle openings not visible. It is perfectly horizontal, nose pointing RIGHT, about twelve times longer than thick. Real proportions: do not shorten or thicken it. The whole object is centered and must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: white body, black nose, dark grey tail. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

**Conferir:** tubo redondo sem luz lateral; tampa sem cobrir o buraco; nariz preto e rombudo. A ogiva solta (`MAS_Bullet_Sarmat_Warhead`) é um cone escuro liso: sai por script.

## Para a integração (depois das imagens)
- `gemini_sprites.py` precisa ganhar: estados (cheio + vazio + retângulos por posição), modo projétil (nariz para cima), faixas de cor das variantes e a pasta de texturas do Strategic.
- **Variantes por script:** uma imagem por míssil, faixa colorida por cima (cluster amarela, termobárica laranja, EMP azul, grafite cinza-escura, CHAMP roxa; ICBM comum vermelha). Assim o desenho é o mesmo em todas.
- **Projétil:** o jogo estica a textura quadrada para o `drawSize` (ex.: 1x2, 2x4). Comprimir a largura no script para manter a proporção real.
- **Escala a propor** (fechar com prévia): HIMARS, M270 e Patriot em 0,7x (uns 3,1, 3,5 e 3,7 células de comprimento), com a mesma escala entre eles; M777 em 0,5x (uns 5,3 células, com o cano passando da base); Mk 41 em 1x (2 células); silos reduzidos para caber em 3x3 e 4x4.
- **Mk 41:** a imagem do topo aparece girada 90° no jogo (direita vira cima). Girar por script se a luz ou a faixa central destoar da base.
- Conferir se o operador (2 células ao sul do centro) não fica coberto no M270, HIMARS e M777.
