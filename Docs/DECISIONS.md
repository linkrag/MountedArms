# Decisões do projeto (e por quê)

## Do usuário (Felipe) — não reverter sem perguntar
- **Docs enxutos** (28/dez/2026, pedido do usuário para economizar contexto): `STATUS.md` só com o que está aberto; o confirmado vai para `Docs/archive/STATUS_<ano>.md`, consultado só por busca; estado não se repete em `AGENTS.md`/`CLAUDE.md`. Motivo: o histórico era lido em toda sessão e as cópias se contradiziam. Limites conferidos por `_tools/check_docs.py`.
- **Fonte fora de `Mods`** (7/nov/2026, escolha do usuário entre as opções): o fonte e os docs ficam em `RimWorld/_dev/src/<mod>`; `Mods/<mod>` é cópia gerada pelo deploy (só About, LoadFolders.xml, 1.6, Bin), e o upload continua pelo botão do jogo. Alternativa recusada: manter tudo e publicar pelo SteamCMD a partir de uma cópia limpa (exige login no SteamCMD e proíbe o botão do jogo).
- **RimWorld 1.6 e 1.7** (25/out/2026): manter as duas versões. O SDK .NET 10 foi instalado na máquina para compilar ("pode instalar o sdk").
- **Texturas** são geradas por mim (script `tools/gen_tex.py`); ele não edita sprites.
- **Balanceamento vanilla-friendly**; alcance vanilla calibrado contra mini-turret (28,9), fuzil (25,9), sniper (41,5), lança-granadas (~38,9).
- **Alcance no CE = o do próprio CE** ("ele está há muito tempo no jogo, vamos dar ele como balanceado"). Foi pedido comparar com armas reais; ficou decidido usar as turretas/armas do CE e do vanilla como régua, não proporção real.
- **Realismo** foi implementado antes de criar mais torretas (calor do cano, giro, dispersão) para que novas torretas só precisem preencher o template.
- **Calor no CE**: com os carregadores do CE as torretas quase nunca esquentam. Decisão dele: **deixar como está**, "posso balancear no futuro". Os números de T (segundos até superaquecer) foram escolhas minhas de design (M134 40 s, M240 60 s, M2 90 s, Mk19 120 s, Mk44 75 s), sem base em dado real.
- **Arco de tiro**: as quatro primeiras montadas (M240, M134, M2, Mk19) têm **360°** ("algumas dessas armas montadas e tripuladas possuem arco de 360; se todas possuírem, mantemos"). O sistema de arco limitado existe (vanilla `arcDegrees`, CE `CompFireArc`) para torretas futuras, mas está sem uso. Não funcionou bem em M2/Mk19 na época do teste.
- **Morteiro M252**: "se não for um morteiro com facilidade de mobilidade, onde podemos levar para outros mapas, ou montar de forma fácil, como realmente é um morteiro de 81 mm, não faz sentido termos isso". Por isso é minifiável, leve, barato e de montagem rápida.
- **Botão "atacar um lugar no mundo"** (do CE, em artilharia) não faz sentido para o M252 e para a bateria → escondido.
- **Bateria de foguetes guiados**: queria fogo **indireto em arco, como morteiro**, com o **mesmo alcance do morteiro do jogo** (vanilla 500 / CE 700), compensando com mais precisão e mais cooldown. Configuração base: a torreta de mísseis do mod Glitter Tech (já nos patches do CE).
- **Foguetes diretos** continuam existindo como torreta separada (80 mm S-8).
- TOW: alcance deve ser longo ("achei pequeno").
- CIWS: rajada maior (60). Depois (out/2026): no CE vira CIWS real, interceptando projéteis.
- Lote 4 pedido pelo usuário ("pode fazer todos"): ZU-23-2, Avenger/Stinger (contra drop pods), Goalkeeper, CIWS laser. Interceptação é só do CE; no vanilla essas torretas atiram no chão.
- **Lançamento mais realista** (pesquisa: Stinger soft launch ~8,5 m; TOW motor de voo ~7 m; foguetes em pod com lançamento quente): só efeitos visuais, porque a interceptação do CE assume voo linear.
- **Giro e energia realistas**: CIWS gira rápido (100 °/s) e consome mais (700 W); Bofors é manual, mais lento (25/20 °/s) e sem energia.
- **Bofors 40 mm L/60**: o usuário descreveu o antiaéreo naval de 40 mm com 2 ou 4 canos e atirador sentado entre eles; pediu **as duas versões** (duplo Mk 1 e quádruplo Mk 2). No CE intercepta **projéteis e drop pods** além do tiro no chão.
- Torretas pedidas depois do Mk44: TOW, foguetes 70 mm, CIWS 20 mm, morteiro 81 mm ("pode fazer os outros 4").

