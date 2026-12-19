# Releasing

Builds and signing happen on our own machines, so no signing key is ever on GitHub.

1. **Merge the release pull request.** After each merge, release-please keeps a "release x.y.z" pull request up to date with the version and the changes. Its checks don't start on their own, because a bot opened it: close it and open it again, wait for green, then merge. That makes the tag and the release page.
2. **Build and sign each app** on its machine: Android on Linux or a Mac, the Mac app on a Mac, the Windows installer on Windows, the Linux packages on Linux.
3. **Sign and upload the files** from each app repo: `tools/release.sh <version> <files>`. It signs each file with [cosign](https://docs.sigstore.dev/cosign/system_config/installation/) (keyless: a browser sign-in per file, no key to keep) and adds the file and its `<file>.sigstore.json` to the release from step 1.
4. **Publish the update** for installed apps: copy the same files to heyxenon.com/files and update the signed `latest.json`. Installed apps read that list, not GitHub.
5. **Check:** the download links on the release page and on heyxenon.com/download give the new version.

## Verify a download

Each file on a release page has a `.sigstore.json` beside it. With [cosign](https://docs.sigstore.dev/cosign/system_config/installation/) installed, download both and run:

```sh
cosign verify-blob xenon.apk --bundle xenon.apk.sigstore.json \
  --certificate-oidc-issuer https://github.com/login/oauth \
  --certificate-identity-regexp '.+'
```

"Verified OK" means the file is the one a maintainer signed, unchanged. The signature is also recorded in Sigstore's public log. Releases from v0.2.0 on carry these files; v0.1.0 does not.
