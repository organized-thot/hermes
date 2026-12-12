# Standing workspace rules

- Run setup stages only when explicitly requested. Opening this repo never authorizes installation, repair or upgrades.
- Preserve Cloudron networking, including DNS, TLS, reverse proxy, ports, firewall and Docker networks. Leave Cloudron and Tailscale state in place. Never expose a new listener without approval.
- Ask before every privileged change. Describe the exact action, impact, verification and rollback, then wait for approval. Stop on conflicts or an uncertain target.
- Never read, print, copy, stage or commit secrets. Avoid credential files, environment dumps, raw logs and live configuration. Keep live Hermes files in `~/.hermes/`, outside the checkout. Never link them into the repo. Ask the operator to enter credentials privately.
- Record only sanitized examples, instructions and outcomes. After every stage, including blocked or failed attempts, update `docs/runbook.md` with what changed, what passed, failures or skipped checks, recovery and what’s next. Refresh the README status and next step.
- Stage only explicitly reviewed paths when asked. Check staged names before reviewing `git diff --staged` before each commit and the first push. If a file may contain secrets, stop without opening it and alert the operator. Never push without authorization.
