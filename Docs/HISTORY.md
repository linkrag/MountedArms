# Histórico de bugs e correções


## Oficina e fonte fora de Mods (7/nov/2026)
- 7/nov/2026 (Oficina): o uploader do jogo enviou a pasta inteira do mod (Docs, Source, obj, .git, tools, AGENTS.md); não existe lista de exclusão (lido no `Verse.Steam.Workshop` 1.7). Fonte movido para `RimWorld/_dev/src/<mod>` e `Mods/<mod>` virou cópia limpa (`tools/deploy.ps1`). Lições: `Move-Item` com o VS Code aberto parou no meio (terminado com `robocopy /E /MOVE`); o VS Code gerou `Source/obj/Debug` sem o `Directory.Build.props` e o build acusou atributos de assembly duplicados até apagar essas pastas. A descrição da Oficina só é enviada na criação do item.

## Lições do Strategic, lote 11 (26/out/2026)
- **Salva do CE travada no 1º tiro:** o `LockRotationAndAngle` reaproveita a mira do 1º tiro em toda a rajada contra célula ou prédio. Aumentar o `circularError` só desloca a salva inteira; o espalhamento por míssil tem de ser feito no verbo (`Verb_ShootGuidedCE.ShiftTarget`).
- **Bomb ×4:** o Bomb multiplica o dano por 4 em prédios e plantas. Para tirar HP exato, use um DamageDef próprio com fatores 1 (`MAS_BlastWave`).
- **`TakeDamage` × `Destroy`:**
  - O `TakeDamage` letal chama o `Kill`; o `Destroy(KillFinalize)` não.
  - Boomshroom (Odyssey) e coisas com `explodeOnKilled` explodem no `Kill`.
  - `CompExplosive.destroyedThroughDetonation = true` faz a coisa virar destroço sem explodir.
- **Parede de montanha imortal:**
  - Nunca segure um sustentador de teto em 1 de HP: depois disso o dano vira 0 e ele nunca mais cai.
  - O desabamento vanilla roda no `MapPreTick` do tick seguinte. Derrubar todos os sustentadores no fim da onda dá um desabamento só.
- **Fallout do Rimatomics:** o `NuclearStrike` só cria o `NuclearFallout` com `Yield > 150` (o mesmo limite liga a explosão completa em long events). O fallout dele tem taxa constante, e o toxic buildup multiplica pela `ToxicEnvironmentResistance`, então é 0 para quase todos; quem mata é a radiação (`DubUtils.applyRads`). Antes de culpar a versão do jogo, leia o IL das duas versões. Depois do `FatalRad`, o `applyRads` joga toda dose nele: radiação contínua mata em horas.
- **Explosão do Rimatomics acima de Yield 150** (`NuclearStrike.BlastWaveThing`, long events): `TakeDamage` em tudo do mapa sem tirar o teto antes → "already-destroyed", pedaços de rocha num mapa nulo e fragmentos do CE fora do mapa. Use a `HeavyBlast`. O `GenRadial.RadialCellsAround` só vai até ~r120: raios maiores precisam listar as células do mapa.
- **Explosões com raio do tamanho do mapa (Strategic, 27–28/out):**
  - O orçamento de coisas por tick contava rocha e coisas indestrutíveis. Num mapa com montanha, a onda da W78 levava segundos e parecia fraca. Conte só o que leva dano.
  - Com R 151/250, bases inteiras em montanha entram no raio. Dano de zona sem olhar o teto matava quem estava dentro. Teto de montanha tem de ser abrigo.
- **Shell quebrado em sessão longa:**
  - Se Bash, PowerShell e Write falham com ENOENT em `%TEMP%\claude\<sessão>\tasks`, a pasta temporária da sessão foi apagada.
  - Só Read, Grep e Edit continuam funcionando, e os subagentes também falham.
  - Não insista: atualize os docs e abra uma sessão nova para compilar e commitar.

