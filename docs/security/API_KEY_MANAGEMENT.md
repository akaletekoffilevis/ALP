# Gestion des clés API — ALP

## Principe

Les clés d'intégration sont dédiées aux applications clientes. Elles sont stockées sous forme de hash.

## Cycle de vie

1. Création : la clé est générée et affichée une seule fois.
2. Utilisation : la clé est envoyée dans le header `Authorization: Bearer <key>`.
3. Rotation : création d'une nouvelle clé, révocation de l'ancienne.
4. Révocation : la clé est marquée comme révoquée, les requêtes sont rejetées.

## Stockage

- La clé en clair n'est jamais stockée.
- Seul le hash (BCrypt) est conservé dans la base.
- La valeur secrète n'est présentée qu'au moment de la création.

## Sécurité

- Jamais dans le code source.
- Jamais dans les logs.
- Rotation régulière.
- Révocation immédiate en cas de compromission.
- Limitation des permissions par clé.
