# Releasing

Builds and app signing happen on our own machines, so no signing key is ever on GitHub. GitHub only adds a keyless Sigstore signature to each file.

1. **Merge the release pull request.** After each merge, release-please keeps a "release x.y.z" pull request up to date with the version and the changes. Its checks don't start on their own, because a bot opened it: close it and open it again, wait for green, then merge. That makes the tag and the release page.
2. **Build and sign each app** on its machine: Android on Linux or a Mac, the Mac app on a Mac, the Windows installer on Windows, the Linux packages on Linux.
3. **Upload the files** from each app repo: `tools/release.sh <version> <files>`. It adds them to the release from step 1, then starts that repo's `sign-release` workflow, which signs every file on GitHub (Sigstore, keyless) and adds a `<file>.sigstore.json` beside it. Check that the workflow run finished green.
4. **Publish the update** for installed apps: copy the same files to heyxenon.com/files, then update the signed `latest.json` (Android, Windows and Linux) and the signed `appcast.xml` (Mac). Installed apps read those lists, not GitHub.
5. **Check:** the download links on the release page and on heyxenon.com/download give the new version.

## Verify a download

Each file on a release page has a `.sigstore.json` beside it, made by that repository's `sign-release` workflow. With [cosign](https://docs.sigstore.dev/cosign/system_config/installation/) installed, download both and run, for an Android file:

```sh
cosign verify-blob xenon.apk --bundle xenon.apk.sigstore.json \
  --certificate-oidc-issuer https://token.actions.githubusercontent.com \
  --certificate-identity https://github.com/heyxenon/xenon-android/.github/workflows/sign-release.yml@refs/heads/main
```

For other files, use their repository in the identity: `xenon-apple`, `xenon-desktop` or `xenon-core`.

"Verified OK" means the file is unchanged since our release workflow signed it, and only a workflow in our repository can make that signature. It does not prove how the file was built: we build and sign the apps on our own machines. Releases from v0.2.0 on carry these files; v0.1.0 does not.
