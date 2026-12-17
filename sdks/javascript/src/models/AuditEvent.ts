export interface ActorInfo { id: string; type: string; displayName?: string; }
export interface ActionInfo { name: string; category: string; }
export interface ResourceInfo { type: string; id: string; }
export interface ChangeInfo { field?: string; operation: string; old?: unknown; new?: unknown; }

export interface AuditEventData {
  schemaVersion: string;
  actor?: ActorInfo;
  action: ActionInfo;
  resource?: ResourceInfo;
  changes?: Record<string, ChangeInfo>;
  outcome: string;
  severity?: string;
  correlationId?: string;
  causationId?: string;
}

export interface AuditEvent {
  specversion: string;
  id: string;
  source: string;
  type: string;
  subject?: string;
  time: string;
  datacontenttype: string;
  data: AuditEventData;
}