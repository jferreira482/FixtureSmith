<p align="center"><img src="logo/logo-dark.png" alt="FixtureSmith" width="640"></p>

<p align="center">Make and convert lighting fixture personalities for <b>Avolites Titan</b>, <b>grandMA2</b>, <b>dot2</b>, <b>grandMA3</b> and <b>ChamSys MagicQ</b>.<br>Free, offline, in English and Portuguese.</p>

<p align="center"><a href="../../releases/latest"><b>Download for Windows</b></a> · <a href="https://ko-fi.com/Q8B72CLMP4">Buy me a coffee</a> · <a href="#português">Português</a></p>

![The channel map and editor](docs/img/app.png)

## What it does

- **Build a fixture** from a template, a channel list, or a form with any number of modes and instances.
- **Convert** between consoles: open `.d4`, `.R20`, `.xml`, `.xmlp`, `.gdtf` or `.zip` and save for another console. Modes, channels, zones, ranges, colours, default and Locate values carry over. Palettes, macros and gobo images do not.
- **Check for mistakes** before you export: overlapping ranges, missing channels, a Locate value that lands on a reset.
- **Add photos** to your fixtures. They are kept in the Titan and grandMA3 files.
- **Back up and restore** your library.
- **Find and share personalities** in the Community tab, and save them for your console.

## Free and Pro

