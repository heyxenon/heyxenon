#!/bin/sh
# Publishes files as a GitHub release: tools/github-release.sh <version> <files...>
# Builds and signing happen on our own machines (ops/publish-update); no keys go to GitHub.
# Notes are the merged PRs since the last tag, one line each.
set -e
[ $# -ge 2 ] || { echo "usage: $0 <version> <files...>" >&2; exit 2; }
version=$1; shift
last=$(git describe --tags --abbrev=0 2>/dev/null || true)
git log --first-parent --format='- %s' ${last:+"$last..HEAD"} |
	gh release create "v$version" "$@" --title "xenon $version" --notes-file -