## Técnicas (minhas)
- **1.6 + 1.7 (25/out/2026):** conteúdo comum em `1.6/` e DLLs por versão em `Bin/<versão>`, o mesmo esquema do Strategic.
  - Não movi o conteúdo para `Common/`: assim nenhum caminho muda em defs, texturas, ferramentas e docs.
  - As referências vêm do `Krafs.Rimworld.Ref`, porque compilar a 1.6 sem o jogo 1.6 instalado exige referências de fora.
  - A 1.7 compila contra o CE 1.6 com fachadas, enquanto não houver CE 1.7.
- Uma camada CE separada, carregada por `LoadFolders IfModActive`, em vez de patches condicionais.
- Harmony só para: origem do projétil/clarão (`Projectile.Launch` prefix), giro (`TurretTop.TurretTopTick`), arco (`Building_TurretGun.IsValidTarget`/`OrderAttack`), filtro de gizmo do CE (`Building_TurretGunCE.GetGizmos`).
- `CompBarrelHeat` usa só API pública + reflexão em `burstCooldownTicksLeft`/`burstWarmupTicksLeft`/`ResetCurrentTarget` para funcionar nos dois mundos.
- Patch XML: `PatchOperationMakeGunCECompatible` para armas; ops manuais para o building. Detalhes em `Docs/CE_NOTES.md`.
- Sem `aimedBurstShotCount` (warning do CE), sem `noSnapshot` nas armas de burst > 1 não-artilharia (Mk19 quebrava). Artilharia CE (Glitter Tech) usa `noSnapshot` + `noSingleShot`.
- Mods do usuário que podem conflitar e já foram checados quando ele perguntou: a lista não foi registrada nos docs (o `Docs/STATUS.md` só guarda a linha "Ambiente").

## Gatling (out/2026)
- Modelo: Colt M1883 (10 canos, .45-70 Government, tambor Accles 104, ~600 rpm sustentado na manivela; arma ~90 kg). Fontes: Wikipedia "Gatling gun", American Rifleman "Model 1883 and No. 353 Gatling Guns".
- Equilíbrio: é a torreta de entrada. Exige só `Gunsmithing` (antes de `GunTurrets`), sem energia, aço + madeira + 2 componentes; em troca é mais fraca que a M240 (dano, AP, precisão, alcance). Abre o caminho do M134 (pré-requisito de `MA_Research_Rotary`).
- Sem rajadas (pedido do usuário, realismo): a Gatling atira enquanto gira a manivela. Modelado como tiro único com cooldown curto (vanilla e CE), precisão ruim e fumaça de pólvora negra por tiro; o limite é o calor (vanilla) e o tambor + calor (CE). No CE o modo de mira é `SuppressFire` (fogo de varredura), não `AimedShot`.
- CE: usa a munição .45-70 do próprio CE; alcance 55 = análogo rifle por ferrolho do CE (decisão "alcance CE usa o alcance do próprio CE").

## Aba "Militar" do Architect (2/nov/2026)
- Pedido do usuário: as torretas saem do Security e ganham a própria aba, compartilhada com o Mounted Arms Strategic. A categoria `MA_Military` (order 310, logo após Security) vive neste mod; o Strategic a usa por patch condicional (ver `../MountedArmsStrategic/Docs/DECISIONS.md`). Sem ícone, como as categorias do vanilla.

## Versionamento (13/nov/2026)
- Pedido do usuário: changelog e versão nas descrições da Oficina.
- SemVer. 1.0.0 = 1ª publicação na Oficina (7/nov/2026). MINOR = recurso novo, PATCH = só correção ou ajuste. Uma versão por dia com mudança visível (não sabemos quais dias foram enviados à Oficina; a próxima subida leva tudo).
- Fonte da verdade: `Docs/CHANGELOG.md` (inglês, texto de jogador, sem nomes internos nem "não testado"). Antes de cada "Atualizar na Oficina": subir `<modVersion>` no `About.xml`, o `CHANGELOG.md` e a seção Changelog da `WORKSHOP_DESCRIPTION.txt` juntos, à mão. A descrição precisa ficar abaixo de 8000 caracteres.

