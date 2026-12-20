# Hermes operations

**Status** — The Windows CLI runs Hermes Agent 1.0.4 on the VPS. The [VS Code workspace](bluehost_hermes.code-workspace) opens only the operations checkout. Service health was not assessed.

## Connect from Windows

Open a new terminal and run `hermes --version`, then `hermes`. For Desktop, use **Hermes - hermes_ts** in Start. The standard Desktop shortcut opens the local configuration. See [installation, paths and recovery](clients/windows/README.md).

See [workspace conventions](docs/conventions.md), [decisions](docs/decisions/) and [workspace changes](docs/changes/workspace.md). For a maintenance review, ask Codex to use the ops agent to audit records read-only.

**Next** — Review the separate VPS commits privately before synchronizing that checkout with public GitHub. Avoid rerunning the [setup procedure](prompts/vps-setup.md) on an existing installation.

Use the [runbook](docs/runbook.md) for verified results, recovery and handoffs. Keep this summary current after each stage. See [standing rules](AGENTS.md) before making changes.

On the VPS, open only `~/hermes-ops` in VS Code. Live configuration and credentials belong in `~/.hermes/`. Keep Cloudron and Tailscale state in their existing locations.

Stage individual reviewed files. Before the first push and each commit, check `git diff --staged --name-only` for unexpected paths, then review `git diff --staged` for sanitized content. Stop if any path might contain secrets. Private repositories need the same review.
