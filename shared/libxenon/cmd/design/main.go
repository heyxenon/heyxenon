// Command design writes every app's look, icons and words from the sources in shared/.
package main

import (
	"errors"
	"flag"
	"fmt"
	"os"
	"os/exec"
	"strings"
)

func main() {
	check := flag.Bool("check", false, "fail if a generated file is out of date, instead of writing it")
	flag.Parse()
	if err := run(*check, flag.Args()); err != nil {
		fmt.Fprintln(os.Stderr, "design:", err)
		os.Exit(1)
	}
}

func run(check bool, args []string) error {
	root, err := repoRoot()
	if err != nil {
		return err
	}
	if len(args) > 0 {
		if len(args) != 2 || args[0] != "i18n" {
			return errors.New("usage: go run ./cmd/design [-check] | go run ./cmd/design i18n push|pull")
		}
		return i18n(root, args[1])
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
	if check {
		return files.check(root)
	}
	return files.write(root)
}

// repoRoot returns the repo's top folder, which every path here is relative to.
func repoRoot() (string, error) {
	out, err := exec.Command("git", "rev-parse", "--show-toplevel").Output()
	if err != nil {
		return "", fmt.Errorf("finding the repo's top folder: %w", err)
	}
	return strings.TrimSpace(string(out)), nil
}
