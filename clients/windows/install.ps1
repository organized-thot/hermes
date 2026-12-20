# Run as the current Windows user. No profile edits or admin access required.
$ErrorActionPreference = 'Stop'
$bin = Join-Path $env:LOCALAPPDATA 'Programs\HermesRemote\bin'
$exe = Join-Path $bin 'hermes.exe'
$compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (!(Test-Path "$env:WINDIR\System32\OpenSSH\ssh.exe")) { throw 'Windows OpenSSH client required' }
New-Item -ItemType Directory -Force -Path $bin | Out-Null
& $compiler /nologo /optimize+ "/out:$exe" "$PSScriptRoot\HermesRemote.cs"
if ($LASTEXITCODE) { throw 'CLI build failed' }
& $exe --version
if ($LASTEXITCODE) { throw 'Check Tailscale and ssh hermes_ts before installing' }
$userPath = [Environment]::GetEnvironmentVariable('Path','User')
if ($bin -notin ($userPath -split ';')) {
    [Environment]::SetEnvironmentVariable('Path', "$bin;$userPath",'User')
}
if ($bin -notin ($env:Path -split ';')) { $env:Path = "$bin;$env:Path" }
if ((Get-Command hermes).Source -ne $exe) { throw 'An existing command shadows the launcher' }
Write-Output "Installed $exe. Restart other terminals to refresh PATH."
