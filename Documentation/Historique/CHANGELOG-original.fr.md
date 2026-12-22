# Changelog

Toutes les modifications notables du dépôt `GSEVS-GalacticShrine-Pack-Apparence` doivent être documentées dans ce fichier.

Format inspiré de [Keep a Changelog](https://keepachangelog.com/fr/1.1.0/).
Ce projet utilise une logique de versionnement alignée sur les versions d'assembly du projet `.csproj`.

---

## [1.0.0.0] - 2026-07-04

### Résumé

Cette version initialise l’intégration entre `GalacticShrine.Pack` et `GalacticShrine.Apparence` pour charger des ressources Apparence depuis des paquets `GsP`.

### Dépôt

- Projet `GalacticShrine.Pack.Apparence` : dépôt `GSEVS-GalacticShrine-Pack-Apparence`.
- Modèle cible : une DLL = un dépôt GitHub dédié.

### Dépendances projet

- `GalacticShrine.Apparence`
- `GalacticShrine.Pack`
- `GalacticShrine.Images`
- `GalacticShrine`

### Ajouté

- Ajout de `ChargeurImageGsP`.
- Ajout de `ChargeurRessourceApparenceGsP`.
- Ajout du chargement de ressources Apparence depuis un paquet `GsP`.

### Notes

- Première entrée de changelog créée à partir de l’état réel de l’archive récente.
- Les changements antérieurs éventuels ne sont pas détaillés dans ce dépôt.
