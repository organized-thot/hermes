# Standing workspace rules

- Run setup stages only when explicitly requested. Opening this repo never authorizes installation, repair or upgrades.
- Preserve Cloudron networking, including DNS, TLS, reverse proxy, ports, firewall and Docker networks. Leave Cloudron and Tailscale state in place. Never expose a new listener without approval.
- Ask before every privileged change. Describe the exact action, impact, verification and rollback, then wait for approval. Stop on conflicts or an uncertain target.
- Never read, print, copy, stage or commit secrets. Avoid credential files, environment dumps, raw logs and live configuration. Keep live Hermes files in `~/.hermes/`, outside the checkout. Never link them into the repo. Ask the operator to enter credentials privately.
- Record only sanitized examples, instructions and outcomes. After every stage, including blocked or failed attempts, update `docs/runbook.md` with what changed, what passed, failures or skipped checks, recovery and what’s next. Refresh the README status and next step.

## Windows and VPS boundaries

- Use the [client path map](clients/windows/README.md) before running Hermes. On Windows, resolve the command first. The launcher executes on the VPS, including file edits and administrative subcommands. Use only version or help for routine checks.
- Open only the ops checkout through Remote SSH. Treat Windows and VPS Git histories as independent until compared. Never publish VPS-only commits as a side effect of a Windows handoff.
- Track launcher source and sanitized paths only. Keep Windows app data, SSH files, binaries and logs outside Git. Record client and backend versions separately. Preserve the Desktop tunnel and existing gateway when testing the CLI.

## Task ownership and completion

- Read [workspace conventions](docs/conventions.md) and applicable decisions before editing. Check Git status and staged names. Preserve unrelated work and stop on suspected secrets without opening them.
- Assign one owner per worktree and index. Use separate worktrees for concurrent writes. Delegate independent maintenance to `ops` when authorized. Otherwise perform the same checklist locally. The lead integrates results and owns shared handoffs.
- Keep a scoped changelog for each workstream. Update the canonical conventions, schema references and decision records alongside changes. Include the records in the same commit as the work.
- At the end of every task or independently complete phase, verify and make an atomic local Conventional Commit for each coherent change. Skip empty commits. Respect explicit no-commit requests. Report blockers and incomplete checks instead of committing unsafe work.
- Stage only reviewed, owned paths. If unrelated changes are staged, leave the index alone and isolate the work. Review `git diff --staged --name-only`, then `git diff --staged --check` and `git diff --staged`. Verify status afterward and report commit IDs.
- Never push without authorization. Before the first push repeat staged review and review outgoing history, including already committed files, checking names first.
