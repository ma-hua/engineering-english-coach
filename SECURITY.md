# Security Policy

## Supported Versions

This project is under active development. Security fixes are applied to the
latest code on `develop` and released to `main`.

## Reporting a Vulnerability

Please do not open public issues for security vulnerabilities.

Instead, report privately with:

- affected component
- reproduction steps
- potential impact
- suggested mitigation (if available)

If private reporting channels are not configured yet, open a minimal public
issue that only asks maintainers to establish private contact, without sharing
exploit details.

## Secret Handling Policy

- Real credentials must never be committed to source control.
- Use local non-tracked config files or environment variables:
  - `AI_API_KEY`
  - `OPENAI_API_KEY`
- The repository may contain example configuration values only.

## Leaked Credential Response

If a secret is exposed:

1. Revoke and rotate the credential immediately.
2. Remove the credential from tracked files.
3. Review git history for exposure scope.
4. Decide whether history rewrite is required before the next public release.
5. Document remediation in release notes if appropriate.
