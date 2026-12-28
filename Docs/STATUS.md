# Status

> Só o que está **aberto**. Confirmou no jogo: mova a entrada para o fim de `Docs/archive/STATUS_2026.md` (regra "Docs enxutos" do `CLAUDE.md` do workspace). Limite: 10 KB.

Versão atual: **1.1.0** (28/dez/2026), 1.6 e 1.7. O usuário testa na 1.7 (CE 17.8.0.0 desde 25/dez; as confirmações abaixo foram com o CE 16.7.4); a 1.7 sem CE também já foi confirmada (26/out).

Já confirmados em jogo: M240, M134, M2, Mk 19, Mk44, Gatling, bateria APKWS (CE), interceptação do Phalanx (CE), botão Descarregar e nomes reais. O resultado e os números de cada teste estão no arquivo.

## Pendente de teste no jogo
0. **DLL compilada contra o CE 17.8** (28/dez): Descarregar e efeitos de lançamento continuam funcionando no CE.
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
5. **Railguns** (1.1.0; leve e média, com e sem CE):
   - cada tiro tira 60 / 120 Wd das baterias; sem bateria (ou a 10%) não atira e a inspeção avisa;
   - carga e desgaste intactos depois de salvar/carregar; no fim dos 200 / 120 tiros dá pane e o reparo zera o desgaste;
   - a média atravessa até 4 mecanoides em fila e para em parede; com CE, acertar animais não gera erro no log;
   - risco do dardo e clarão saem da ponta do cano; giro e tamanho do topo.
6. **Micro-ondas Leonidas** (1.1.0; com e sem CE): anel de alcance ao construir; atordoa mecanoides e torretas no cone; humanos ilesos e nunca alvos (nem colmeias de inseto); escudo pessoal cai; parede bloqueia; a bateria cai por pulso.
7. **30 mm iônica** (1.1.0, CE): aparece no Mk44 e no Goalkeeper, é fabricável e atordoa; as munições antigas de 30 mm continuam funcionando em torretas já construídas.

Números e defNames: `Docs/TURRETS.md`.

## Notas para testar interceptação (CE)
- Precisa da opção "Enable CIWS" do CE. Bofors e ZU-23 só interceptam tripulados. Os botões de "segurar fogo" de CIWS desligam a interceptação.
- O verbo só dispara se a posição prevista do projétil entra no alcance no próximo segundo e o tiro chega a tempo. Diagnóstico: modo de depuração do CE + "Draw intercept checks".

## Aberto
- A regra 8 do `AGENTS.md` diz que o `BarrelHeat` fica inerte no CE, mas `Source/BarrelHeat.cs` atua em qualquer `Building_Turret`. Rever.
- O calor da Gatling (rajada 1) talvez não conte os tiros no `BarrelHeat`: verificar.

## Pendente com o usuário
- "Atualizar na Oficina" e colar a `Docs/WORKSHOP_DESCRIPTION.txt`; confirmar que a cópia limpa de `Mods/` carrega sem erro.
