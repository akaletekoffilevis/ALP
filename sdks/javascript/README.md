# ALP JavaScript/TypeScript SDK

## Installation

```bash
npm install @alp/sdk-javascript
```

## Usage

```typescript
import { AlpClient, AlpOptions } from "@alp/sdk-javascript";

const client = new AlpClient({
  endpoint: "http://localhost:5000",
  apiKey: "your-api-key",
  projectId: "your-project-id"
});

await client.log({
  specversion: "1.0",
  id: crypto.randomUUID(),
  source: "my-app",
  type: "alp.audit.entity.updated",
  time: new Date().toISOString(),
  datacontenttype: "application/json",
  data: {
    schemaVersion: "1.0",
    action: { name: "CUSTOMER_UPDATED", category: "DATA_CHANGE" },
    outcome: "SUCCESS"
  }
});

await client.flush();
client.dispose();
```

## Status

MVP implementation. Middleware and ORM interceptors to be added.
