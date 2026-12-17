import { AlpOptions, defaultOptions } from "./AlpOptions";
import { AuditEvent } from "../models/AuditEvent";

export interface AuditResult { accepted: boolean; receiptId?: string; eventId?: string; error?: string; }

export class AlpClient {
  private options: AlpOptions;
  private buffer: AuditEvent[] = [];
  private flushTimer: ReturnType<typeof setInterval> | null = null;

  constructor(options: Partial<AlpOptions>) {
    this.options = { ...defaultOptions, ...options } as AlpOptions;
    this.flushTimer = setInterval(() => this.flush(), this.options.flushIntervalMs);
  }

  async log(event: AuditEvent): Promise<AuditResult> {
    if (this.options.maskSensitiveData) this.redact(event);
    this.buffer.push(event);
    if (this.buffer.length >= this.options.batchSize) await this.flush();
    return { accepted: true, eventId: event.id };
  }

  async logBatch(events: AuditEvent[]): Promise<{ accepted: number; rejected: number }> {
    let accepted = 0, rejected = 0;
    for (let i = 0; i < events.length; i += this.options.batchSize) {
      const batch = events.slice(i, i + this.options.batchSize);
      if (this.options.maskSensitiveData) batch.forEach(e => this.redact(e));
      try {
        const resp = await fetch(`${this.options.endpoint}/api/v1/audit/events/batch`, {
          method: "POST",
          headers: { "Content-Type": "application/json", ...(this.options.apiKey ? { Authorization: `Bearer ${this.options.apiKey}` } : {}) },
          body: JSON.stringify({ events: batch })
        });
        if (resp.ok) accepted += batch.length; else rejected += batch.length;
      } catch { rejected += batch.length; }
    }
    return { accepted, rejected };
  }

  async flush(): Promise<void> {
    if (this.buffer.length === 0) return;
    const events = this.buffer.splice(0);
    if (this.options.maskSensitiveData) events.forEach(e => this.redact(e));
    for (let attempt = 0; attempt <= this.options.maxRetries; attempt++) {
      try {
        const resp = await fetch(`${this.options.endpoint}/api/v1/audit/events/batch`, {
          method: "POST",
          headers: { "Content-Type": "application/json", ...(this.options.apiKey ? { Authorization: `Bearer ${this.options.apiKey}` } : {}) },
          body: JSON.stringify({ events })
        });
        if (resp.ok) return;
        if (attempt === this.options.maxRetries) throw new Error(`Flush failed: ${resp.status}`);
      } catch (e) {
        if (attempt === this.options.maxRetries) throw e;
        await new Promise(r => setTimeout(r, 100 * Math.pow(2, attempt)));
      }
    }
  }

  private redact(event: AuditEvent): void {
    if (!event.data.changes) return;
    for (const key of Object.keys(event.data.changes)) {
      if (this.options.sensitiveFields.includes(key.toLowerCase())) {
        event.data.changes[key].old = "***";
        event.data.changes[key].new = "***";
      }
    }
  }

  dispose(): void {
    if (this.flushTimer) clearInterval(this.flushTimer);
    this.flush().catch(() => {});
  }
}