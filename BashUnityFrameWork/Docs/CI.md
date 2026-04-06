# CI / Unity License & Secrets

This project includes a GitHub Actions workflow at `.github/workflows/unity-ci.yml` that runs Roslyn analyzers (`dotnet build`) and Unity EditMode + PlayMode tests via `game-ci/unity-test-runner`.

Required repository secrets

- `UNITY_EMAIL` — Unity account email used to activate the Editor in CI.
- `UNITY_PASSWORD` — Unity account password (or a CI token if you use a machine token).
- `UNITY_SERIAL` — (Optional) Unity Personal/Pro serial if required by your license. For newer Unity versions you can use Unity Hub CI activation flows.

Notes

- The workflow includes a matrix of Unity versions. Adjust the versions under `matrix.unity` to match CI runner availability or your supported editor versions.
- You must provide valid Unity activation credentials; without them the `unity-test-runner` may fail to run Editor tests.
- For local testing, you can run the Editor tests via Unity Test Runner: `Window -> General -> Test Runner`.

Tips

- If you prefer not to expose your main Unity account credentials, create a dedicated CI user in Unity Dashboard and use that for CI.
- For offline activation / license-file workflows, refer to the `game-ci` docs for using Unity Cache Server / license files.
If you want, I can add a small README section with step-by-step instructions for adding GitHub secrets and example workflow variables.

Adding GitHub repository secrets (UI & `gh` CLI)

1. Via GitHub web UI
	- Go to your repository → Settings → Secrets and variables → Actions → New repository secret
	- Add `UNITY_EMAIL`, `UNITY_PASSWORD`, and `UNITY_SERIAL` (if needed).

2. Via GitHub CLI (`gh`)
	- Install `gh` and authenticate: `gh auth login`
	- Set secrets (replace values):

```bash
gh secret set UNITY_EMAIL --body "ci@example.com"
gh secret set UNITY_PASSWORD --body "your_unity_password_or_token"
gh secret set UNITY_SERIAL --body "YOUR_SERIAL_IF_NEEDED"
```

Notes:
- For security, prefer machine/service accounts. Avoid using personal account credentials in CI.
- The `game-ci` action supports multiple activation flows; see its docs if you need to use a license file or offline activation.

If you want, I can add a short `README_CI.md` with step-by-step screenshots and a checklist you can paste into your repo's PR template.

Optional: add example screenshots to docs

1. Take a screenshot of the GitHub secrets UI (Windows: `Win+Shift+S`, macOS: `Cmd+Shift+4`). Save as `docs/images/github-secrets.png`.
2. Add the image to repo and reference it in this document:

```markdown
![Add GitHub Secrets](docs/images/github-secrets.png)
```

3. Example `README_CI.md` snippet (include in your repo root):

```markdown
## CI Setup Checklist

- Add repository secrets: `UNITY_EMAIL`, `UNITY_PASSWORD`, `UNITY_SERIAL`
- Verify `.github/workflows/unity-ci.yml` matrix versions
- Run a local test: open Unity → Test Runner → run EditMode tests

![Add GitHub Secrets](docs/images/github-secrets.png)
```
