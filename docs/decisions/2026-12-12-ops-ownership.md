# 2026-12-12 · Operations ownership

**Accepted**

Concurrent edits to the same Git index can combine unrelated changes. A dedicated repository for every task would split tightly coupled history.

Use one owner per worktree and delegate independent maintenance to ops. Keep related records with the change. Reserve separate repositories for independent boundaries. The lead reconciles shared records during integration.

This permits parallel reviews and reduces index conflicts. Worktrees share repository history and provide no security isolation. See [conventions](../conventions.md).
