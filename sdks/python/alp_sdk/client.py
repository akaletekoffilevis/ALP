import json
import time
import threading
import urllib.request
import urllib.error
from dataclasses import dataclass, field
from typing import Optional, List, Dict, Any

@dataclass
class AlpOptions:
    endpoint: str = "http://localhost:5000"
    api_key: Optional[str] = None
    project_id: str = ""
    environment: str = "development"
    capture_authentication: bool = True
    capture_entity_changes: bool = True
    mask_sensitive_data: bool = True
    batch_size: int = 50
    flush_interval_ms: int = 5000
    max_retries: int = 3
    timeout_ms: int = 10000
    sensitive_fields: List[str] = field(default_factory=lambda: ["password", "accessToken", "secret", "token", "apiKey"])

@dataclass
class AuditEvent:
    specversion: str = "1.0"
    id: str = ""
    source: str = ""
    type: str = "alp.audit.entity.updated"
    subject: Optional[str] = None
    time: str = ""
    datacontenttype: str = "application/json"
    data: Dict[str, Any] = field(default_factory=dict)

    def __post_init__(self):
        if not self.id:
            import uuid
            self.id = str(uuid.uuid4())
        if not self.time:
            from datetime import datetime, timezone
            self.time = datetime.now(timezone.utc).isoformat()

class AlpClient:
    def __init__(self, options: AlpOptions):
        self.options = options
        self._buffer: List[AuditEvent] = []
        self._lock = threading.Lock()
        self._timer = threading.Timer(options.flush_interval_ms / 1000.0, self._flush_loop)
        self._timer.daemon = True
        self._timer.start()

    def log(self, event: AuditEvent) -> dict:
        if self.options.mask_sensitive_data:
            self._redact(event)
        with self._lock:
            self._buffer.append(event)
            if len(self._buffer) >= self.options.batch_size:
                self.flush()
        return {"accepted": True, "eventId": event.id}

    def log_batch(self, events: List[AuditEvent]) -> dict:
        accepted = 0
        rejected = 0
        for i in range(0, len(events), self.options.batch_size):
            batch = events[i:i + self.options.batch_size]
            if self.options.mask_sensitive_data:
                for e in batch:
                    self._redact(e)
            try:
                self._send_batch(batch)
                accepted += len(batch)
            except Exception:
                rejected += len(batch)
        return {"accepted": accepted, "rejected": rejected}

    def flush(self):
        with self._lock:
            if not self._buffer:
                return
            events = self._buffer[:]
            self._buffer.clear()
        if self.options.mask_sensitive_data:
            for e in events:
                self._redact(e)
        self._send_batch(events)

    def _send_batch(self, events: List[AuditEvent]):
        payload = json.dumps({"events": [self._to_dict(e) for e in events]}).encode()
        headers = {"Content-Type": "application/json"}
        if self.options.api_key:
            headers["Authorization"] = f"Bearer {self.options.api_key}"
        req = urllib.request.Request(
            f"{self.options.endpoint}/api/v1/audit/events/batch",
            data=payload, headers=headers, method="POST"
        )
        for attempt in range(self.options.max_retries + 1):
            try:
                with urllib.request.urlopen(req, timeout=self.options.timeout_ms / 1000.0) as resp:
                    return json.loads(resp.read())
            except Exception as e:
                if attempt == self.options.max_retries:
                    raise
                time.sleep(0.1 * (2 ** attempt))

    def _redact(self, event: AuditEvent):
        changes = event.data.get("changes")
        if not changes:
            return
        for key in list(changes.keys()):
            if key.lower() in [f.lower() for f in self.options.sensitive_fields]:
                changes[key]["old"] = "***"
                changes[key]["new"] = "***"

    def _to_dict(self, event: AuditEvent) -> dict:
        return {
            "specversion": event.specversion,
            "id": event.id,
            "source": event.source,
            "type": event.type,
            "subject": event.subject,
            "time": event.time,
            "datacontenttype": event.datacontenttype,
            "data": event.data
        }

    def _flush_loop(self):
        while True:
            time.sleep(self.options.flush_interval_ms / 1000.0)
            try:
                self.flush()
            except Exception:
                pass

    def dispose(self):
        self._timer.cancel()
        self.flush()

def create_client(options: AlpOptions = None) -> AlpClient:
    return AlpClient(options or AlpOptions())