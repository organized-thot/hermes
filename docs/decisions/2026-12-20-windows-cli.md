# Windows CLI transport

Accepted 2026-12-20 UTC.

The Windows package already provides a local CLI. Copying a VPS profile would duplicate private state. A shell alias would cover only that shell. Use a per-user executable to forward arguments and terminal I/O through one authenticated OpenSSH session per invocation. Start in the operations checkout so workspace rules apply.

The [launcher](../../clients/windows/HermesRemote.cs) requires network access. Keep the bundled CLI accessible by full path and maintain the existing Desktop shortcut independently. See [recovery](../../clients/windows/README.md#recovery).
