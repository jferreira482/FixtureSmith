<p align="center"><img src="logo/logo-dark.png" alt="FixtureSmith" width="640"></p>

<p align="center">Make and convert lighting fixture personalities for <b>Avolites Titan</b>, <b>grandMA2</b>, <b>dot2</b>, <b>grandMA3</b> and <b>ChamSys MagicQ</b>.<br>Free, offline, in English and Portuguese.</p>

<p align="center"><a href="../../releases/latest"><b>Download for Windows</b></a> · <a href="https://ko-fi.com/Q8B72CLMP4">Buy me a coffee</a> · <a href="#português">Português</a></p>

![The channel map and editor](docs/img/app.png)

## What it does

- **Build a fixture** from a template, a channel list, or a form with any number of modes and instances.
- **Convert** between consoles: open `.d4`, `.xml`, `.xmlp`, `.gdtf` or `.zip` and save for another console. Modes, channels, zones, ranges, colours, default and Locate values carry over. Palettes, macros and gobo images do not.
- **Save for every console at once**, in one ZIP with a folder per console.
- **Check for mistakes** before you export: overlapping ranges, missing channels, a Locate value that lands on a reset.
- **Find and share personalities** in the Community tab, and save them for your console.
- **Read a manual** from photos, scans or a PDF, in the Windows app and in the web app. It runs on your device, without sending anything online. A PDF with text is read straight from the file. Treat the result as a first draft and compare every channel with the manual.

## Free and Pro

**FixtureSmith Pro** is coming soon for Windows: **10 €, paid once**, no subscription, updates included. It is not on sale yet. It has a 5-day trial with everything unlocked.

Today's free beta has everything listed above. When Pro comes out, a new free version 1.0 comes out too, and the features split like this:

| | Free 1.0 | Pro |
|---|:---:|:---:|
| Create a fixture, with any number of modes and instances | ✓ | ✓ |
| Convert a fixture between consoles | ✓ | ✓ |
| Check for mistakes before you export | ✓ | ✓ |
| Community personalities | ✓ | ✓ |
| Save for every console at once | – | ✓ |
| Read a manual from photos, scans or a PDF | – | ✓ |
| Printable sheet for Vista 3 | – | ✓ |
| Convert many fixtures at once: files, a folder or a ZIP | – | ✓ |

The free version stays free and open source. Questions: spoonapps.live@gmail.com

## What has been tested

This is a **beta**. Always try a personality with the real fixture before a show.

| Console | File | Status |
|---|---|---|
| Avolites Titan | `.d4` | Used on a real console with real fixtures |
| grandMA2 | `.xml` | Checked in grandMA2 onPC, not on a console with fixtures |
| dot2 | `.xml` | Checked in dot2 onPC 1.9, not on a console with fixtures |
| ChamSys MagicQ | `.gdtf` | Checked in MagicQ PC 1.9.7.3, not on a console with fixtures |
| grandMA3 | `.gdtf` | Checked in grandMA3 onPC 2.5.1, not on a console with fixtures |

**Known problem:** if pan or tilt is inverted in the original file, the direction is lost when you convert. Check it on the console, and invert it in Patch if needed. A fix is on the way.

**Vista 3** (Jands, Chroma-Q): the app makes a printable sheet, not a file to import. Vista does not let other programs import channels, so you enter them by hand in Vista Fixture Editor.

Tried it on your console? [Tell us how it went](../../issues/new/choose), good or bad.

## Install

1. Download `FixtureSmith.exe` from [Releases](../../releases/latest). There is nothing to install: open it and it runs in an Edge or Chrome window.
2. The file is not signed, so Windows may show a SmartScreen warning. If you would rather not run it, build it yourself (below).

Needs Windows 10 or 11. The Windows app reads manuals with the text reader that comes with Windows.

### Mac, Android, iPhone and iPad