1. Mk19 mirava e não disparava (CE) → `FireModes` incorreto; resolvido com `aiUseBurstMode FALSE`, `aiAimMode AimedShot`, `noSingleShot`.
2. DLL antiga em jogo → conferir md5 após copiar; commitar com novo nome e `mv`.
3. `ShotsPerBurst` é protected → usa `shots=1` por tick.
4. Warning `aimedBurstShotCount` ≥ burst → removido.
5. Arco de tiro limitado não funcionou em M2/Mk19 → abandonado; todas 360°.
6. Calor nunca dispara no CE por causa do tamanho dos carregadores → mantido.
7. "Not enough squares ... 79.9" (TOW vanilla) → alcance 71,9; "radius ring 120" (TOW CE) → 100.
8. NRE `CompChangeableProjectile.GetParentStoreSettings` (M252 CE) → `fixedStorageSettings` na gun.
9. "Atacar mundo" no M252 → `CeGizmoFilter`.
10. Foguetes 70 mm APKWS direto em CE: voo >1 min → S-8 80 mm.
11. Bateria: vanilla "Not enough squares 254" → `ai_combatDangerous` false + `placeWorkers` Inherit=False. CE: tiros fora do mapa → APKWS com speed 173 (Launch usa Max(carga, speed)) e gravityFactor 1; projétil próprio com speed 0 + gravityFactor 5 (pendente de teste).
14. Interceptação não abatia a retaliação → opção do CE "Enable CIWS" estava desligada; ligada, o Phalanx abate.
15. (Strategic) Minuteman errava 30+ células no mapa-mundo → penalidades fixas de luz/fumaça e erro de distância do tiro global do CE; resolvido com `Verb_ShootGuidedCE`.
16. (Strategic) Minuteman convencional r24,9 derrubava o FPS no impacto → raio 19,5 (limite = Tomahawk do CE).
17. Efeitos de lançamento: a DLL principal usa C# 6 e a máquina só tem C# 5 → nova `MountedArmsFx.dll` separada em vez de recompilar a principal.
18. (Strategic) Minuteman travou o jogo: desabamento de teto em cascata e rocha natural destruída → teto arrancado antes, HP direto, rocha intocada.
19. Chama dos foguetes no meio do sprite: `CompProjectileFleck` do CE usa o deslocamento do tick × originOffset → `CompProperties_Exhaust` no bocal.
20. (Strategic) Explosões grandes passaram a usar zonas reais de sobrepressão (Kingery-Bulmash), em todos os mísseis de grande impacto.
21. (Strategic) Explosão por zonas feita num tick só: ~1 s de travamento e sem efeito visual → onda de choque espalhada em ticks, com efeito vanilla por célula.
22. O jogo local passou para o 1.7 (sem `RimWorldWin64_Data` e sem Unity), e os scripts csc/mcs deixaram de funcionar. Foram trocados pelo SDK .NET 10 com alvo duplo (`net472` e `net10.0`, referências `Krafs.Rimworld.Ref`) e DLLs em `Bin/<versão>`. A 1.7 compila contra o CE 1.6 com fachadas.
    - Bug no meio do caminho: `-p:ModBin` passado na linha de comando não podia ser reatribuído no props, e a saída foi para `ma-bin1.6`. Corrigido com a propriedade derivada `ModBinDir`.
    - A revisão independente (26/out) achou mais quatro problemas:
      - o SDK gravava o commit do git na DLL (o MD5 mudava a cada commit);
      - os dois alvos dividiam o mesmo `obj` (um build sem `-f` pôs uma DLL net10 em `Bin/1.6`, 1 vez em 19);
      - `.gitignore` com `bin/`, que no Windows ignorava `Bin/` inteira;
      - `-Out` relativo era resolvido em cada pasta de projeto.
      Os quatro foram corrigidos.