## Armas antieletrônicas e railguns (28/dez/2026)
- Pedido do usuário: armas de efeito eletrônico, principalmente contra mecanoides, e railguns baseadas em protótipos reais, com energia por disparo. Escolheu as três railguns: a leve e a média ficam aqui, a pesada no Strategic (só faz sentido com o tiro no mapa-mundo do CE).
- Energia real: 1 Wd = 86,4 kJ. ATLA 40 mm: 5 MJ armazenados = 60 Wd. General Atomics 10 MJ: 120 Wd, supondo que os 10 MJ sejam energia armazenada.
- A energia vem **só das baterias** e nunca passa de 10% da carga delas: esvaziar a bateria desligaria a colônia e a própria torreta.
- Alcance: o real (dezenas de km) não cabe no mapa. Tiro direto fica no teto de cada mundo: ~75 no vanilla e 119 no CE (anel e grade do jogo quebram acima). O Mk44 continua com mais dano por segundo; a railgun vale por alcance, velocidade e perfuração.
- Perfuração só na média, até 4 alvos, atingindo quem estiver atrás (inclusive colonos), com aviso na descrição. Referência indicada pelo usuário: **Combat Effects for CE** (CalaveraLoca, MIT); mesmo princípio (seguir voando depois do `Impact`, parar se a blindagem desviar), código nosso e regra determinística (RHA restante).
- Micro-ondas (Leonidas): cone de EMP que poupa pessoas e nunca as escolhe como alvo. No vanilla o ciclo (37 s) fica logo acima dos 36,7 s de adaptação do mecanoide à EMP. No CE é mais curto e mais fraco, porque lá a EMP também causa dano elétrico.
- O micro-ondas continua `Building_TurretGun` com o CE: a classe do CE lê o projétil da arma e daria exceção numa arma sem projétil.
- 30 mm iônica num `AmmoSet` próprio (`MA_AmmoSet_30x173mm_NATO`), sem alterar o do CE: outros mods usam o dele.

## Railguns refeitas (29/dez/2026, pedidos do usuário)
- **Fim do molde único de sprite**: arma nova é desenhada a partir de fotos do protótipo real, com silhueta, cor e base próprias. `gen_tex.py` segue como ferramenta; o que não se reaproveita é o desenho. Leve = torre facetada do JS Asuka com isolador azul; média = tubo bege da GA com disco na boca, em reboque.
- **Cabo encostado na arma**: `transmitsPower` faz da torreta um transmissor, que só entra na rede por contato (cabo ou bateria), nunca por fio a 6 células.
- Altura de tiro 0,85 no CE (a das torretas do próprio CE), só nas railguns; giro 45 e 30°/s.
- **Dano menor e dardo que atravessa sempre** (o usuário viu tudo morrer com um acerto): 170 → 110 e 240 → 170 no CE. Um APFSDS fino fura muito e deposita pouco num corpo mole; o CE também dá pouco dano a sabot (30x173: 58, contra 80 do AP). Quem é atravessado leva 50% (humano sem armadura) a 100% (perda de 75 mm RHA); quem para o dardo leva tudo. A leve passa a atravessar 2 (revê "perfuração só na média", 28/dez).
  - Contas: média contra tigre ~94 de dano (corpo de 116 no print do usuário) e contra centopeia ~156 antes da blindagem (anel de 195 no print). Humano atingido no tronco ainda morre, e isso é o esperado de um canhão. O vanilla manteve os danos.
- **Não depender do mod "Combat Extended: Real Hitboxes"** (3840583529, sugerido pelo usuário): muda todos os projéteis do CE e obrigaria o assinante a tê-lo. Fica opcional; a convivência com o nosso `Impact` não foi verificada.

## Nomes reais das railguns (30/dez/2026, pedido do usuário)
- Leve = "ATLA 40mm railgun"; média = "GA Blitzer railgun" (o Blitzer de 10 MJ da General Atomics); pesada (Strategic) = "BAE 32 MJ railgun". Mesmo padrão das outras torretas: designação real no rótulo.
- **Todo o resto (31/dez/2026, pedido do usuário):** nada de nome genérico em torreta, arma, pesquisa, munição ou receita, nos dois mods. Pesquisa leva o nome da arma que libera. Iron Beam e Leonidas ganham o fabricante (Rafael, Epirus). Só rótulos: defNames iguais. Ficam de propósito: "special warheads" (várias armas), tipos de ogiva, calibres e o tipo de dano "laser". O dardo comum às duas railguns é "ATLA/Blitzer".
- São protótipos sem designação militar: valem fabricante/órgão + calibre, nome ou energia. Só os rótulos mudaram; os defNames (`RailgunLight`/`Medium`/`Heavy`) ficam, por causa dos saves. Nos docs, "leve/média/pesada" segue valendo.

