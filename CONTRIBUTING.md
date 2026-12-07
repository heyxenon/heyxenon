# Contributing

Build and test as in [docs/build.md](docs/build.md). The tests are Go's: `go test ./...` in `shared/libxenon` and in `common/generate`. Run `gofmt` and `go vet` too.

## Branches and pull requests

- One feature or fix per pull request, on its own branch from `main`: `feature/<name>`, `fix/<name>` or `docs/<name>`.
- Fixes and review comments go into the same pull request, not a new one.
- Commit subjects are one line, in conventional form: `feat(update): xenon updates itself`, `fix: ...`, `docs: ...`.
- The pull request says what changed and why in a sentence or two, and one line on how you tested it.

## Code

- Plain code: small functions, plain control flow, names that say what a thing is.
- A comment says why, in one plain line. It does not narrate what the code does or its history.
- Every word the apps show lives in `common/words/en.json`, and only that file is edited by hand. Other languages come from Weblate. Generated files are gitignored.
- Write "xenon" in lower case in the apps and in text.
- Add a test for logic of ours that nothing else checks. Skip tests of thin wrappers or of library behaviour.
- Prefer a maintained library to new code of your own.

By contributing you agree to follow the [code of conduct](CODE_OF_CONDUCT.md).

## Licence

By sending a pull request you agree that your contribution is licensed under the [AGPL-3.0](LICENSE), and that the xenon maintainers may also license it under other terms.
