# Inotify Limits on Linux

## Problem

On Linux, .NET uses `inotify` for file watching (hot reload, configuration changes). The system has a default limit on inotify instances that can cause failures:

```
System.IO.IOException: The configured user limit (128) on the number of inotify instances has been reached
```

## Solution

Increase the inotify limits temporarily:

```bash
sudo sysctl fs.inotify.max_user_instances=512
sudo sysctl fs.inotify.max_user_watches=524288
```

To make permanent, add to `/etc/sysctl.conf`:

```
fs.inotify.max_user_instances=512
fs.inotify.max_user_watches=524288
```

Then run `sudo sysctl -p` to apply.

## When This Occurs

- Running multiple .NET applications simultaneously
- Running integration tests with `WebApplicationFactory`
- Development with hot reload enabled
- IDEs with file watching (VS Code, Rider)

## Workaround for Tests

If you cannot increase system limits, run tests sequentially:

```bash
dotnet test --parallel-mode none
```
