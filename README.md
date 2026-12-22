# StreamingApi

API d'une application qui propose des films et des séries.

La partie **films** a été écrite par un développeur senior. La partie **séries** a été écrite par un stagiaire, et elle ne fonctionne pas bien.

## Ta mission

1. Trouve et corrige les bugs de la partie **séries**.
2. Nettoie le code : noms, requêtes, codes HTTP, sécurité.
3. Ajoute une route pour noter une série : `POST /api/tv-shows/{id}/reviews`, avec une note de 1 à 5 et un commentaire facultatif.

**Règles**

- N'ouvre pas les fichiers `Movie*` avant la fin. Tu peux appeler les routes des films pour comparer.
- Explique ce que tu fais à voix haute.
- La documentation et les recherches sont autorisées.

## Lancer le projet

Il te faut le [SDK .NET 10](https://dotnet.microsoft.com/download). Aucune base de données à installer.

```bash
dotnet watch
```

Ouvre ensuite http://localhost:5080 : cette page permet d'appeler toutes les routes.

La base est un fichier SQLite, `streaming.db`. Elle est recréée avec les mêmes données à chaque lancement.

## Comportement attendu pour les séries

| Route | Résultat attendu |
|---|---|
| `GET /api/tv-shows` | Toutes les séries, avec leur nombre d'avis |
| `GET /api/tv-shows/{id}` | Une série avec le nom de ses genres |
| `GET /api/tv-shows/search?text=` | Les séries dont le titre contient le texte |
| `GET /api/tv-shows/ranking` | Toutes les séries, de la mieux notée à la moins bien notée. Celles sans avis à la fin |
| `POST /api/tv-shows` | Crée une série avec ses genres (`genreIds`) |
| `PATCH /api/tv-shows/{id}/seasons` | Change le nombre de saisons de cette série |
| `DELETE /api/tv-shows/{id}` | Supprime cette série |

Une série qui n'existe pas doit renvoyer une 404.

## Où est quoi

- `Services/*Service.cs` : lecture et écriture avec **EF Core**
- `Services/*Queries.cs` : requêtes SQL avec **Dapper**
- `Models` : les tables. `Dtos` : ce que l'API reçoit et renvoie.
