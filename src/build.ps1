# Makes FixtureSmith.exe from src/index.html, using only what comes with Windows
Add-Type -AssemblyName System.Drawing
$root = Split-Path $PSScriptRoot; $src = [System.Drawing.Image]::FromFile("$root\logo\icon-512.png")
$imgs = foreach ($n in 16,24,32,48,64,128,256) {
  $b = New-Object System.Drawing.Bitmap $n,$n; $g = [System.Drawing.Graphics]::FromImage($b)
  $g.InterpolationMode = 'HighQualityBicubic'; $g.PixelOffsetMode = 'HighQuality'; $g.DrawImage($src, (New-Object System.Drawing.Rectangle 0,0,$n,$n))
  $m = New-Object System.IO.MemoryStream; $b.Save($m, [System.Drawing.Imaging.ImageFormat]::Png); ,@($n, $m.ToArray())
}
$o = New-Object System.IO.MemoryStream; $w = New-Object System.IO.BinaryWriter $o
$w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]$imgs.Count); $at = 6 + 16 * $imgs.Count
foreach ($i in $imgs) { $d = [byte]($i[0] % 256); $w.Write($d); $w.Write($d); $w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]32); $w.Write([uint32]$i[1].Length); $w.Write([uint32]$at); $at += $i[1].Length }
foreach ($i in $imgs) { $w.Write([byte[]]$i[1]) }
[IO.File]::WriteAllBytes("$PSScriptRoot\app.ico", $o.ToArray()); $src.Dispose()
$fw = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$refs = @('System.Runtime','System.Runtime.WindowsRuntime','System.Runtime.InteropServices.WindowsRuntime','System.Threading.Tasks','System.IO','System.ObjectModel','System.Collections' | ForEach-Object { "/r:$fw\$_.dll" })
$refs += @('Foundation','Storage','Media','Graphics','Data','Globalization' | ForEach-Object { "/r:$env:WINDIR\System32\WinMetadata\Windows.$_.winmd" })
& "$fw\csc.exe" /nologo /codepage:65001 /target:winexe /platform:anycpu /optimize "/win32icon:$PSScriptRoot\app.ico" "/resource:$PSScriptRoot\index.html,app.html" /r:System.Windows.Forms.dll $refs "/out:$root\FixtureSmith.exe" "$PSScriptRoot\App.cs"
# the web version, served by GitHub Pages, is the same page plus what makes it installable
New-Item -ItemType Directory -Force "$root\docs\app" | Out-Null; $page = [IO.File]::ReadAllText("$PSScriptRoot\index.html")
$tags = '<link rel="manifest" href="manifest.webmanifest"><link rel="apple-touch-icon" href="apple-touch-icon.png"><meta name="theme-color" content="#000000"><meta name="apple-mobile-web-app-title" content="FixtureSmith">'
[IO.File]::WriteAllText("$root\docs\app\index.html", $page.Replace("</style>`n</head>", "</style>`n$tags`n</head>"))
