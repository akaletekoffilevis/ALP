# Configuration RabbitMQ — ALP

## Image

`rabbitmq:3-management` (Docker).

## Configuration

```yaml
rabbitmq:
  image: rabbitmq:3-management
  environment:
    RABBITMQ_DEFAULT_USER: alp
    RABBITMQ_DEFAULT_PASS: alp
    RABBITMQ_DEFAULT_VHOST: /alp
  ports:
    - "5672:5672"
    - "15672:15672"
  volumes:
    - rabbitdata:/var/lib/rabbitmq
    - ./infrastructure/rabbitmq/definitions:/etc/rabbitmq/definitions:ro
```

## Management UI

http://localhost:15672 (user: alp, password: alp).

## Healthcheck

```yaml
healthcheck:
  test: ["CMD", "rabbitmq-diagnostics", "-q", "ping"]
  interval: 10s
  timeout: 5s
  retries: 5
```

## Définitions

Les exchanges, queues et bindings sont préchargés depuis `infrastructure/rabbitmq/definitions/definitions.json`.
