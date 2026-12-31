# Lote 2 na estrutura do ZU-23-2 (Bofors 2 e 4, Stinger, Leonidas)

Pedido do usuário em 31/dez/2026: ele achou que o Gemini entendeu melhor o formato do ZU (o Gemini pesquisa e lista as proporções; sem ficha técnica longa). Compara com os itens 5 a 8 de `PROMPTS_LOTE2.md`. **Resultado (31/dez): "ficou bem melhor", relato do usuário.** Esta estrutura passa a ser o padrão. Imagens todas geradas; falta só o retoque do `leonidas_top` (fim do arquivo). Conferência e medidas em `Docs/STATUS.md`.

**Como usar:** uma conversa **nova** por arma (não reaproveite a do teste anterior), sem anexar nada; topo, depois base na mesma conversa. Salve em `_dev/gemini_pics` com os nomes abaixo, sem apagar os antigos, e guarde o texto com fontes e proporções que ele listar.

## Bofors 40 mm duplo (Mk 1)

### `bofors_twin_top_zu.jpeg`

```text
First, search the web for real reference photos, walkarounds and technical drawings of the US Navy 40 mm Bofors twin mount Mark 1, including its real dimensions. Briefly list the sources and the key proportions you found (overall gun length, distance between barrels, length of the recoil springs and water jackets, position of the clip guides, operator seats and sights, loaders' platform, rotation axis). Then generate the image.

Image: a 2D game sprite of ONLY the rotating part (twin guns almost touching each other, recoil springs, breeches with clip guides, one operator seat and sight on each OUTER side of the guns, rear loaders' platform), without the fixed base ring. Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible. Both barrels perfectly horizontal, muzzles pointing RIGHT. The vertical rotation axis must be at the exact center of the image. Real proportions: do not shorten the barrels. Everything must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no watermark. Square image, highest resolution available.
```

### `bofors_twin_base_zu.jpeg` (mesma conversa)

```text
Now search for reference photos of the fixed base of the US Navy 40 mm Bofors twin mount, list the key proportions, and generate a second image: ONLY the static part (round bolted base ring with its toothed training ring, on a square concrete pad), without the guns, seats, platform or ammunition. Same scale and same style as the previous image, strict orthographic view from directly above. The front points UP. The rotation axis must be at the exact center of the image. Same flat uniform magenta background (#FF00FF), no ground, no cast shadow, no text, no watermark. Square image, same resolution.
```

**Conferir:** canos quase encostados (3,78 m de arma, 24 cm entre eixos); bancos por fora, nada entre os canos; molas grossas pretas; cinza naval.

## Bofors 40 mm quádruplo (Mk 2)

### `bofors_quad_top_zu.jpeg`

```text
First, search the web for real reference photos, walkarounds and technical drawings of the US Navy 40 mm Bofors quad mount Mark 2, including its real dimensions. Briefly list the sources and the key proportions you found (overall gun length, distance between the two barrels of a pair, distance between the two pairs, length of the recoil springs and water jackets, position of the shield, operator seats and sights, loaders' platform, rotation axis). Then generate the image.

Image: a 2D game sprite of ONLY the rotating part (four guns in two tight pairs with a wide open floor between the pairs, recoil springs, breeches with loader covers, shield plates, one operator seat and sight at each OUTER end, rear loaders' platform), without the fixed base ring or the gun tub. Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible. All four barrels perfectly horizontal, muzzles pointing RIGHT. The vertical rotation axis must be at the exact center of the image. Real proportions: do not shorten the barrels. Everything must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no watermark. Square image, highest resolution available.
```

### `bofors_quad_base_zu.jpeg` (mesma conversa)

```text
Now search for reference photos of the circular gun tub and fixed base of the US Navy 40 mm Bofors quad mount, list the key proportions, and generate a second image: ONLY the static part (round bolted base ring with its toothed training ring, on a steel deck, surrounded by a low round tub wall with ammunition clips racked along its inside), without the guns, shield, seats or platform. Same scale and same style as the previous image, strict orthographic view from directly above. The front points UP. The rotation axis must be at the exact center of the image. Same flat uniform magenta background (#FF00FF), no ground, no cast shadow, no text, no watermark. Square image, same resolution.
```

**Conferir:** dois pares (24 cm entre os canos do par, 1,52 m entre os pares), nunca quatro canos igualmente espaçados; centro vazio; bancos nas pontas; escudo visto como tira fina.

## Míssil Stinger (item de munição do Avenger)

Mande no fim da conversa do Bofors, depois de uma imagem aceita (reduz o risco do filtro, não garante).

### `stinger_item_zu.jpeg`

