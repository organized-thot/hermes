# Workspace changes

## 2026-12-12 · Scaffold

Established the workspace in 83464fb. See [runbook](../runbook.md) for validation and the unresolved Hermes check.

## 2026-12-12 · Operations workflow

Added the ops role, atomic commit rules and [ownership decision](../decisions/2026-12-12-ops-ownership.md). Check role discovery in a trusted Codex session before assigning writes. See the [runbook](../runbook.md) for verification.

## 2026-12-14 · VPS instructions

Formatted the [setup prompt](../../prompts/vps-setup.md) and verified all five stages remain intact. Confirm the workspace path in the [handoff](../../README.md) before setup.

## 2026-12-20 UTC

Committed the workspace before pulling GitHub main, then limited the remote root to ~/hermes-ops under the standing rules. Updated the version task for non-login shells. The VPS checkout has independent commits. Review its history privately before synchronizing. See [Windows checks](../runbook.md#windows-clients).
