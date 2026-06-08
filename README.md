# StringCompressor — CI/CD Lab

This repository contains three AI-generated implementations of a `StringCompressor` module, tested with NUnit via GitHub Actions.

## Project Structure

```
Lab4/
├── src/
│   └── Module.Core/       # Library with StringCompressor implementation
├── tests/
│   └── Module.Test/       # NUnit test project
├── .github/
│   └── workflows/
│       ├── ci.yml         # CI pipeline (push + manual)
│       └── compare.yml    # Comparative test report (all 3 versions)
└── README.md
```

## Branches

| Branch | Description |
|--------|------------|
| `main` | Base branch with AI Version 1 |
| `ai-version-1` | AI-generated implementation #1 |
| `ai-version-2` | AI-generated implementation #2 |
| `ai-version-3` | AI-generated implementation #3 |

## Local Testing

```bash
dotnet restore
dotnet build
dotnet test --logger "console;verbosity=detailed"
```

## CI/CD

- **ci.yml** — Runs on push to any branch and supports `workflow_dispatch` (manual trigger)
- **compare.yml** — Manual-only workflow that tests all 3 AI versions in parallel
