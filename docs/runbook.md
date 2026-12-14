# Operations runbook

Append one entry per stage. Use UTC dates and sanitized outcomes. Distinguish untested checks from failures.

## 2026-12-12 · Workspace preparation

- **Changed** — Added shared instructions, setup prompt, example, Git exclusions and VS Code checks.
- **Passed** — Verified the Git root, parsed both VS Code JSON files and the example YAML, and confirmed Git lists only the eight intended files. Sample private paths were ignored.
- **Failed** — The executable check found no Hermes on this shell’s PATH. Installation status on the intended VPS remains unknown.
- **Skipped** — VPS setup, remote access and service health checks.
- **Recovery** — Restore individual reviewed workspace files from a known good revision once committed. Keep live state untouched.
- **Next** — Confirm the target VPS and account before Stage 1.

## 2026-12-12 · Operations workflow

- **Changed** — Added ops delegation, worktree and commit rules, scoped records and VS Code checks.
- **Passed** — Parsed agent TOML and task JSON, checked documentation links, ran worktree and staged-path tasks, and verified private paths stay ignored.
- **Skipped** — Live agent discovery and VPS changes. The edited setup prompt remains outside the baseline commit.
- **Recovery** — Use the lead checklist in AGENTS.md if ops is unavailable.
- **Next** — Resolve the incomplete prompt before setup. Verify ops with a read-only review in a fresh trusted session.

## 2026-12-14 · Setup prompt review

- **Changed** — Organized the one-time prompt into five stages with shared approval rules.
- **Passed** — Checked that the original instructions remain present. Screened the prompt and prior commit patches for common credential patterns.
- **Skipped** — No setup stages executed.
- **Recovery** — If the workspace names differ, confirm the existing checkout before creating another directory.
- **Next** — Confirm the target and workspace path before Stage 1.

## Recovery checks

- If VS Code connects to the wrong workspace, close the remote window and reopen the approved checkout. Verify the Git root before editing.
- If Hermes is missing, confirm the account and compare executable availability in the remote terminal and task. Check the last recorded installation method before considering a reinstall.
- If Cloudron health or private access changes, stop work, retain the existing session and contact the operator. Review the last change and obtain approval before rollback. Verify both services against the recorded baseline afterward.

## Entry template

### YYYY-MM-DD UTC · Stage and outcome

- **Changed** — Actions and versions, or none
- **Passed** — Checks and observed results
- **Failed or skipped** — Reason and impact
- **Recovery** — Verified steps or proposed rollback, clearly labeled
- **Next** — One concrete action and any approval needed
