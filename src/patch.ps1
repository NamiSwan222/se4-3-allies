# Makes changed\SE4AIM.exe from the original in mod\. Needs Mono.Cecil.dll (any 0.11 build).
param([Parameter(Mandatory)][string]$Cecil, [string]$Out)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
if (-not $Out) { $Out = Join-Path $root 'changed\SE4AIM.exe' }
New-Item -ItemType Directory -Force (Split-Path $Out) | Out-Null
Add-Type -Path $Cecil
$src = Join-Path $root 'mod\SE4AIM.exe'
if ((Get-FileHash $src).Hash -ne 'BC7EABF1A82BE31044861DD42D7A9C12E792D2B86D80F438C6CE5EFB7E52D77B') { throw 'mod\SE4AIM.exe is not the original 0.7.1.' }
$m = [Mono.Cecil.ModuleDefinition]::ReadModule($src)
$ops = [Mono.Cecil.Cil.OpCodes]

function Get-Method($type, $name) {
  $r = @($m.GetType($type).Methods | Where-Object { $_.Name -eq $name })
  if ($r.Count -ne 1) { throw "$type::$name found $($r.Count) times" }
  $r[0]
}
function Get-Field($type, $name) {
  $r = @($m.GetType($type).Fields | Where-Object { $_.Name -eq $name })
  if ($r.Count -ne 1) { throw "$type::$name found $($r.Count) times" }
  $r[0]
}
function At($method, $offset, $op) {
  $r = @($method.Body.Instructions | Where-Object { $_.Offset -eq $offset })
  if ($r.Count -ne 1 -or $r[0].OpCode.Name -ne $op) { throw "$($method.Name) at $offset is not $op" }
  $r[0]
}
# Short jumps can't always reach once code is added.
function Set-LongJumps($method) {
  foreach ($i in $method.Body.Instructions) {
    if ($i.OpCode.OperandType -eq 'ShortInlineBrTarget') {
      $long = $i.OpCode.Name.Substring(0, $i.OpCode.Name.Length - 2).Replace('.', '_')
      $i.OpCode = $ops::$long
    }
  }
}
function New-Op($op, $arg) {
  if ($null -eq $arg) { [Mono.Cecil.Cil.Instruction]::Create($op) } else { [Mono.Cecil.Cil.Instruction]::Create($op, $arg) }
}
function Add-Before($method, $target, $list) {
  $il = $method.Body.GetILProcessor()
  foreach ($i in $list) { $il.InsertBefore($target, $i) }
}

# 1. Kill cams for everyone: the filter that keeps them on the shooter's screen never starts.
$cam = Get-Method 'HostSlotHear' 'StartCamQuiet'
Add-Before $cam $cam.Body.Instructions[0] @(New-Op $ops::Ret)

# 2. On a partner's own PC, "the partner" is that player and not the first partner in the list.
$tp = Get-Method 'ThreeCore' 'TryPartner'
$next = At $tp 0xb0 'ldloca.s'
$here = At $tp 0x57 'ldloc.1'
$self = Get-Field 'ThreeCore/Roster' 'self'
$role = Get-Field 'ThreeCore/Seat' 'role'
Set-LongJumps $tp
Add-Before $tp $here @(
  (New-Op $ops::Ldloc_0), (New-Op $ops::Ldfld $self), (New-Op $ops::Brfalse $here),
  (New-Op $ops::Ldloc_0), (New-Op $ops::Ldfld $self), (New-Op $ops::Ldfld $role), (New-Op $ops::Ldc_I4_2), (New-Op $ops::Bne_Un $here),
  (New-Op $ops::Ldloc_1), (New-Op $ops::Ldloc_0), (New-Op $ops::Ldfld $self), (New-Op $ops::Bne_Un $next))

# 3. When this player and the host are both out of the level, the next area is a new arrival,
#    even if it loads in under 2 s and the player keeps the same pawn id.
$tl = Get-Method 'HostSlotHear' 'TickLatePartner'
$gone = At $tl 0x12f 'ldsfld'
$v = $tl.Body.Variables
Set-LongJumps $tl
Add-Before $tl $gone @(
  (New-Op $ops::Ldloc_1), (New-Op $ops::Ldc_I4_2), (New-Op $ops::Bne_Un $gone),
  (New-Op $ops::Call (Get-Method 'ThreeCore' 'SelfPawnIn')), (New-Op $ops::Brtrue $gone),
  (New-Op $ops::Ldc_I4_1), (New-Op $ops::Ldloca $v[10]), (New-Op $ops::Ldloca $v[11]), (New-Op $ops::Ldloca $v[12]),
  (New-Op $ops::Call (Get-Method 'ThreeCore' 'TryRole')), (New-Op $ops::Brtrue $gone),
  (New-Op $ops::Ldc_I4_0), (New-Op $ops::Stsfld (Get-Field 'HostSlotHear' 'lateDone')),
  (New-Op $ops::Ldc_I4_0), (New-Op $ops::Stsfld (Get-Field 'HostSlotHear' 'lateLast')))

# 4. Looking for a player who is away from the host waits while the game's loading screen is up.
$st = Get-Method 'HostSlotHear/LateMove' 'Step'
$look = At $st 0x1c 'ldarg.2'
$end = At $st 0x268 'ret'
$p = $st.Parameters | Where-Object { $_.Name -eq 'loading' }
Set-LongJumps $st
Add-Before $st $look @((New-Op $ops::Ldarg_1), (New-Op $ops::Brfalse $look), (New-Op $ops::Ldarg $p), (New-Op $ops::Brtrue $end))

$m.Write($Out)
Get-FileHash $Out | Format-List Hash, Path
