# Nano Banana 3 (Gemini): guia para IAs que escrevem prompts de sprite

Pesquisado em **30/dez/2026** (4 agentes, 99 afirmações, 94 confirmadas na fonte por um verificador). Muda rápido: se passou de uns 3 meses, reconfira o que for decisivo.
Quem gera é o **usuário, no Gemini Web**; a IA escreve o prompt e processa o arquivo (`tools/gemini_sprites.py`). Não mande o usuário mexer em parâmetro que só existe na API.

Marcas: **[O]** oficial do Google · **[T]** teste de terceiro · **[N]** visto por nós no lote 1 · **[I]** inferência, não testada.

## Resumo para decidir rápido
1. Imagem nova: descreva a cena com ficha técnica, vista e fundo. Correção: **"change only X" + "keep everything else"**.
2. Uma conversa por arma. Uma mudança por vez é o conselho oficial; 3 ou 4 numa lista funcionaram aqui.
3. Volte sempre à **melhor imagem original**: a qualidade cai em cadeia de edições.
4. Proporção, posição exata, escala e pivô: **corrija por script**, não por prompt.
5. O NB3 faz **PNG com transparência real**. O magenta ainda funciona, mas deixou de ser obrigatório (ver "Fundo").

## Modelos
| Nome | ID na API | Situação |
|---|---|---|
| **Nano Banana 3** | `gemini-nano-banana-3` | 8/dez/2026; o atual, e o do app Gemini (18+) |
| Nano Banana 2.1 | `gemini-nano-banana-2.1` | 6/out/2026 |
| Nano Banana 2 Lite | `gemini-3.1-flash-lite-image` | rápido; fraco com várias referências e edição em etapas |
| Nano Banana 2 | `gemini-3.1-flash-image` | descontinuado, sem data de desligamento |
| Nano Banana Pro | `gemini-3-pro-image` | na API; saída do Flow marcada para 22/dez/2026 |
| Nano Banana (original) | `gemini-2.5-flash-image` | desliga em 15/mar/2027 |

"Redo with Pro" era do Nano Banana 2; a ajuda atual não o cita. Não conte com ele. **[O]**

## O que o Gemini Web oferece
- **Gerar:** gemini.google.com > Images. Até 4 imagens por prompt (10 no AI Pro/Ultra): peça variações e escolha. **[O]**
- **Editar pela conversa:** peça a mudança na mesma conversa, ou Library > imagem > Chat, ou anexe o arquivo. **[O]**
- **Editor (clique na imagem):** **[O]**
  - *Describe*: edição por texto. *Restyle*: troca o estilo.
  - *Select*: escolhe um objeto, ou clique e segure num ponto; aí se descreve só a mudança dele. É o melhor caminho para uma peça errada.
  - *Erase*: pinta por cima do que deve sumir. *Resize*: muda a proporção da imagem (16:9, 4:3, 1:1, 3:4, 9:16).
  - *Undo/Redo*. A edição substitui a imagem na conversa: **baixe o original antes de editar**. **[T]**
- **Anexos:** até 10 arquivos por prompt (a API aceita 14 referências). **[O]**
- **Marcar a imagem:** círculo ou seta colorida indica o alvo. O "Mark up" do app (dez/2025) pode não existir mais; dá para riscar em qualquer editor e anexar. Peça para remover as marcas: podem sobrar. **[O]**
- **Estilos:** Library > Styles, usados com `@NomeDoEstilo`; guardam referências, cores e regras escritas. Bom candidato para manter o conjunto igual. **[O]**, uso em sprites **[I]**
- **Download:** "Download full size". 1K sem plano; 2K com Plus, Pro ou Ultra. Sem 4K no app. **[O]** Os nossos vieram em **JPEG 2048x2048** **[N]**; um testador recebeu PNG **[T]**; os transparentes saem em PNG **[O]**.
- **Marca d'água visível:** desliga em Settings > Media Watermark, antes de gerar. A invisível (SynthID) e os metadados C2PA ficam sempre. **[O]**
- **Limites:** o Google não publica número por dia. Conta por uso, renova a cada 5 h e tem teto semanal; conversa longa gasta mais. **[O]**

### Fora do app
- **Google Flow:** cota própria (sem plano 20 por dia em 1K; Plus/Pro 150 em 1K e 75 em 2K), extração de objeto e de camadas em PNG, histórico de versões. Plano B quando o app chega ao limite. **[O]**
- **Google Pics:** solta um objeto, move, redimensiona, gira e reintegra (AI Pro/Ultra). **[O]**
- **Só na API:** máscara em PNG, parâmetro `background`, nível de raciocínio da imagem. Paga: cerca de US$ 0,034 (1K), 0,05 (2K), 0,11 (4K), 0,34 (8K) por imagem. Temperatura não afeta a imagem; não prometa resultado repetível por `seed`. **[O]**

## Como escrever o prompt
**Geração [O]:** `[objeto] + [estado/ação] + [contexto] + [composição e câmera] + [estilo e especificações]`. Seja muito específico, diga a finalidade ("sprite for a top-down 2D game") e descreva a cena, em vez de listar palavras.

**Edição [O]:** `[mudança] + [alvo] + [material/cor] + [cláusula de manter]`. Modelo oficial:
> Using the provided image, change only the [element] to [new element]. Keep everything else in the image exactly the same, preserving the original style, lighting, and composition.