23. Nova torreta Gatling (Colt M1883) com números das fontes reais (10 canos, .45-70, tambor Accles 104, ~600 rpm sustentado); posicionada como a torreta mais antiga (só Gunsmithing) e pré-requisito do M134.
24. Gatling no CE atirava mais devagar que no vanilla: em torreta, `AimedShot` soma 30–240 ticks de mira a cada rajada (`Verb_ShootCE`), e em tiro único cada tiro é uma rajada → `aiAimMode SuppressFire` (como as torretas M240B/AGS-30 do CE).
13. Erro meu (lote 4): `MA_Turret_ZU23`, `MA_Gun_ZU23`, `MA_Ammo_FIM92`, `MA_Bullet_FIM92` (e `MAS_*_M777` no Strategic) terminavam em dígito → config error no carregamento. Renomeados para `_ZU23_AA`, `_FIM92_Stinger`, `_M777_Howitzer`; criado `tools/check_defnames.py`.
12. Erro meu: replace-all trocou o burst do Mk19 (4→6) em vez da bateria; corrigido por sed por linha.
- 13/nov/2026: o Stinger (x4) herdava o passo 20 de "Até X" do `AmmoRecipeBase` do CE; declarado `targetCountAdjustment` 4. Lição: toda receita sobre o `AmmoRecipeBase` do CE precisa declarar o passo igual ao lote.
- 28/dez/2026: o build da 1.6 quebrou sozinho (CS0012, `Vector3` em `UnityStubs`) porque a Oficina trocou o CE pelo 17.8, só 1.7. Lição: a DLL de terceiros da Oficina muda sem aviso; a referência de uma versão que o jogo local não roda fica congelada em `_dev/_refs`.
- 28/dez/2026 (Strategic): o texto da ogiva EMP dizia "Harmless to flesh", mas no CE a EMP dá 25% de dano elétrico em carne. Lição: conferir no DamageDef do CE antes de prometer efeito na descrição.
- 28/dez/2026 (railguns e micro-ondas, achados por revisão antes do teste):
  - `AverageSharpArmor` do CE dá NRE em pawn sem `apparel` (todo animal) e ignora a blindagem natural (mecanoides): some `ArmorRating_Sharp` e leia o do CE só com `apparel`.
  - Percentual de saúde não serve para saber se o tiro feriu: parte sólida destruída (membro de mecanoide) não o reduz. Conte também `Hediff_MissingPart`.
  - No `Impact` de um projétil interceptado, `ExactPosition` já é o fim do passo (até 30 células fora da tela): use a posição do alvo.
  - "Qualquer EMP derruba o escudo pessoal" só vale no vanilla; no CE a energia cai em proporção ao valor.
  - Para aplicar efeito em quem o verbo pode mirar, use a regra do próprio verbo (`TryFindShootLineFromTo`), que conta quem se inclina na quina.
- 28/dez/2026 (Strategic, railgun pesada, achados por revisão antes do teste):
  - no `Impact`, `ExactPosition` fica na face do prédio e, voando para oeste ou sul, cai na célula vizinha: aplique o dano no `hitThing`.
  - campo de XML que só existe no CE da 1.7 (`cannotLaunchThroughRoof`) dá erro vermelho na 1.6: vai em `1.6/Only17/Patches`.
- 29/dez/2026 (railguns leve e média, CE): miravam e não atiravam, mesmo com `AimedShot`. O save do usuário mostrou capacitor cheio, alvo forçado e rajadas iniciadas sem tiro; o único tiro acertou a Leonidas aliada na frente.
  - No CE o tiro sai da altura do prédio (`fillPercent`). Com 0,5, saco de areia (0,55) ou outra torreta corta a linha; `TryCastShot` falha calado e a torreta segue mirando → 0,85.
  - "Mira e não atira" tem mais de uma causa: veja primeiro `lastShotTick` x `lastAttackTargetTick` no save (alvo tentado sem tiro = linha de tiro).
- 29/dez/2026 (Strategic): projétil `flyOverhead` com `gravityFactor` 8 voa como obus. Trajetória reta pede um `trajectoryWorker` próprio, e a posição tem de ser limitada ao alvo: a 6,7 células por tick, o último tick arredondado passaria dele.
- 29/dez/2026 (Strategic, achado por revisão): mudou a velocidade real do voo, mude também a antecipação do CE (`ShiftVecReport.shotSpeed`), senão o tiro cai células à frente do alvo andando. Tiro ao mundo não pode ser limitado ao `Destination`: precisa sair do mapa.
- 29/dez/2026 (Strategic, railgun pesada, CE): aviso "has null verb, overriding AP" no log. O CE lê a penetração contundente em `dinfo.Weapon.projectile`: ao criar um `DamageInfo` de projétil, passe a **def do projétil** (não a da arma) e dê a ela `armorPenetrationBlunt`; `damageAmountBase` precisa ser o dano de referência.
- 29/dez/2026 (railguns no CE, achados por revisão antes do teste): a 500 células/s cada tick anda 8,3 células.
  - `ProjectileCE.Tick` destrói o projétil que sairia do mapa **antes** de checar colisão: quem está nas últimas células escapa. O `RailDirectTrajectoryWorker` para na borda primeiro.
  - Projétil que atravessa com `ticksToImpact` < 0 pula a checagem do trecho: force ao menos 1 ao limpar `landed`.
  - O CE ignora colisão nos primeiros 20% do caminho (`minCollisionDistance`) e mira por cima da cobertura (`GetTargetHeight`): os dois atrapalham um tiro que atravessa (corrigidos na pesada; na leve e na média os 20% ficam, protegem quem está ao lado da torreta automática).