## Sprites refeitos a partir das armas reais (30/dez/2026, pedidos do usuário; vale para os dois mods)
- **Método**: o Gemini Web gera topo e base do zero (o usuário roda e devolve), com a ficha técnica da arma no prompt; um script recorta o magenta, põe o contorno, a escala real e o pivô. Escolhido entre: desenho por script, Hugging Face (inventa peças ou gira em perspectiva), Canva (o filtro barra armas) e Gemini repintando o nosso desenho.
- A busca do Gemini sozinha erra detalhe (perna do tripé M3, mira da ZU-23): por isso a ficha vai no prompt. Fichas e fontes em `sprites/research.json`.
- **Lançadores: só o módulo no chão**, sem veículo; o veículo fica para um addon futuro do usuário.
- **Canos em proporção real**, podendo passar da base (só visual).
- A bateria APKWS ganha arte própria (hoje usa a do B-8): um casulo russo de 80 mm não dispara foguete de 70 mm.
- **Escala (30/dez):** 1 célula = 1 m, mas armas pequenas são ampliadas para serem legíveis (M240 e M252 1,3x; M134 1,6x; Mk 19 1,2x) e o conjunto do M2 fica em 0,88x, para o tripé caber melhor em 2x2.
- **Retoques (30/dez):** proporção errada se corrige por script; só vista de lado volta ao Gemini (`Docs/sprites/PROMPTS_LOTE1_RETOQUES.md`).
- **Lote 2 (30/dez):** ZU-23-2 fica com as imagens já feitas (pedido do usuário). Avenger = torre desmontada, sem Humvee (pedido); Leonidas sem as rodas do reboque, pela mesma regra do módulo no chão (escolha nossa, reversível).
- Avenger e Stinger são pedidos na conversa do Iron Beam, depois de imagens já aceitas, porque o TOW só passou junto com outra imagem. Fundo transparente é testado só no topo do Leonidas, com a versão magenta garantida.

- **Altura de tiro 0,85 no CE para todas as torretas de `MA_TurretBase`** (30/dez/2026): o usuário relatou os sacos de areia bloqueando os tiros. É o valor das torretas do CE; parede cheia segue bloqueando. O M252 (tiro indireto) fica como está.
- **Escala do lote 2 (31/dez/2026):** Bofors e ZU-23-2 em 0,75x (em 1x a plataforma do Bofors cobriria a posição do operador); Avenger 0,95x; o resto 1 célula = 1 m. O domo do Phalanx (1 célula) e o Leonidas (2,1) não têm medida publicada: escolhidos para caber em 2x2.
- **Posição lateral dos canos (31/dez/2026, pedido do usuário):** projétil e clarão saem de cada cano desenhado, em rodízio; no Avenger, dos dois casulos. As medidas vêm do sprite e ficam em dois lugares com os mesmos números: `MuzzleExtension.barrels` (sem CE) e `MultiBarrelExtension` (CE).
- O CE desloca o tiro sem corrigir o ângulo; `Patch_ProjectileCE_BarrelsConverge` (`SourceCE/MuzzleCE.cs`) aponta cada cano para o alvo. Por isso o quádruplo pôde ir para o lugar desenhado.
- **Iron Beam é feixe (31/dez/2026, pedido do usuário):** acerto instantâneo, turquesa como a lente do sprite, sem chama de pólvora. Dano e penetração iguais aos de antes; o ferimento é queimadura (`MA_LaserBurn`, mesma armadura de bala). O `CE_Laser` do CE não serve: causa só 10% do dano em construção.
- No CE, a interceptação do laser tem 60% de chance por pulso (3 por rajada, ~94%): sem isso o acerto instantâneo seria certo.
- O feixe para em escudo de projétil também no CE (os lasers do próprio CE o ignoram): era assim com o pulso antigo. Limite aceito: só confere escudos até o alvo; feixe que erra e segue adiante atravessa escudo atrás dele.
- **Prompt de sprite no formato do ZU-23-2** (31/dez/2026): o usuário comparou no Bofors e achou bem melhor que a ficha técnica longa. O Gemini pesquisa e lista as proporções; o prompt só diz as peças, a vista, o eixo e o estilo.
- **Lote 3, estados Top0..N (31/dez/2026, escolha técnica):** o Gemini gera um topo e, por edição, o estado oposto; o script copia da edição só as bocas e monta os intermediários. Pedir cada estado mudaria o desenho entre eles.
- **Lote 3, munição visível:** faixa fina na ponta do lançador (uns 5% do comprimento), porque de cima as bocas não aparecem. Concessão de leitura.
- **Lote 3, fora:** `RailgunHeavy` e HVP, já refeitas e aprovadas pelo usuário. Sarmat com silo próprio é proposta opcional: a porta hexagonal do novo silo é do Minuteman.
- **Lote 3, variantes de ogiva:** uma imagem por míssil, faixa de cor por script; a mesma imagem serve de item e projétil no ATACMS e no Minuteman.
- **M270 com uma boca por baia (31/dez/2026, apontado pelo usuário):** são 2 mísseis, um por casulo. A tampa real imita seis tubos, mas isso confunde a contagem de munição.
- **Sarmat com arte própria** (31/dez/2026): o usuário gerou topo, base e míssil.
