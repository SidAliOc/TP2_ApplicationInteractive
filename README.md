# Agence touristique – TP 2 (420-3GP-BB)

Application .NET MAUI (C#) en architecture MVVM, sans framework MVVM. Persistance dans des fichiers XML locaux.

Équipe : Sid Ali Ouchiha 2546798 
Dépôt Git : https://github.com/SidAliOc/TP2_ApplicationInteractive.git

# Démarrer
1. Ouvrir `AgenceTouristique/AgenceTouristique.slnx` dans Visual Studio 2026 (charge de travail .NET MAUI installée).
2. Projet de démarrage : `AgenceTouristique.Maui` (Windows Machine ou émulateur Android).
3. Compte de démonstration : `qwerty@example.com` / `sidali12` (voir `Resources/Raw/Data/utilisateurs.xml`).
4. Tests : *Test > Exécuter tous les tests* (projet `AgenceTouristique.Tests`).

# Structure
```
AgenceTouristique.Modeles      Modèles, interfaces de services, lecture/écriture XML (aucune référence MAUI)
AgenceTouristique.ViewModeles  BaseViewModel, Commande, CommandeAsynchrone, ViewModels   -> Modèles
AgenceTouristique.Maui         Pages XAML, services XML (FileSystem), DI                   -> Modèles, ViewModeles
AgenceTouristique.Tests        NUnit                                                       -> Modèles, ViewModeles
```

# Données XML
Les fichiers de `Resources/Raw/Data` sont en lecture seule (dans le paquet). Au premier démarrage,
chaque fichier est copié dans `FileSystem.AppDataDirectory`; toutes les lectures/écritures utilisent cette copie.
Pour repartir des données initiales, désinstaller l'application ou supprimer les fichiers de ce dossier.

# État d'avancement
- [x] Étape 1 : structure de la solution, modèles, interfaces, XML, services, commandes
- [x] Étape 2 : connexion + inscription (ViewModels, pages XAML, navigation Shell, tests)
- [x] Étape 3a : liste des voyages, recherche et filtres (VoyagesViewModel, VoyagesPage, tests)
- [x] Étape 3b : détail + réservation (DetailVoyageViewModel, DetailVoyagePage, tests)
- [X] Étape 4 : historique et annulation
- [ ] Étape 5 : pages XAML, navigation Shell, tests, vérification Windows/Android
