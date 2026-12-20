# One-time VPS setup

Set up Tailscale, finish configuring the existing Cloudron panel, and install Nous Hermes Agent on this Bluehost VPS. You're connected as the non-root `hermes` user. Use current official docs. Do this in stages and verify each before moving on.

## Approval and reporting

- Stop for approval before privileged changes.
- Report what's working, what you actually verified, what's still pending, and the exact commands or URLs I need next.
- Don't purchase credits, turn on auto-top-ups, or reboot without approval.

## 1. Inspect the VPS

- Inspect first.
- Confirm the remote hostname, login user, OS, RAM and free disk.
- Check what's already installed and running, which services own ports `22`, `80` and `443`, and whether Cloudron is awaiting initial setup or already has a dashboard and apps.
- Don't read or print secrets.
- Summarize the current state before changing anything.

## 2. Connect to the existing tailnet

- Add Tailscale to my existing tailnet.
- Use the official Linux install method and let me authenticate myself.
- Start with ordinary SSH over Tailscale using my existing key; don't enable Tailscale SSH, subnet routing, exit-node mode, or Funnel.
- Keep my working public SSH session open.
- Give me the exact command to test from a second Windows PowerShell window and the VS Code host entry for the Tailscale address.
- Don't change SSH, firewall, or tailnet policy until I confirm the private connection works and explicitly approve the change.

## 3. Finish Cloudron setup

- Finish Cloudron without reinstalling it.
- If already configured, verify the dashboard and existing apps without changing them.
- If there's an initial setup screen, identify the right URL and walk me through choosing the domain and creating the admin account.
- I will enter DNS credentials and account passwords myself.
- Preserve Cloudron's `nginx`, Docker, certificates, DNS, and public app access.
- Ask before any DNS or firewall changes.
- Don't move the dashboard to a Tailscale IP or assume all Cloudron apps should become private.

## 4. Install or verify Hermes

- Install or verify Hermes as the non-root `hermes` user, outside Cloudron, using the official installer.
- Don't add Ollama or Kasm.
- Run `hermes model` and pause for me to select and authenticate a cloud provider.
- Never read, echo, or commit credentials.
- Run `hermes doctor`, one real chat turn, and one harmless tool call.
- Keep any Hermes UI on `localhost`; use SSH port forwarding if I need it.
- Configure an always-on messaging gateway only after I choose a channel.
- Don't bind Hermes to public ports or change Cloudron's proxy.

## 5. Set up VS Code

Set up a VS Code workspace for managing Hermes.

### Workspace and sensitive files

- Create `~/hermes-ops` on the VPS and make that the folder I open over Remote–SSH.
- Don't open my entire home directory or `~/.hermes` as the workspace.
- Keep live Hermes configuration where Hermes expects it.
- In `hermes-ops`, create a short README with the paths and commands I'll use, plus sanitized config examples.
- Never copy `.env` files, auth caches, SSH keys, chat history, or raw logs into this folder or Git.
- Add a `.gitignore` as a backup, not as the only protection.

### Remote extensions

- Add `.vscode/extensions.json` recommending Red Hat YAML.
- Tell me where to click “Install in SSH: …” for any missing extension, and verify that the Codex sidebar works in the remote window.
- Don't install unrelated extensions or change my global VS Code settings.

### Read-only health checks

- Add VS Code tasks for read-only checks: Hermes Doctor and, if a gateway is configured, Gateway Status.
- Verify the commands against the installed Hermes version and confirm they resolve from a VS Code task, not just an interactive shell.
- Keep restarts, upgrades, and auth out of automatic tasks.
- Document how to view logs locally and redact them before sharing.

### Hermes tools, skills and MCP

- Document the difference between Hermes built-in toolsets, Hermes skills, and MCP servers.
- Keep Hermes MCP settings in Hermes's config, separate from VS Code or Codex MCP settings.
- Don't import my existing tools wholesale.
- Once I choose a server, show me what it can read or change, use the narrowest permissions available, run `hermes mcp test <server>`, and test one harmless call before enabling it for regular use.
- Don't attach admin or write-capable tools by default.

### Final walkthrough

- Finish by showing me how to reopen `hermes-ops` over Tailscale, run the health checks from `Tasks: Run Task`, and add or remove one Hermes tool safely.
- Leave Cloudron's files and services untouched.
