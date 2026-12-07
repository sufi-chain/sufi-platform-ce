# Sufi Platform Community Edition

Self-hosted Sufi Platform for a single workspace. Run it with Docker Compose, finish first-run setup in the browser, then start the database profile you chose.

Published images:

- `ghcr.io/sufi-chain/sufi-platform-ce`
- `ghcr.io/sufi-chain/sufi-platform-ce-migrator`

Repository: https://github.com/sufi-chain/sufi-platform-ce

## Requirements

- Docker and Docker Compose
- A free Self Hosted licence from [console.sufichain.com](https://console.sufichain.com) (you paste the key during first setup)

## Quick start

From the repository root:

```bash
cd etc/docker
docker compose up -d
```

Open http://localhost:8080. Redis, Qdrant, and the CE web app start immediately. **No database container starts until you choose an engine on the first-run page.**

On that page:

1. Set the public app URL (default `http://localhost:8080`).
2. Choose EF Core or MongoDB, then the provider if you use EF.
3. Accept or edit the suggested connection string.
4. Paste the Self Hosted licence token and public key from the Sufi console.
5. Save. Setup writes under the `ce_data` volume (`data/ce-license.json` and setup state).

## Start the database and migrate

After the wizard has saved your choice, enable that engine’s Compose profile and run migrations. Pick **one**:

```bash
docker compose --profile sqlserver --profile migrate up -d
docker compose --profile postgres --profile migrate up -d
docker compose --profile mysql --profile migrate up -d
docker compose --profile mariadb --profile migrate up -d
docker compose --profile mongo --profile migrate up -d
```

SQLite needs no extra database service. Use connection string `Data Source=/app/data/sufice.db` (file lives on `ce_data`).

Default passwords in Compose match the wizard’s suggested connection strings (`Your3Strong2Password`). Change them before any real deployment.

## Licence

Images ship without a licence file. First setup stores the key under `/app/data/ce-license.json` on `ce_data`.

- Get a free Self Hosted key at [console.sufichain.com](https://console.sufichain.com).
- Confirm URL defaults to `https://console.sufichain.com/api/saas/licenses/confirm`.
- After verify, the host reports user count and database size about once per day.
- Without a valid licence the app stays up, but Pro module **writes** are blocked. Reads still work.
- Caps and allowed products come from the signed licence. The console does not push live feature flags to this host.

## Images

CI builds and pushes both images from `.github/workflows/images.yml` (branch `dev` and manual dispatch).

Override image tags locally if needed:

```bash
export CE_WEB_IMAGE=ghcr.io/sufi-chain/sufi-platform-ce:latest
export CE_MIGRATOR_IMAGE=ghcr.io/sufi-chain/sufi-platform-ce-migrator:latest
```
