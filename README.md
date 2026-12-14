# Hermes operations

**Status** — Workspace and ops role configured. VPS setup and service health remain unverified.

See [workspace conventions](docs/conventions.md), [decisions](docs/decisions/) and [workspace changes](docs/changes/workspace.md). For a maintenance review, ask Codex to use the ops agent to audit records read-only.

**Next** — Confirm whether this checkout (`hermes_ops`) is the intended VPS workspace before requesting [Stage 1](prompts/vps-setup.md). The prompt specifies `~/hermes-ops`.

Use the [runbook](docs/runbook.md) for verified results, recovery and handoffs. Keep this summary current after each stage. See [standing rules](AGENTS.md) before making changes.

On the VPS, open only `~/hermes-ops` in VS Code. Live configuration and credentials belong in `~/.hermes/`. Keep Cloudron and Tailscale state in their existing locations.

Stage individual reviewed files. Before the first push and each commit, check `git diff --staged --name-only` for unexpected paths, then review `git diff --staged` for sanitized content. Stop if any path might contain secrets. Private repositories need the same review.
