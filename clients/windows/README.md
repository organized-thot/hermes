# Windows clients

Both clients use the existing OpenSSH alias `hermes_ts`. Connect Tailscale first. In PowerShell, verify the account and Git root with the following command.

~~~powershell
ssh hermes_ts 'whoami; git -C ~/hermes-ops rev-parse --show-toplevel'
~~~

Expect the hermes account and /home/hermes/hermes-ops. Confirm host identity privately before trusting a new key. Keep keys and SSH configuration outside the repository.

## Install or refresh the CLI

From the Windows checkout in 64-bit PowerShell, use the Windows OpenSSH client and .NET Framework compiler. The installer builds a per-user executable, checks the remote version and puts the launcher directory first on the user PATH.

~~~powershell
.\clients\windows\install.ps1
Get-Command hermes -All
hermes --version
hermes --help
hermes
~~~

Restart any already-open terminal or editor to pick up PATH. Check the first result against the table below. Each invocation runs one remote command in ~/hermes-ops. Arguments and piped input go to the VPS. Paths refer to remote files. Use interactive prompts for private values. An update command changes the remote installation.

## Desktop and editor

Close any running local Desktop instance before starting **Hermes - hermes_ts**. This existing shortcut requires Node.js and the installed Windows Hermes package. Its helper starts an isolated backend through one SSH tunnel and closes it with the app. Reopen the shortcut after a dropped tunnel. The standard Hermes Agent shortcut uses local settings. The CLI works independently of either shortcut.

Open [the workspace](../../bluehost_hermes.code-workspace) with VS Code Remote - SSH. Inside its remote terminal run ~/.local/bin/hermes directly. The Windows launcher is for local terminals only. Compare Git histories before pulling on the VPS.

## Path map

| Location | Purpose |
| --- | --- |
| `%USERPROFILE%\.ssh\config` | Private host alias and identity selection |
| `%LOCALAPPDATA%\Programs\HermesRemote\bin\hermes.exe` | Compiled Windows SSH launcher |
| `%LOCALAPPDATA%\Microsoft\WindowsApps\hermes.exe` | Bundled Windows CLI alias, available by full path |
| `%LOCALAPPDATA%\hermes\config.yaml` | Local Hermes settings, separate from the remote profile |
| `%LOCALAPPDATA%\hermes\gateway-connections.json` | Desktop connection registry |
| `%LOCALAPPDATA%\hermes\ui-preferences.json` | Desktop preferences |
| `%APPDATA%\Hermes\connection.json` | Legacy Desktop routing file |
| `%APPDATA%\Microsoft\Windows\Start Menu\Programs\Hermes - hermes_ts.lnk` | Remote Desktop shortcut |
| `%LOCALAPPDATA%\hermes\HermesSSH.cjs` | Machine-local Desktop helper, separate from the CLI installer |
| `%LOCALAPPDATA%\hermes\logs\desktop.log` and `single-ssh.log` | Private diagnostics in the same logs directory |
| `~/.local/bin/hermes` | VPS executable |
| `~/.hermes/hermes-agent/` | VPS installation, separate from the ops checkout |
| `~/.hermes/config.yaml` and `~/.hermes/.env` | VPS settings and private credentials |
| `~/.hermes/desktop-ssh/` | Temporary private Desktop session files on the VPS |

Git restores launcher source and instructions only. Keep all live files out of commits.

## Recovery

If the CLI fails, check the alias with the command above and run the remote version check directly. If only Desktop fails, confirm its shortcut and helper exist. The installer does not provision Desktop. Avoid repeated rapid SSH retries.

~~~powershell
ssh hermes_ts '~/.local/bin/hermes --version'
& "$env:LOCALAPPDATA\Microsoft\WindowsApps\hermes.exe" --version
~~~

To revert the CLI, remove only the HermesRemote bin entry from the Windows user Path, reopen PowerShell and check command resolution. The bundled alias should be first again. Leave the VPS and Desktop data in place.
