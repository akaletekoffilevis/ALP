# ALP Python SDK

## Installation

```bash
pip install alp-sdk
```

## Usage

```python
from alp_sdk import AlpClient, AlpOptions, AuditEvent

client = AlpClient(AlpOptions(
    endpoint="http://localhost:5000",
    api_key="your-api-key",
    project_id="your-project-id"
))

event = AuditEvent(
    source="my-app",
    type="alp.audit.entity.updated",
    data={"action": {"name": "CUSTOMER_UPDATED", "category": "DATA_CHANGE"}, "outcome": "SUCCESS"}
)
client.log(event)
client.flush()
client.dispose()
```

## Status

MVP implementation. Middleware and ORM interceptors to be added.
