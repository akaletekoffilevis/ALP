# Scalability — ALP

## Stratégie

- **Montée en charge horizontale** pour les services sollicités (Ingestion, Processing, Query).
- **Partitionnement temporel** des événements (mensuel) pour les grandes tables.
- **Indexation** adaptée aux filtres les plus utilisés.
- **Kubernetes** à terme si justifié par la charge et les besoins d'exploitation.

## Services à scaler

| Service | Stratégie |
|---|---|
| Ingestion | Instances multiples derrière un load balancer |
| Processing | Plusieurs consommateurs RabbitMQ |
| Query | Instances indépendantes selon la charge de recherche |
| Storage | Partitionnement et optimisation des écritures |
| Integrity | Vérification asynchrone par lots |
| Gateway | Instances multiples derrière un répartiteur de charge |

## Principe

Ne pas introduire Kubernetes dès le premier jour si Docker Compose suffit. L'architecture doit néanmoins être compatible avec une migration ultérieure.
