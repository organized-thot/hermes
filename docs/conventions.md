# Workspace conventions

The lead owns integration, README status and the runbook. A workstream owner delivers a tested change and its records. The optional [ops agent](../.codex/agents/ops.toml) can audit another scope or own an isolated maintenance branch. Give it a scope, base commit, allowed paths and acceptance checks. For example, ask ops to review documentation links and report missing records without editing.

## Where information belongs

| Path | Purpose |
| --- | --- |
| README.md, AGENTS.md | Current handoff and standing agent rules |
| prompts/ | Explicitly invoked procedures |
| docs/runbook.md | Actual operations, verification and recovery |
| docs/decisions/ | Canonical architectural decision records |
| docs/changes/<scope>.md | Chronological work history by stable lowercase kebab-case scope |
| clients/windows/ | Reviewed launcher source, per-user installer and [client path map](../clients/windows/README.md) |
| bluehost_hermes.code-workspace | Remote SSH entry for the VPS checkout only |
| config/ | Sanitized examples only |
| .codex/agents/, .vscode/ | Agent roles and read-only editor tooling |

Register new layouts, naming rules, interfaces and data formats here when introduced. Extend Git exclusions narrowly and test representative private paths. For each schema record its owner, canonical source, version, consumers, validation command and compatibility or migration plan. Keep one authoritative definition. The Hermes example is illustrative. Verify it against the selected upstream release before use. No local application schema exists yet.

## Windows clients

The lead maintains the [SSH launcher contract](decisions/2026-12-20-windows-cli.md). Keep one path map under clients/windows and allowlist each new source file individually. Validate the workspace as JSON and check the SSH authority and sole folder against the map. Record client checks in [Windows changes](changes/windows.md) and the runbook. No new Hermes configuration schema is introduced.

## Records

Use UTC dates. Append a dated entry to the relevant scope file for each phase with outcome, changed behavior, checks, risks and next action. Link decisions and operational evidence. Git history supplies authorship and commit IDs. Avoid copying logs or generating follow-up commits solely to record hashes.

For consequential changes add YYYY-MM-DD-short-title.md under decisions. Include status, context, options, choice and consequences. Preserve accepted history and cross-link superseding decisions. Update current conventions in the same phase.

## Parallel work

1. Check `git status --short --branch` and `git worktree list`. Agree on base, ownership and integration order. Use one checkout for sequential work.
2. For concurrent edits use a unique sibling checkout, for example `git worktree add -b ops/docs-audit ../hermes-ops-docs-audit HEAD`. Verify the root and branch before editing. Keep shared files with the lead. Supply runbook and README updates for integration.
3. Use a separate sibling repository for independent access, ownership or release history. Confirm the boundary first. Record its owner, interface and compatible revision here. Keep commits and changelogs local to each repo. Never copy private state or create a remote without approval.
4. Return branch, commit IDs, checks and open issues. The lead reviews the combined diff and reruns checks. Remove only owned, clean, integrated worktrees after confirming no pending work. Never force cleanup.

## Commits

Use `type(scope): imperative summary`, for example `docs(ops): record recovery checks`. Choose feat, fix, docs, test, refactor, build, ci, perf, style or chore. Mark breaking changes with ! before the colon and explain migration in a BREAKING CHANGE footer. Keep each commit independently reviewable and reversible. Follow the review gates in [AGENTS.md](../AGENTS.md).
