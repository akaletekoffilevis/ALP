export interface AlpOptions {
  endpoint: string;
  apiKey?: string;
  projectId: string;
  environment: string;
  captureAuthentication: boolean;
  captureEntityChanges: boolean;
  maskSensitiveData: boolean;
  batchSize: number;
  flushIntervalMs: number;
  maxRetries: number;
  timeoutMs: number;
  sensitiveFields: string[];
}

export const defaultOptions: Partial<AlpOptions> = {
  endpoint: "http://localhost:5000",
  environment: "development",
  captureAuthentication: true,
  captureEntityChanges: true,
  maskSensitiveData: true,
  batchSize: 50,
  flushIntervalMs: 5000,
  maxRetries: 3,
  timeoutMs: 10000,
  sensitiveFields: ["password", "accessToken", "secret", "token", "apiKey"]
};