- O usuário envia a edição como comando na própria imagem: escreva em **texto corrido, um parágrafo, sem lista** (pedido dele, 31/dez/2026).
- Prefira o positivo: "show only the flat lid" rende mais que "do not show the front". Exclusão curta serve ("no text, no cast shadow"). **[O]**
- Aponte pela **borda da imagem** ("toward the TOP edge"): o modelo às vezes troca esquerda e direita. **[O]** a falha, **[I]** a solução
- Várias referências: numere e dê papel a cada uma ("image 1 = object to edit; image 2 = line style only, do not copy its shape"). **[O]**
- Repita em toda edição o que deve ficar: câmera, silhueta, tamanho, posição, cores, fundo. **[O]**

### Vista de cima
Não há receita oficial para vista ortogonal a 90°. O que funcionou aqui **[N]**:
- "Strict orthographic view from directly above, like a technical plan view: no perspective, no side faces visible."
- Dizer **como cada peça aparece de cima**: roda em pé = faixa reta e estreita; caixa = só a tampa; olhal = anel na linha central. Sem isso, o modelo desenha a peça de frente ou de lado, sobretudo caixas, rodas e suportes.
- Topo e base em imagens separadas; na base, dizer "seen empty, without the weapon".
- **Corrigir a vista por edição deu certo nas 4 tentativas**, com a lista de peças e o aspecto de cada uma. O Google avisa que a pose original às vezes persiste **[O]**: se falhar duas vezes, gere do zero ou anexe um esboço em planta **[I]**.

### Fundo
- **Magenta (o que usamos):** "perfectly flat uniform magenta (#FF00FF), also visible through any opening". A cor pode sair um pouco diferente e o JPEG borra a borda: recorte com tolerância (o script já faz). Objeto rosa ou vermelho-arroxeado: use verde.
- **Transparente (a testar no próximo lote) [O]:** `[objeto], isolated on a transparent background, crisp edges, generous margin on all sides, no cast shadow, keep the gaps between the parts transparent`.
  - **Não** escreva checkerboard, white, black ou solid background, nem misture com o pedido de magenta.
  - No arquivo, trate alfa < 16 como vazio e confira se há alfa de verdade. `gemini_sprites.py` hoje só lê `.jpeg` com magenta: adapte `key()` antes.

## O que ele erra, e o que fazer
| Falha | Saída |
|---|---|
| Proporção e comprimento **[N]** (M2 com cano exposto em 39%, real 46%; Mk 19 com cano longo demais) | esticar ou encurtar por script (`ops` em `GUNS`) |
| Topo e base em escalas diferentes, pivô fora do centro **[N]** | medir e corrigir no script |
| Posição exata, mover objeto **[T]** | script, editor de imagem ou Google Pics |
| Contagem de peças **[T]** | descrever o arranjo ("2 rows of 4") e conferir |
| Texto indesejado ou borrado **[N][O]** | "no text" e conferir; apagar por edição |
| Pede para manter e mesmo assim muda detalhes | comparar com o original; recorte e escala podem andar um pouco |
| Qualidade cai em edições seguidas (Pro: visível após 5 a 10) **[T]** | voltar ao original em 1 ou 2 passos; conversa nova com a imagem já degradada não resolve |

## Recusas
- As regras do Gemini proíbem guias para construir armas e violência gratuita, não imagem de equipamento militar; ainda assim, nada garante que passe. **[O]** A recusa varia de uma tentativa para outra. **[T]**
- No lote 1, só o TOW foi barrado; saiu quando o usuário o pediu junto com outra arma. A causa não é conhecida. **[N]**
- Diga a verdade do pedido, com clareza: sprite de jogo 2D, só o exterior, sem pessoas nem texto. Não disfarce o assunto com código. Se continuar recusando, desenhe por script.

## Não confirmado
Se o modelo ou nível de raciocínio escolhido no chat muda a imagem; se bloqueio consome cota no app; formato dos downloads comuns (varia entre relatos); se o "Mark up" continua no app.

## Fontes principais
- Ajuda do app: https://support.google.com/gemini/answer/14286560?hl=en (prefira a inglesa; a em português está atrasada)
- Lançamento no app: https://blog.google/innovation-and-ai/products/gemini-app/nano-banana-3-gemini-app/
- Guia oficial de prompts: https://cloud.google.com/blog/products/ai-machine-learning/ultimate-prompting-guide-for-nano-banana
- Documentação da API: https://aistudio.google.com/docs/image-generation · modelos e datas: https://aistudio.google.com/docs/deprecations
- Limites conhecidos (model card): https://deepmind.google/models/model-cards/nano-banana-3/
- Limites de uso: https://support.google.com/gemini/answer/16275805?hl=en · marca d'água: https://support.google.com/gemini/answer/17405358?hl=en · estilos: https://support.google.com/gemini/answer/19038835?hl=en
- Flow: https://support.google.com/flow/answer/16729550?hl=en · Pics: https://workspaceupdates.googleblog.com/2026/12/google-pics-upgrades-to-nano-banana-3-with-layer-editing-one-click-image-tools-and-visual-inspiration.html
- Regras de conteúdo: https://gemini.google/policy-guidelines/?hl=en
- Testes de terceiros: https://gauravtiwari.org/nano-banana-3/ · degradação em edições: https://arxiv.org/html/2604.03400