- 30/dez/2026 (Strategic, railgun pesada): todos os acertos na perna. No CE, o modo "automático" (`GetTargetHeight`) compara a roupa mais blindada de tronco, cabeça e pernas; se a **mesma peça** cobre tronco e pernas, cai no ramo "pernas". Só vale para torreta tripulada ou atirador com precisão ≥ 2,45, por isso a leve e a média não têm isso.
- 30/dez/2026: erro "penAmount or armorAmount are zero for Sharp on VAEA_Apparel_MiniTurretPack" ao acertar com a railgun: **não é nosso**. O CE avisa uma vez quando qualquer tiro atinge uma peça com blindagem 0 (acessório do Vanilla Apparel Expanded); o dano sai normal.

## Com CE o tiro aparecia no meio da arma (30/dez/2026)
- **Causa:** `MuzzleExtension` só age no projétil vanilla. No CE a origem é o centro da torreta mais o `MultiBarrelExtension` da gun (0,6 na maioria), e o clarão fica na célula do prédio. Com os canos em tamanho real, a boca passou desse ponto.
- **Correção:** só visual (`SourceCE/MuzzleCE.cs`): esconde o projétil e a chama (`CompProjectileFleck`) até a boca e leva o clarão e a fumaça para lá. A origem real não muda, para não pular cobertura próxima.
- **Lição:** a primeira versão somou o cano duas vezes, por ignorar o `MultiBarrelExtension`; a revisão pegou. Distância que falta = `MuzzleExtension.distance` - avanço do `MultiBarrelExtension`. Cano novo: mude só o `distance`.
- **2ª rodada (30/dez):** esconder o projétil até a boca fez o tiro surgir 2 a 3 células adiante, porque a bala voa isso por tick e o CE nem desenha o 1º quadro de torreta tripulada. Agora ele é desenhado na boca enquanto está dentro do cano. **Lição:** projétil rápido não se esconde, se reposiciona.
- O clarão existia (nenhum mod o remove), mas o `ShotFlash` é um brilho difuso de 0,1 s; ganhou uma chama própria (`MA_Fleck_MuzzleFlame`). A APKWS não tinha `MuzzleExtension`, por isso saía do meio.
- Os sacos na frente seguravam os tiros: altura 0,5 (`fillPercent`) contra 0,55 a 0,65 do saco. Agora 0,85 na `MA_TurretBase` com CE.

## Laser de interceptação no CE precisa de classe própria (31/dez/2026)
- `VerbCIWS` só aceita `ProjectileCE_CIWS`, e o `RayCast` do CE só aceita `LaserBeamCE` (com outra classe dá NRE). Solução: `ProjectileCE_LaserCIWS` troca o `RayCast` (`SourceCE/LaserCE.cs`).
- A assinatura do `RayCast` difere entre o CE da 1.6 e o da 1.7: `#if NET472`.
- Outros buracos do tiro instantâneo, achados na revisão: o `RayCast` ignora escudos (`StoppedByShield`), o `VerbCIWS` continua a rajada com o alvo já destruído (`Verb_LaserCIWS`) e, sem CE, erro para fora do mapa sumia sem feixe.
- Em tiro íngreme a torreta aponta para onde a granada é **vista** (altura vira +z) e o projétil sai pelo rumo no solo, às vezes oposto. Os primeiros quadros são desenhados a partir do cano (`MuzzleStart`); o voo real não muda.
- **Lição:** o topo da torreta aponta para a **direita** na textura. Medir cano: frente = x, lateral = y (para baixo = direita da arma).

## Strategic: projétil saindo do meio do lançador (31/dez/2026)
- Prints do usuário: o CE lança do centro e desenha altura como norte, então o míssil nascia no meio e torto em relação ao tubo. Corrigido só no desenho (`LaunchTube.cs`, `LAUNCH.md`).
- **Lição (revisão):** os estilhaços do CE (`CompFragments`) também passam pelo `ProjectileCE.Launch` de 8 argumentos, com o operador como `launcher`. Para saber se o tiro saiu da arma, compare `equipment` com `turret.Gun`.
- **2ª rodada:** a saída pela boca se juntava ao arco do CE e, atirando para o sul, dava uma volta para o norte (o usuário achou horrível). M270, HIMARS e M777 passaram a voar reto até o alvo. **Lição:** efeito visual estranho que já se vê na simulação se corrige ou se pergunta antes de entregar; não se descreve como esperado.