**[FixtureSmith Pro](https://ko-fi.com/spoonapps/shop)** is for Windows: **10 €, paid once**, no subscription, updates included. It has a 5-day trial with everything unlocked. It is a separate program with its own licence.

| | Free | Pro |
|---|:---:|:---:|
| Create a fixture, with any number of modes and instances | ✓ | ✓ |
| Convert a fixture between consoles | ✓ | ✓ |
| Check for mistakes before you export | ✓ | ✓ |
| Community personalities | ✓ | ✓ |
| Save for every console at once | – | ✓ |
| Read a manual from photos, scans or a PDF | – | ✓ |
| Printable sheet for Vista 3 | – | ✓ |
| Patch sheet and legend for WYSIWYG R44 | – | ✓ |
| Convert many fixtures at once: files, a folder or a ZIP | – | ✓ |

The free version stays free and open source. Questions: spoonapps.live@gmail.com

## What has been tested

Always try a personality with the real fixture before a show.

| Console | File | Status |
|---|---|---|
| Avolites Titan | `.d4` | Used on a real Tiger Touch with real fixtures. With versions 1.8.1 and 2.1.1, so far one 8-channel LED fixture |
| grandMA2 | `.xml` | Used on a real console with five real fixtures: a spot, a beam, a wash, an LED strobe and an LED par |
| dot2 | `.xml` | Checked in dot2 onPC 1.9, not on a console with fixtures |
| ChamSys MagicQ | `.gdtf` | Checked in MagicQ PC 1.9.7.3, not on a console with fixtures |
| grandMA3 | `.gdtf` | Checked in grandMA3 onPC 2.5.1, not on a console with fixtures |

**Fixed in 1.8.2 (grandMA2 and dot2):** files saved with 1.8.1 or earlier can make a light strobe when you press Highlight. To fix a file, open it in 1.8.2 and save it again. Checked on a real grandMA2 with a real spot.

**Vista 3** (Jands, Chroma-Q): Pro makes a printable sheet, not a file to import. Vista does not let other programs import channels, so you enter them by hand in Vista Fixture Editor.

Tried it on your console? [Tell us how it went](../../issues/new/choose), good or bad.

## Install

1. Download `FixtureSmith.exe` from [Releases](../../releases/latest). There is nothing to install: open it and it runs in an Edge or Chrome window.
2. The file is not signed, so Windows may show a SmartScreen warning. If you would rather not run it, build it yourself (below).

Needs Windows 10 or 11.

### Mac, Android, iPhone and iPad

Open the [web app](https://jferreira482.github.io/FixtureSmith/app/) and install it from the browser. It gets its own icon and works without internet. It does everything the free Windows app does. [How to install it](https://jferreira482.github.io/FixtureSmith/#install).

| Device | Status |
|---|---|
| Windows 11 | Tested |
| Windows 10 | Not tested yet |
| iPhone | 1.8.1 tried in the browser. Earlier versions also without internet |
| Mac | 1.8.1 tried in the browser. Earlier versions also without internet |
| Android | Earlier versions tested. 1.8.1 not yet |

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

## Privacy

Your fixtures stay on your device. The app goes online only when you open the Community tab, to download the list from GitHub. Nothing of yours is sent unless you share a fixture and press Create on GitHub; then it is public.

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
- **Converte** entre consolas: abre `.d4`, `.R20`, `.xml`, `.xmlp`, `.gdtf` ou `.zip` e guarda para outra. Não passam paletas, macros nem imagens de gobos.
- **Avisa dos erros** antes de exportar.
- **Fotografias** nos aparelhos, guardadas também nos ficheiros da Titan e da grandMA3.
- **Cópia de segurança** e reposição da biblioteca.
- **Comunidade:** encontre personalidades de outros iluminadores e partilhe as suas. O envio é feito no GitHub e só aparece depois de aprovado. Partilhe só o que fez, nunca ficheiros das bibliotecas oficiais.

**Grátis e Pro**

O **[FixtureSmith Pro](https://ko-fi.com/spoonapps/shop)** é para Windows: **10 €, pagos uma só vez**, sem mensalidade e com as atualizações incluídas. Tem 5 dias para experimentar tudo. É um programa à parte, com licença própria.

| | Grátis | Pro |
|---|:---:|:---:|
| Criar um aparelho, com os modos e as instâncias que precisar | ✓ | ✓ |
| Converter um aparelho entre consolas | ✓ | ✓ |
| Avisar dos erros antes de exportar | ✓ | ✓ |
| Personalidades da Comunidade | ✓ | ✓ |
| Guardar para todas as consolas de uma vez | – | ✓ |
| Ler um manual a partir de fotos, digitalizações ou PDF | – | ✓ |
| Folha para a Vista 3 | – | ✓ |
| Folha de patch e legenda para o WYSIWYG R44 | – | ✓ |
| Converter vários aparelhos de uma vez: ficheiros, uma pasta ou um ZIP | – | ✓ |

A versão gratuita continua gratuita e de código aberto. Dúvidas: spoonapps.live@gmail.com

**Instalar:** descarregue o `FixtureSmith.exe` em [Releases](../../releases/latest) e abra-o. Não precisa de instalação. Como o ficheiro não está assinado, o Windows pode mostrar um aviso.

**Mac, Android, iPhone e iPad:** abra a [app no navegador](https://jferreira482.github.io/FixtureSmith/app/) e instale-a. Funciona sem internet e faz tudo o que a app gratuita de Windows faz. [Como instalar](https://jferreira482.github.io/FixtureSmith/#install).

**O que foi testado.** A Avolites Titan foi usada numa Tiger Touch com aparelhos reais; com as versões 1.8.1 e 2.1.1, até agora só um aparelho LED de 8 canais. A grandMA2 foi usada numa consola real com cinco aparelhos reais: um spot, um beam, um wash, um strobe LED e um par LED. A dot2, o grandMA3 e o MagicQ só foram verificados no software para PC. **Corrigido na 1.8.2 (grandMA2 e dot2):** ficheiros guardados com a 1.8.1 ou anterior podem fazer a luz piscar quando carrega em Highlight. Para corrigir um ficheiro, abra-o na 1.8.2 e guarde-o outra vez. Confirmado numa grandMA2 real com um spot real. Teste sempre com o aparelho real antes de um espetáculo e [conte como correu](../../issues/new/choose).

A versão gratuita do FixtureSmith continua gratuita. Se lhe poupou tempo numa montagem, pode [pagar-me um café no Ko-fi](https://ko-fi.com/Q8B72CLMP4).

Software livre com licença [GPL-3.0](LICENSE), sem garantia e sem ligação às marcas das consolas.

---

Made by [Spoon Apps](https://ko-fi.com/spoonapps). Questions / Dúvidas: spoonapps.live@gmail.com
