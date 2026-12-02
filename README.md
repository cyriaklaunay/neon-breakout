# Magic Legends

RPG mobile 3D de collection de heros et combat strategique automatique.

## Configuration requise

- **Unity** : 2022.3 LTS (2022.3.54f1)
- **Pipeline** : Universal Render Pipeline (URP)
- **Plateforme cible** : Android (API 24+), iOS a terme
- **Orientation** : Paysage uniquement

## Ouvrir le projet

1. Installer Unity 2022.3.54f1 via Unity Hub
2. Cloner ce depot
3. Ouvrir le dossier racine dans Unity Hub
4. Unity importera automatiquement les packages (URP, TextMeshPro, Input System, etc.)

## Structure

```
Assets/
  Scripts/
    Core/          # Moteur de combat deterministe, donnees, sauvegarde
    Progression/   # Niveaux, etoiles, eveil, transcendance
    Economy/       # Monnaies, recompenses, gemmes
    Campaign/      # Stages, chapitres, progression campagne
    UI/            # Ecrans, composants, interface de combat
    Combat3D/      # Rendu 3D du combat, camera, animations
    Editor/        # Outils editeur Unity
  Resources/
    Data/          # Catalogues JSON (heros, supports, reliques, stages)
    Prefabs/       # Prefabs UI et combat
    Materials/     # Materiaux URP
  Scenes/          # Scenes Unity (Titre, Accueil, Combat)
  Art/             # Textures, modeles, animations, UI
  Tests/           # Tests EditMode et PlayMode
ProjectSettings/   # Configuration Unity
Documentation/     # Notes de conception
```

## Licence

Projet prive - Tous droits reserves.
