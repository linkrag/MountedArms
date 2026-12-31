# Ferramentas e fluxo


## Fonte (`_dev/src`) x cópia publicada (`Mods/`) — 7/nov/2026
- **Por quê:** o uploader da Oficina do jogo envia a pasta `Mods/<mod>` inteira, inclusive ocultas (`.git`), sem lista de exclusão (verificado no `Verse.Steam.Workshop` da 1.7: `SetItemContent(RootDir)`; quando assa os pacotes, `CopyFlattened` com `AttributesToSkip = None`). O 1º upload (7/nov) subiu `Docs/`, `Source*/`, `obj/`, `.git/`, `tools/`, `AGENTS.md` etc.
- **Layout:** o fonte (git, Source, Docs, tools, `1.6/`, `About/`, build) vive em `RimWorld/_dev/src/<mod>`; o workspace é `RimWorld/_dev/src` (fora de `Mods`, o jogo não lê). `RimWorld/Mods/<mod>` só tem `About/`, `LoadFolders.xml`, `1.6/` e `Bin/`.
- **Deploy:** `build.ps1` compila e chama `tools/deploy.ps1` (robocopy `/MIR` das quatro entradas e remoção de qualquer outra coisa no topo da cópia). `-Out` ou `-NoDeploy` pulam o deploy. Mudou só XML/textura/Keyed: `powershell -File tools/deploy.ps1`. **Nunca edite em `Mods/<mod>`**: o próximo deploy apaga. `tools/deploy.ps1` é cópia idêntica nos três mods (manter em sincronia).
- **`About/PublishedFileId.txt`:** o jogo grava na cópia de `Mods` no 1º upload; o deploy traz de volta para o fonte antes de espelhar (senão o próximo upload criaria um item novo). IDs: Mounted Arms 3835654835, Strategic 3835655252, Colony Organizer 3835654283.
- **Descrição da Oficina:** o jogo só envia a descrição na **criação** do item (`if (creating) SetItemDescription`); cada update reenvia título, `Preview.png`, tags e arquivos. O texto da Oficina fica em `Docs/WORKSHOP_DESCRIPTION.txt` (BBCode, inglês) e é colado à mão na página; `About.xml <description>` é só o texto do menu de mods do jogo.
- **Preview:** `About/Preview.png` 1280x720, < 1 MB (limite da Steam), gerado por `tools/gen_preview.py` com estilo comum aos três mods (faixa #15171A, Bahnschrift, linha de destaque por mod: dourado no MA, vermelho no Strategic, amarelo no Colony Organizer).
- **`1.6/Assets.zip*`:** pacotes que o jogo (Waylith) assa no upload; ignorados pelo git, vão junto no deploy.
- **Lições da mudança:** `Move-Item` de pasta com o VS Code aberto caiu em copiar-e-apagar e parou no meio (arquivos travados); terminado com `robocopy /E /MOVE`. O VS Code regenerou `Source/obj/Debug` sem o `Directory.Build.props` e isso quebrou o build (atributos de assembly duplicados): apague `Source*/obj` se aparecer.

## Compilar as DLLs (RimWorld 1.6 e 1.7)
`powershell -File build.ps1` (compila e publica a cópia em `Mods/`, ver acima), com o **jogo fechado** (ele trava as DLLs). Precisa do **SDK .NET 10**, instalado em 25/out/2026 com `winget install Microsoft.DotNet.SDK.10`, e de internet no primeiro build (pacotes NuGet). As DLLs são ignoradas pelo git.
- **Projetos:** um `.csproj` por DLL: `Source/MountedArms.csproj`, `SourceFx/MountedArmsFx.csproj` e `SourceCE/MountedArmsCE.csproj`.
- **Alvos (`Directory.Build.props`):**
  - `net472` = RimWorld 1.6 → `Bin/1.6/Assemblies`.
  - `net10.0` = RimWorld 1.7 → `Bin/1.7/Assemblies`.
  - A DLL só-CE vai para `Bin/<versão>/CE/Assemblies`.
- **Referências do jogo:** NuGet `Krafs.Rimworld.Ref`, `1.6.4871` e `1.7.4985-unstable`. Não precisa do jogo instalado. Quando o jogo atualizar, suba a versão no `Directory.Build.props` **dos dois mods** (cópias idênticas; manter em sincronia).
- **Harmony e CE:** vêm da pasta do Workshop (`2009463077/<versão>/Assemblies/0Harmony.dll` e `2890901044/Assemblies/CombatExtended.dll`). Nada disso é copiado para a saída.
- **Um CE por versão** (desde 28/dez/2026), no `Directory.Build.props`: `CombatExtended17` = a DLL da Oficina (17.8.0.0, só 1.7); `CombatExtended16` = `_dev/_refs/CombatExtended_1.6/CombatExtended.dll` (release oficial 16.7.4 do GitHub, porque a Oficina deixou de ter o CE da 1.6). Não passe `-p:CombatExtended`, porque valeria para as duas versões. As fachadas `UnityEngine.*` (`unity_facades.ps1`) saíram: o CE da 1.7 já referencia `UnityStubs`.
- **Opções:**
  - `-Version 1.6` ou `-Version 1.7`: compila só uma versão.
  - `-Out <pasta>`: compila em outro lugar; serve para checar o build com o jogo aberto.
  - `-CE17 <dll>`: compila a 1.7 contra outra DLL do CE.
  - `-Workshop <pasta>`: pasta `workshop/content/294100` de outra biblioteca Steam (Harmony e CE).
- **C#:** versão atual (Roslyn, `LangVersion latest`). O mesmo código compila para `net472` e para `net10.0`, então não use API que só exista no .NET 10; o build das duas versões acusa.
- **Determinístico:** o mesmo fonte gera o mesmo MD5 (o commit do git não entra na DLL: `IncludeSourceRevisionInInformationalVersion` false), e o `build.ps1` imprime o MD5 de cada DLL.
- **`dotnet build` direto:** funciona também (`dotnet build Source\MountedArms.csproj`, padrão Release, os dois alvos), sem o deploy.
- **`MountedArmsFx.dll` separada da principal:** é histórico. Ela era C# 5 quando só havia o csc do .NET Framework, e a `MountedArmsCE.dll` a referencia (`ProjectReference`, sem cópia). Juntar as duas mudaria o carregamento sem ganho imediato.

## Validadores
`python tools/check.py` e `python tools/check_ce.py` (env `RW_ROOT`, `CE_ROOT`). Falsos positivos conhecidos: `MISSING manWorkType Violent` e `XPATH MATCHES NOTHING` nos Conditionals de `comps` (bateria, Bofors, CIWS, ZU-23, Avenger, Goalkeeper, laser). Os defs de `1.6/CE/Defs` são lidos junto. `check_ce.py` precisa de `lxml` (`pip install lxml`).
`python tools/check_defnames.py`: falha se algum ThingDef termina em dígito (rodar SEMPRE antes de entregar).
**Chama da boca (CE):** `python tools/gen_muzzle_flame.py` gera `1.6/CE/Textures/MountedArms/MuzzleFlame.png`. **Feixe do laser:** `python tools/gen_laser_beam.py` gera `1.6/Textures/MountedArms/LaserBeam.png`.

**Sprites do Gemini:** `python tools/gemini_sprites.py ../../gemini_pics <saída> [<Nome>...]` recorta o magenta, corrige proporções, põe escala real, pivô, contorno e sombra, e gera Base/Top/Icon; imprime o `turretTopDrawSize` o `drawSize` da base e a distância da boca (`MuzzleExtension.distance`) para o XML (`Buildings.xml`); mudou uma arma da lista, atualize também `TURRETS` em `tools/gen_preview.py`. `check_ce.py` precisa de `RW_ROOT` e `CE_ROOT` no ambiente e lê a cópia publicada (rode depois do deploy). Medidas e correções por arma ficam na tabela `GUNS`; itens soltos, em `ITEMS`. Rode duas armas por processo, em paralelo. As imagens cruas ficam em `_dev/gemini_pics` (fora do git).

`python tools/gen_tex.py 1.6/Textures/MountedArms <Nome> [<Nome>...]` gera texturas. **Sempre passe os nomes**: a rodada completa altera PNGs antigos. No Strategic o script gera tudo: use uma pasta temporária e copie só as novas.

## Armadilhas
- Não faça grep/find recursivo em toda a pasta Steam (timeout).
- defNames não podem terminar em dígito.
- Git local sem identidade global: `git -c user.name=... -c user.email=... commit`.
- MSBuild: uma propriedade passada na linha de comando (`-p:ModBin=...`) não pode ser reatribuída dentro do projeto. Por isso a barra final vai numa derivada, `ModBinDir`.
- MSBuild: com `AppendTargetFrameworkToOutputPath` false, os dois alvos dividiam o mesmo `obj`. Por isso o `IntermediateOutputPath` tem `$(TargetFramework)`.
- Publicar no Workshop: só `About`, `LoadFolders.xml`, `1.6/` e `Bin/`; nada de `obj/`, `Source*/`, `tools/` ou `Docs/`.
- Em sessões na nuvem, deletar arquivos na máquina do usuário exige permissão; o git pode deixar `.lock`.
- Commits terminam com os trailers `Co-Authored-By`/`Claude-Session` indicados pelo ambiente.

## Limite da descrição da Oficina (verificado em 28/dez/2026)
- `Steamworks.Constants.k_cchPublishedDocumentDescriptionMax = 8000` (nota de alteração também 8000; título 129 com o terminador), lido com `ilspycmd` na `RimWorld\com.rlabrecque.steamworks.net.dll` que vem com o jogo.
- A conta é do texto cru, com as tags BBCode, em bytes UTF-8 (acento e travessão valem 2 a 3). Ao colar na página, o navegador manda cada quebra de linha como CRLF (2 bytes) e a Steam pode escapar `"`, `'`, `&`, `<`, `>` em HTML (`&quot;` = 6 bytes). Em 28/dez, 7.922 bytes com LF viraram 8.025 com CRLF e a Steam recusou. Por isso o limite de trabalho é **7.800 no pior caso** (CRLF + escape), medido pelo `check_docs.py`.
- Passou: (1) encurte as entradas **antigas** do Changelog da Oficina (um bullet por versão) e depois junte as mais antigas numa linha de resumo (`[b]1.0.0 - 1.2.0[/b] (datas): ...`); (2) nunca corte a descrição dos recursos nem a entrada nova. O log completo fica só no `Docs/CHANGELOG.md`.

## Scripts do workspace (`_dev/_tools`, fora do git)
- `python _tools/log.py [filtro] [--prev] [--all] [--info]`: ERROR/WARN do `Player.log`, sem repetição e com contagem; padrão = só o que cita os nossos mods.
- `python _tools/check_docs.py`: limites de tamanho dos docs, entradas já confirmadas que ficaram no STATUS e tamanho da descrição da Oficina.
