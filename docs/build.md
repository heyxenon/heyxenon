# Build from source

Each app builds from its own repository, with [xenon-core](https://github.com/heyxenon/xenon-core) as a submodule. Clone with `--recurse-submodules` and follow that repository's README.

| To build | Repository |
|---|---|
| Android phone, TV, Wear OS | [xenon-android](https://github.com/heyxenon/xenon-android#build) |
| Mac, iPhone, Apple Watch | [xenon-apple](https://github.com/heyxenon/xenon-apple#build) |
| Windows, Linux | [xenon-desktop](https://github.com/heyxenon/xenon-desktop#build) |
| The Go library and servers | [xenon-core](https://github.com/heyxenon/xenon-core#build-and-test) |

Releases are built and signed on our own machines; no keys go to GitHub. Each repository's `tools/release.sh <version> [files...]` publishes a release with the commits since the last tag as notes.
