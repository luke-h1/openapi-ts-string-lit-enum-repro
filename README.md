## openapi-ts string literal enums openapi reproduction

## Pre-requisites

- Ensure port 3005 is free and dotnet V9 is installed (see https://dotnet.microsoft.com/en-us/download)
- Ensure bun is installed (https://bun.sh/)

Start the API:

```bash
./scripts/start-api.sh
```

- Generate the open API schemas:

```bash
cd sdk && bun run generate
```