Open the [web app](https://jferreira482.github.io/FixtureSmith/app/) and install it from the browser. It gets its own icon and works without internet. It does everything the Windows app does. To read manuals it uses [Tesseract](https://github.com/naptha/tesseract.js) in the browser: the first time, it downloads about 9 MB from this site, then it works offline too. [How to install it](https://jferreira482.github.io/FixtureSmith/#install).

| Device | Status |
|---|---|
| Windows 11 | Tested |
| iPhone | Tested, also without internet |
| Mac, Chrome | Tested without internet |
| Android | Tested, also without internet |

## Community personalities

Open **Community** in the app, search, open a fixture and save it for your console. To add yours, open it and press **Share the open fixture**: a GitHub form opens with the code filled in. GitHub checks the file, and it appears in the app once approved. Share only what you made, never files from the official libraries. Shared personalities are [CC0](community/README.md).

## Put the file on the console

| Console | Where it goes |
|---|---|
| Avolites Titan | `Documents\Titan\Personalities`, then restart Titan |
| grandMA2 | `gma2\library` on a USB stick, then Setup, Patch & Fixture Schedule, Fixture Types, import. One file per mode |
| dot2 | `dot2\library` on a USB stick, then Setup, Patch & Fixture Schedule, Add New Fixtures, Select other. One file per mode |
| grandMA3 | `grandMA3\gma3_library\fixturetypes` on a USB stick, then Patch, Fixture Types, import |
| ChamSys MagicQ | Any folder on a USB stick, then Setup, File Manager, USB Drive. Needs MagicQ 1.8.4.4 or later |

For Vista 3, choose it in the console list and open the saved `.html` sheet in a browser or print it. It lists every channel, value and range with the names used in Vista Fixture Editor.

## Privacy

Your fixtures stay on your device. The app goes online only when you open the Community tab, to download the list from GitHub. The web app also downloads its text reader from this site the first time you read a manual; your photos and PDFs never leave the device. Nothing of yours is sent unless you share a fixture and press Create on GitHub; then it is public. The Windows app opens a small local service on `127.0.0.1`, protected by a random key, only to read manuals.

The home page of the website counts visits and clicks on its main buttons with [GoatCounter](https://www.goatcounter.com/), without cookies. The app counts nothing, in the browser or on Windows.

## Build it yourself

No tools to install. In PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

`src/index.html` is the whole app and `src/App.cs` is the Windows wrapper. The interface is written in Portuguese, with the English text in the `E` table near the top of the script. To add a language, start there.

## Support

The free version of FixtureSmith stays free. If it saved you time on a load-in, you can [buy me a coffee on Ko-fi](https://ko-fi.com/Q8B72CLMP4).

## Licence

[GPL-3.0-or-later](LICENSE). You can use, change and share it. If you distribute a changed version, its source must stay open under the same licence. There is no warranty.

FixtureSmith is an independent project, not affiliated with Avolites, MA Lighting or ChamSys. Their names and trademarks belong to their owners. Please do not upload manuals or official libraries here.

---

## Português

Cria e converte personalidades de aparelhos de iluminação para **Avolites Titan**, **grandMA2**, **dot2**, **grandMA3** e **ChamSys MagicQ**. É gratuito, funciona sem internet e está em português e inglês.

![O mapa de canais e o editor](docs/img/app-pt.png)

**O que faz**

- **Cria um aparelho** a partir de um modelo, de uma lista de canais ou de um formulário com os modos e as instâncias que precisar.
- **Converte** entre consolas: abre `.d4`, `.xml`, `.xmlp`, `.gdtf` ou `.zip` e guarda para outra. Não passam paletas, macros nem imagens de gobos.
- **Guarda para todas as consolas de uma vez**, num ZIP com uma pasta para cada uma.
- **Vista 3** (Jands, Chroma-Q): faz uma folha para imprimir, com os canais, os valores e as faixas, para passar à mão no Vista Fixture Editor. Não é um ficheiro para importar, porque a Vista não o permite.
- **Avisa dos erros** antes de exportar.
- **Comunidade:** encontre personalidades de outros iluminadores e partilhe as suas. O envio é feito no GitHub e só aparece depois de aprovado. Partilhe só o que fez, nunca ficheiros das bibliotecas oficiais.
- **Lê um manual** a partir de fotos, digitalizações ou PDF, na app de Windows e na app web. Corre no seu aparelho, sem enviar nada para a internet. Um PDF com texto é lido diretamente do ficheiro. É um ponto de partida: compare todos os canais com o manual.

**Grátis e Pro**

O **FixtureSmith Pro** está para breve, para Windows: **10 €, pagos uma só vez**, sem mensalidade e com as atualizações incluídas. Ainda não está à venda. Tem 5 dias para experimentar tudo.

A beta gratuita de hoje faz tudo o que está na lista acima. Quando a Pro sair, sai também a versão gratuita 1.0, e as funções ficam divididas assim:

| | Grátis 1.0 | Pro |
|---|:---:|:---:|
| Criar um aparelho, com os modos e as instâncias que precisar | ✓ | ✓ |
| Converter um aparelho entre consolas | ✓ | ✓ |
| Avisar dos erros antes de exportar | ✓ | ✓ |
| Personalidades da Comunidade | ✓ | ✓ |
| Guardar para todas as consolas de uma vez | – | ✓ |
| Ler um manual a partir de fotos, digitalizações ou PDF | – | ✓ |
| Folha para a Vista 3 | – | ✓ |
| Converter vários aparelhos de uma vez: ficheiros, uma pasta ou um ZIP | – | ✓ |

A versão gratuita continua gratuita e de código aberto. Dúvidas: spoonapps.live@gmail.com

**Instalar:** descarregue o `FixtureSmith.exe` em [Releases](../../releases/latest) e abra-o. Não precisa de instalação. Como o ficheiro não está assinado, o Windows pode mostrar um aviso.

**Mac, Android, iPhone e iPad:** abra a [app no navegador](https://jferreira482.github.io/FixtureSmith/app/) e instale-a. Funciona sem internet e faz tudo o que a app de Windows faz. Para ler manuais, da primeira vez descarrega o leitor de texto (cerca de 9 MB). [Como instalar](https://jferreira482.github.io/FixtureSmith/#install).

**É uma versão beta.** Só a Avolites Titan foi usada numa consola com aparelhos reais. O grandMA2, a dot2, o grandMA3 e o MagicQ foram verificados no software para PC. Teste sempre com o aparelho real antes de um espetáculo e [conte como correu](../../issues/new/choose).

**Problema conhecido:** se o pan ou o tilt estiver invertido no ficheiro original, o sentido perde-se ao converter. Confirme-o na consola e, se for preciso, inverta-o no Patch. A correção está a caminho.

A versão gratuita do FixtureSmith continua gratuita. Se lhe poupou tempo numa montagem, pode [pagar-me um café no Ko-fi](https://ko-fi.com/Q8B72CLMP4).

Software livre com licença [GPL-3.0](LICENSE), sem garantia e sem ligação às marcas das consolas.

---

Made by [Spoon Apps](https://ko-fi.com/spoonapps). Questions / Dúvidas: spoonapps.live@gmail.com