```text
Now search the web for real reference photos, walkarounds and technical drawings of the FIM-92 Stinger missile round in its launch tube, including its real dimensions. Briefly list the sources and the key proportions you found (overall length, tube diameter, size of the front and rear end caps, position and length of the sight). Then generate a new, separate image in the same style as the previous one.

Image: a 2D game inventory item sprite of ONLY one closed launch tube with its end caps and folded sight, without the gripstock, pistol grip, trigger, battery unit or square antenna. The tube lies flat on its side, strict orthographic view, like a technical drawing: no perspective, no open tube ends visible. The tube is perfectly horizontal, front end pointing RIGHT, sight along the TOP edge. Real proportions: do not shorten or thicken the tube. The whole object is centered and must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no watermark. Square image, highest resolution available.
```

**Conferir:** tubo fino e comprido (1,52 m; o míssil tem 7 cm de diâmetro), verde-oliva escuro; tampas mais largas que o tubo, a da frente (direita) maior; mira preta na metade da frente; sem punho, gatilho nem antena.

## Leonidas (micro-ondas)

Conversa **nova**. Substitui os itens 14 e 15 de `PROMPTS_LOTE2.md`. O painel fica quase em pé: de cima ele é uma faixa estreita, e é aí que o Gemini tende a errar. Sem reboque (regra do módulo no chão).

### `leonidas_top.jpeg`

```text
First, search the web for real reference photos, walkarounds and technical drawings of the Epirus Leonidas high-power microwave counter-drone system (ground version), including its real dimensions. Briefly list the sources and the key proportions you found (width, height and thickness of the antenna panel, how far it leans back, length and width of the equipment frame behind it, side rails, electronics boxes, rotation axis). Then generate the image.

Image: a 2D game sprite of ONLY the rotating part (the large flat antenna panel at the front, and behind it the low equipment frame with two long perforated side rails and dark electronics boxes between them), without the trailer, wheels, outriggers or ground platform. Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible. The panel faces RIGHT and stands almost upright, leaning slightly back, so from above it is only a narrow smooth dark strip across the right end, as wide as the frame; its full front face is not visible. The side rails are perfectly horizontal. The vertical rotation axis must be at the exact center of the image. Real proportions. Everything must fit in the image with a margin.

Style: detailed, slightly painterly top-down game asset (RimWorld-like), clean dark outline, light wear, no heavy rust, soft light from above. Colors: very dark green-grey with clearly lighter edges, no glowing parts. Background: perfectly flat uniform magenta (#FF00FF). No ground, no cast shadow, no people, no text, no logo, no watermark. Square image, highest resolution available.
```

### `leonidas_base.jpeg` (mesma conversa)

```text
Now search for reference photos of the platform, turntable and outrigger jacks of the Epirus Leonidas system, list the key proportions, and generate a second image: ONLY the static part (a flat rectangular dark platform standing on the ground, a round bolted turntable ring in its center, and four outrigger jacks with round foot pads, one at each corner), without the antenna panel, equipment frame, wheels, tow bar or vehicle. Same scale and same style as the previous image, strict orthographic view from directly above. The front points UP. The rotation axis must be at the exact center of the image. Same flat uniform magenta background (#FF00FF), no ground, no cast shadow, no text, no watermark. Square image, same resolution.
```

**Conferir:** painel à direita como faixa estreita e lisa, sem ranhuras nem brilho (se aparecer a face inteira, saiu de frente); dois trilhos furados com caixas no meio; base sem rodas, com anel central e quatro sapatas redondas.

### Retoque do `leonidas_top.jpeg` (31/dez)

Motivo: o painel veio dividido em duas folhas em V, com emenda no meio, e 2,3 vezes mais largo que o quadro. O real é uma placa única e reta, pouco mais larga que o quadro. Mande na mesma conversa (ou anexe a imagem numa nova) e salve por cima, com o mesmo nome. A base está aprovada.

```text
Edit the image of the rotating part of the Leonidas system (the one with the antenna panel at the right end). Change only the antenna panel:
- Replace the two angled panel halves with ONE single straight rigid panel, with no fold, no center seam and no V shape. Seen from directly above it is one straight narrow bar running from top to bottom, perfectly vertical in the image, at the right end of the frame, with the same thickness (left to right) as now.
- Make the panel shorter from top to bottom: only slightly wider than the equipment frame, about 1.2 times the distance between the outer edges of the two perforated side rails, centered on the frame. Remove everything that sticks out beyond that.
- Its front face points RIGHT: show it only as one continuous, smooth, narrow dark strip along the right edge of the panel, without slots, lines or lights.
- The two side rail arms and the center hinge hold the straight panel from behind.
Keep everything else exactly the same: the frame, side rails, electronics boxes, cables, round turntable ring, their sizes and positions, the art style, colors, dark outline, soft light and the flat uniform magenta (#FF00FF) background. Strict view from directly above. No text, no logo, no ground, no cast shadow. Square image, same resolution.
```

**Conferir:** uma barra reta só, sem emenda, pouco mais larga que os trilhos; quadro, caixas e anel iguais aos de antes.
