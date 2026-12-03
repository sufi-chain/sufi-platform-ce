# Sufi Platform CE

Public Community Education host. Restores **NuGet packages only**. It does not reference SufiSaas.

Compose (`etc/docker/docker-compose.yml`) always starts Redis, Qdrant, and the CE wizard. **No database engine starts until you choose one on the first-run page.** Then enable that profile and migrate:

```text
docker compose --profile sqlserver --profile migrate up
docker compose --profile postgres --profile migrate up
docker compose --profile mysql --profile migrate up
docker compose --profile mariadb --profile migrate up
docker compose --profile mongo --profile migrate up
```

SQLite needs no extra service (`Data Source=/app/data/sufice.db`). Setup and licence stay on the `ce_data` volume.

The published images do not contain a licence file. First setup writes `data/ce-license.json` from a key obtained at the Sufi console. Pro-module packages enforce writes. Removing code from this host does not turn that gate off.

Obtain a free Self Hosted licence from the SufiChain console (`console.sufichain.com`) during first setup. The confirm URL defaults to `https://console.sufichain.com/api/saas/licenses/confirm`. After verify, CE reports user count and database size once per day. The console does not push live ABP feature flags; the signed product list and caps are the write envelope.

Images: `ghcr.io/sufi-chain/sufi-platform-ce` and `ghcr.io/sufi-chain/sufi-platform-ce-migrator`, built by `.github/workflows/images.yml`.
