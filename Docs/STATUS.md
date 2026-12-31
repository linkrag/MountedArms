# Status

> Só o que está **aberto**. Confirmou no jogo: mova a entrada para o fim de `Docs/archive/STATUS_2026.md` (regra "Docs enxutos" do `CLAUDE.md` do workspace). Limite: 10 KB.

Versão atual: **1.1.3** (31/dez/2026), 1.6 e 1.7. O usuário testa na 1.7 (CE 17.8.0.0 desde 25/dez; as confirmações abaixo foram com o CE 16.7.4); a 1.7 sem CE também já foi confirmada (26/out).

Já confirmados em jogo: M240, M134, M2, Mk 19, Mk44, Gatling, bateria APKWS (CE), interceptação do Phalanx (CE), botão Descarregar e nomes reais. O resultado e os números de cada teste estão no arquivo.

## Pendente de teste no jogo
1. **Aba "Militar"** do Architect (`MA_Military`, 2/nov): todas as torretas nela, inclusive o M252 e os prédios do Strategic.
2. **Munição do Stinger** (13/nov): "Até X" anda de 4 em 4 mesmo sem o Colony Organizer.
3. **Torretas não confirmadas:**
   - BGM-71 TOW (CE): agora dispara (`AimedShot`).
   - B-8 (CE): `AmmoSet_80mmRocket_direct`.
   - M252 (CE): sem NRE e sem o botão "atacar mundo".
   - Bofors 40 mm duplo/quádruplo e ZU-23-2: tripulados; no CE interceptam projéteis e drop pods.
   - Avenger: no CE intercepta também mísseis e granadas (`VerbCIWSProjectile`; antes só drop pods).
   - Goalkeeper e Iron Beam (CE): interceptam projéteis.
4. **Efeitos de lançamento** (só visual): chama no bocal do APKWS indireto, ejeção e ignição do Stinger (inclusive em tiro íngreme no CE), TOW, B-8.
5. **Railguns leve e média** (refeitas na 1.1.1; com e sem CE):
   - nomes reais (1.1.2): "ATLA 40mm railgun" e "GA Blitzer railgun" na torreta, na pesquisa e na munição;
   - CE: alvo ordenado atrás de parede mostra "Sem linha de tiro" na inspeção;
   - isoladas de cabo e bateria não ligam (a inspeção mostra 0 Wd armazenados); torreta de save antigo em cima de um cabo: reconstruir;
   - 60 / 120 Wd por tiro, nunca abaixo de 10% da bateria; carga e desgaste após salvar/carregar; pane aos 200 / 120 tiros;
   - o risco luminoso segue atrás do primeiro alvo e para em parede; sem CE, atravessam 2 e 4 (com CE, confirmado);
   - dano novo no CE (leve 110, média 170; metade em humano sem armadura): tigre e centopeia não devem mais cair sempre com um tiro.
6. **Sprites do lote 1 sem CE** (1.1.2; com CE confirmado em 30/dez): tiro e clarão saem da boca do cano; inimigo colado no Mk44 ainda é atingido.
7. **Sprites do lote 2** (1.1.3): com CE, prints de 31/dez mostram Bofors, ZU, Phalanx, Goalkeeper, Iron Beam e Avenger encaixados, com tiro na boca. Faltam:
   - Leonidas e item Stinger; os ícones; tudo sem CE.
8. **Correções de 31/dez** (1.1.3, com e sem CE):
   - Bofors duplo, quádruplo e ZU: clarão no cano que atirou, em rodízio; os tiros convergem no alvo e acertam perto e longe;
   - Avenger: mísseis saem dos casulos, um de cada vez, e seguem interceptando;
   - Iron Beam: feixe turquesa contínuo na rajada, sem chama; queima alvos no solo e derruba granadas/mísseis (CE); para em escudo de mecanoide. Em save antigo com Iron Beam no CE, um aviso "Replaced verb" no log é esperado uma vez.

Números e defNames: `Docs/TURRETS.md`.

## Notas para testar interceptação (CE)
- Precisa da opção "Enable CIWS" do CE. Bofors e ZU-23 só interceptam tripulados. Os botões de "segurar fogo" de CIWS desligam a interceptação.
- O verbo só dispara se a posição prevista do projétil entra no alcance no próximo segundo e o tiro chega a tempo. Diagnóstico: modo de depuração do CE + "Draw intercept checks".

## Aberto
- **Sprites, próximo passo: lote 3 (Strategic)**, prompts a escrever.
- **Estrutura de prompt decidida (31/dez): a do ZU-23-2** (`Docs/sprites/PROMPTS_LOTE2_ZU.md`). Usar no lote 3.
- A regra 8 do `AGENTS.md` diz que o `BarrelHeat` fica inerte no CE, mas `Source/BarrelHeat.cs` atua em qualquer `Building_Turret`. Rever.
- O calor da Gatling (rajada 1) talvez não conte os tiros no `BarrelHeat`: verificar.

## Pendente com o usuário
- "Atualizar na Oficina" e colar a `Docs/WORKSHOP_DESCRIPTION.txt`; confirmar que a cópia limpa de `Mods/` carrega sem erro.
