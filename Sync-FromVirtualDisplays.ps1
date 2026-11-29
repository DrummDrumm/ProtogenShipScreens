# Copies the ship screens' source from Virtual Displays into ClientPlugin\Screens, so the two plugins draw the same screens.
# Virtual Displays is the source: change a screen there, run this, then build. Don't edit ClientPlugin\Screens by hand.
[CmdletBinding()]
param([string]$Source)
$ErrorActionPreference = 'Stop'
if (!$Source) {
    # Virtual Displays beside this folder, as its GitHub clone or under its full name; -Source points elsewhere
    $Source = 'ProtogenVirtualDisplays', 'Protogen Systems - Virtual Displays' |
        ForEach-Object { Join-Path $PSScriptRoot "..\$_\ClientPlugin" } | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
    if (!$Source) { throw 'Clone Virtual Displays beside this folder, or pass -Source <its ClientPlugin folder>.' }
}
if (!(Test-Path -LiteralPath (Join-Path $Source 'ReactorApp.cs'))) { throw "Virtual Displays source not found at $Source" }
$files = @(
    'ReactorApp', 'ReactorHolo', 'ShipApps', 'ShipConsole', 'DriveStatus', 'WeaponStatus', 'OrangeKit', 'GunWire', 'MwmMesh',
    'CommsConsole', 'Avionics', 'AvionicsRead', 'Cockpit', 'CockpitRead', 'ServicesConsole', 'ServicesParts', 'ServicesRead',
    'FeedControl', 'FeedControlRead', 'FireControl', 'FireControlRead', 'MasterControl', 'MasterControlRead', 'MasterReactor',
    'PowerGrid', 'PowerGridRead', 'HullConsole', 'HullConsoleRead', 'ShipPicRead', 'Panels', 'ReactionMonitor')
$target = Join-Path $PSScriptRoot 'ClientPlugin\Screens'
New-Item -ItemType Directory -Path $target -Force | Out-Null
Get-ChildItem -LiteralPath $target -Filter *.cs | Remove-Item -Confirm:$false
$utf8 = [Text.UTF8Encoding]::new($false)

# Cuts from the line holding $From up to (not including) the class's closing brace that is followed by $Before.
function Remove-Part([string]$text, [string]$name, [string]$from, [string]$before, [string]$instead) {
    $start = $text.IndexOf($from, [StringComparison]::Ordinal)
    if ($start -lt 0) { throw "$name`: '$from' not found; Virtual Displays changed, update this script" }
    $start = $text.LastIndexOf("`n", $start) + 1
    if ($before) {
        $end = $text.IndexOf($before, $start, [StringComparison]::Ordinal)
        if ($end -lt 0) { throw "$name`: '$before' not found; Virtual Displays changed, update this script" }
    }
    else { $end = $text.Length }
    $close = $text.LastIndexOf('}', $end - 1)
    if ($close -lt $start) { throw "$name`: no closing brace to keep" }
    return $text.Substring(0, $start) + $instead + $text.Substring($close)
}

foreach ($name in $files) {
    $path = Join-Path $Source "$name.cs"
    if (!(Test-Path -LiteralPath $path)) { continue }
    $text = [IO.File]::ReadAllText($path)
    $nl = if ($text.Contains("`r`n")) { "`r`n" } else { "`n" }
    # the virtual screens' half of these two: only their LCD side and the ship reading are wanted here
    if ($name -eq 'ReactorApp') {
        $text = Remove-Part $text $name 'the two places it''s drawn' 'internal static class ReactorLcd' ''
    }
    if ($name -eq 'ReactorApp') {
        # adding the scripts (at the first update, and again each world load) stands aside for Virtual Displays
        $line = 'var factory = MyTextSurfaceScriptFactory.Instance;'
        if (!$text.Contains($line)) { throw "$name`: '$line' not found; Virtual Displays changed, update this script" }
        $text = $text.Replace($line, "if (Plugin.VirtualDisplaysLoaded) return;$nl        $line")
    }
    if ($name -eq 'ShipApps') {
        # a drawing helper that sits among the reading code
        $card = $text.IndexOf('private static void JumpBar(', [StringComparison]::Ordinal)
        if ($card -lt 0) { throw "$name`: JumpBar not found; Virtual Displays changed, update this script" }
        $from = $text.LastIndexOf('/// <summary>', $card, [StringComparison]::Ordinal)
        $from = $text.LastIndexOf("`n", $from) + 1
        $to = $text.IndexOf("$nl    }$nl", $card, [StringComparison]::Ordinal) + "$nl    }$nl".Length
        $text = $text.Remove($from, $to - $from)
        $keep = "    private static readonly Color Warn = new Color(255, 90, 60);$nl    internal static Color WarnColour => Warn;$nl"
        $text = Remove-Part $text $name '// ------------------------------------------------------------------ drawing' '' $keep
    }
    # the namespace only: the LCD script ids ("ProtogenVirtualDisplays.*") stay, so a screen keeps its app under either plugin
    $text = $text -replace '(?m)^namespace ProtogenVirtualDisplays;', 'namespace ProtogenShipScreens;'
    $text = $text -replace '(?m)^(using [^\r\n]*?)\bProtogenVirtualDisplays\.', '$1ProtogenShipScreens.'
    $text = "// Copied from Protogen Systems - Virtual Displays by Sync-FromVirtualDisplays.ps1: edit it there.$nl" + $text
    [IO.File]::WriteAllText((Join-Path $target "$name.cs"), $text, $utf8)
}
Write-Output "Copied $((Get-ChildItem -LiteralPath $target -Filter *.cs).Count) screen files from $Source"
