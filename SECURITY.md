# Security

xenon can see and use your devices, so we take every report seriously.

## Report a problem

Please don't open a public issue for a security problem.

- Use [Report a vulnerability](https://github.com/heyxenon/heyxenon/security/advisories/new) (GitHub private reporting), or
- write to **contact.us@heyxenon.com** with "Security" in the subject.

Say what you found, how to reproduce it, and which xenon version or commit and which device you used. We reply within 14 days to say we got it, keep you posted while we fix it, and credit you in the release notes if you'd like.

## Supported versions

Only the latest release gets security fixes.

| Version | Fixes |
|---|---|
| 0.2.x | yes |
| older | no, please update |

## In scope

- the xenon apps and xenon-core
- xenon's server parts, `xenon-join` and `xenon-relay`
- how device keys and API keys are stored
- the network between your devices
- one device seeing or controlling another
- update signing

## Out of scope

- A problem in Tailscale, Headscale, llama.cpp, an AI provider, an OS or another dependency, unless xenon makes it worse. Report it to that project.
- Attacks that need one of your devices already unlocked and in the attacker's hands.
