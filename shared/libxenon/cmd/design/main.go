// Command design writes every app's look, icons and words from the sources in common/.
//
// Each app's build runs it, so what it writes isn't checked in: Gradle's
// design task, the desktop project's Design target, and Xcode's pre-build
// script. Before the first xcodegen, run it by hand from shared/libxenon:
//
//	go run ./cmd/design
//
// It overwrites the files it writes, so edit the sources instead. An icon is
// a Fluent UI System Icons 20 px Regular SVG, listed with its Fluent name in
// common/icons/icons.json. A word is ICU MessageFormat in
// common/words/en.json: whole sentences with {holes}, and a plural that covers
// the whole text.
package main

import (
	"errors"
	"fmt"
	"os"
	"path/filepath"
)

func main() {
	if err := run(); err != nil {
		fmt.Fprintln(os.Stderr, "design:", err)
		os.Exit(1)
	}
}

func run() error {
	root, err := repoRoot()
	if err != nil {
		return err
	}
	files := generated{}
	if err := files.addLook(root); err != nil {
		return err
	}
	if err := files.addIcons(root); err != nil {
		return err
	}
	if err := files.addWords(root); err != nil {
		return err
	}
	return files.write(root)
}

// repoRoot returns the repo's top folder, which every path here is relative
// to, without needing git, since builds may run from a copy without it.
func repoRoot() (string, error) {
	dir, err := os.Getwd()
	if err != nil {
		return "", err
	}
	for {
		if _, err := os.Stat(filepath.Join(dir, "common/look/tokens.json")); err == nil {
			return dir, nil
		}
		parent := filepath.Dir(dir)
		if parent == dir {
			return "", errors.New("run it inside the xenon repo")
		}
		dir = parent
	}
}
