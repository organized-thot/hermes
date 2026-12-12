# Hermes operations

**Status** — Workspace prepared. VPS setup and service health remain unverified.

**Next** — Confirm the target host and account, then explicitly request Stage 1 of the [one-time setup prompt](prompts/vps-setup.md).

Use the [runbook](docs/runbook.md) for verified results, recovery and handoffs. Keep this summary current after each stage. See [standing rules](AGENTS.md) before making changes.

On the VPS, open only `~/hermes-ops` in VS Code. Live configuration and credentials belong in `~/.hermes/`. Keep Cloudron and Tailscale state in their existing locations.

Stage individual reviewed files. Before the first push and each commit, check `git diff --staged --name-only` for unexpected paths, then review `git diff --staged` for sanitized content. Stop if any path might contain secrets. Private repositories need the same review.
