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
    'PowerGrid', 'PowerGridRead', 'HullConsole', 'HullConsoleRead', 'ShipPicRead', 'Panels', 'ReactionMonitor', 'ShipBlocks')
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
        # the rest of this file is the virtual screens' own: only the screen keys, IsAirlock and GasOf are used by the LCD screens
        $keys = [regex]::Match($text, '(?m)^    public const string Status = [^\r\n]*;')
        $air = [regex]::Match($text, '(?ms)^    /// <summary>\r?\n    /// An airlock:.*?>= 0;')
        $gas = [regex]::Match($text, '(?ms)^    /// <summary>The gas a tank holds.*?^    \}')
        if (!$keys.Success -or !$air.Success -or !$gas.Success) { throw "$name`: screen keys, IsAirlock or GasOf not found; Virtual Displays changed, update this script" }
        $text = @(
            'using System;', 'using Sandbox.Definitions;', 'using Sandbox.Game.Entities;', 'using Sandbox.Game.Entities.Cube;', '',
            'namespace ProtogenVirtualDisplays;', '',
            '/// <summary>The screens'' names inside the code, and what a tank holds.</summary>',
            'internal static class ShipApps', '{', $keys.Value, '', $air.Value, '', $gas.Value, '}', '') -join $nl
    }
    if ($name -eq 'ReactorApp') {
        # Virtual Displays patches the LCDs itself (sharpening, keeping them in range): every prefix here stands aside for
        # it, or two copies would run and could disagree
        $found = [regex]::Matches($text, 'private static void Prefix\([^)]*\)\s*\{')
        if ($found.Count -lt 2) { throw "$name`: the LCD prefixes not found; Virtual Displays changed, update this script" }
        for ($i = $found.Count - 1; $i -ge 0; $i--) {
            $text = $text.Insert($found[$i].Index + $found[$i].Length, "$nl        if (Plugin.VirtualDisplaysLoaded) return;")
        }
    }
    if ($name -eq 'CommsConsole') {
        # the filtered-chat log is turned on by a Virtual Displays setting only: leave it and its event listener out
        $call = [regex]::Match($text, '(?m)^[ \t]*// plus what a chat filter kept out[^\r\n]*\r?\n[ \t]*ChatLog\.AddMissing\(history\);\r?\n')
        $log = [regex]::Match($text, '(?ms)\r?\n/// <summary>\r?\n/// The Comms app''s own record of incoming chat\..*\z')
        if (!$call.Success -or !$log.Success) { throw "$name`: ChatLog not found; Virtual Displays changed, update this script" }
        $text = $text.Remove($log.Index, $log.Length) + $nl
        $text = $text.Remove($call.Index, $call.Length)
        # Docking Control's radio calls come through Virtual Displays' link to Docking Solutions, which isn't here
        $dock = [regex]::Match($text, '(?ms)^[ \t]*// Docking Control''s radio calls \(Docking Solutions\)[^\r\n]*\r?\n(?:[ \t]*//[^\r\n]*\r?\n)*([ \t]*)foreach \(var c in DockingLink\.ControlCalls\(\)\)\r?\n\1\{.*?^\1\}\r?\n')
        if (!$dock.Success) { throw "$name`: Docking Control's calls not found; Virtual Displays changed, update this script" }
        $text = $text.Remove($dock.Index, $dock.Length)
    }
    if ($name -eq 'CockpitRead') {
        # the cockpit keys can be clicked on virtual screens only: leave out the code that switches anything
        $press = [regex]::Match($text, '(?ms)^    /// <summary>A key pressed with the mouse.*?^    \}\r?\n\r?\n')
        if (!$press.Success) { throw "$name`: Press not found; Virtual Displays changed, update this script" }
        $text = $text.Remove($press.Index, $press.Length)
    }
    # the namespace only: the LCD script ids ("ProtogenVirtualDisplays.*") stay, so a screen keeps its app under either plugin
    $text = $text -replace '(?m)^namespace ProtogenVirtualDisplays;', 'namespace ProtogenShipScreens;'
    $text = $text -replace '(?m)^(using [^\r\n]*?)\bProtogenVirtualDisplays\.', '$1ProtogenShipScreens.'
    $text = "// Copied from Protogen Systems - Virtual Displays by Sync-FromVirtualDisplays.ps1: edit it there.$nl" + $text
    [IO.File]::WriteAllText((Join-Path $target "$name.cs"), $text, $utf8)
}
Write-Output "Copied $((Get-ChildItem -LiteralPath $target -Filter *.cs).Count) screen files from $Source"
