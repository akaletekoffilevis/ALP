# Règles métier — ALP

## Règles fondamentales

1. Chaque événement d'audit doit être associé à une organisation (tenant).
2. Les événements conservés ne sont pas modifiables directement.
3. Les corrections passent par des événements complémentaires traçables.
4. Les données sensibles sont masquées selon les politiques applicables.
5. L'isolation des tenants est appliquée dans les API, les services et les requêtes de stockage.
6. Un événement accepté n'est pas encore persisté (distinction RECEIVED/ACCEPTED/PERSISTED).
7. Les SDK distinguent les événements capturés automatiquement et enregistrés explicitement.
8. ALP audite ses propres opérations sensibles (méta-audit).
9. Les clés API ne sont jamais conservées en clair.
10. Les politiques de suppression respectent les obligations légales.

## Règles de collecte

- Les types d'événements sont configurables par politique.
- Les champs sensibles sont masqués avant persistance.
- Les anciennes et nouvelles valeurs sont limitées aux champs autorisés.

## Règles de conservation

- Chaque organisation définit ses durées de conservation.
- Les politiques de suppression sont documentées.
- Les événements conservés comme preuves ne sont pas modifiés.
