# Portfolio Freelance — Zeroxed

Projet Blazor WebAssembly en français, cible .NET 11. Ouvrir PortfolioFreelance.csproj dans Visual Studio 2026 avec la charge de travail ASP.NET et développement web et un SDK .NET 11 compatible (préversion si nécessaire). Restaurer NuGet puis lancer avec Ctrl+F5. En ligne de commande : `dotnet run`.

## Personnalisation
Dans Pages/Accueil.razor, renseigner Email et Github, modifier le nom, les projets et les statuts. Les services sont présentés comme envisagés, non comme prestations déjà commercialisées. Les illustrations sont des symboles CSS, pas des captures réelles.

## GitHub Pages
Créer un dépôt GitHub public, envoyer le contenu de ce dossier sur la branche main (y compris .github). Dans Settings > Pages, choisir GitHub Actions comme source. Le workflow publie automatiquement le site et adapte le chemin de base au dépôt. Consulter Actions pour les erreurs et l'adresse de publication. Si le SDK stable .NET 11 est disponible, retirer dotnet-quality: preview et remplacer les références NuGet flottantes par une version stable correspondante.

Le site est statique : pas de serveur, pas de formulaire d'envoi ni de collecte de données. Le bouton de contact apparaît après configuration de l'adresse. Compilation et déploiement non vérifiés dans Visual Studio.
