# Portfolio Freelance — Zeroxed

Projet Blazor WebAssembly en français, cible .NET 11. Ouvrir PortfolioFreelance.csproj dans Visual Studio 2026 avec la charge de travail ASP.NET et développement web et un SDK .NET 11 compatible (préversion si nécessaire). Restaurer NuGet puis lancer avec Ctrl+F5. En ligne de commande : `dotnet run`.

## Personnalisation
Les projets, compétences, services et liens (GitHub, site de jeux vidéo, adresse Formspree) se modifient dans Models/PortfolioData.cs ; le texte de la page dans Pages/Accueil.razor et le formulaire dans Shared/FormulaireContact.razor. Les services sont présentés comme envisagés, non comme prestations déjà commercialisées. Les illustrations sont des symboles CSS, pas des captures réelles.

## GitHub Pages
Créer un dépôt GitHub public, envoyer le contenu de ce dossier sur la branche main (y compris .github). Dans Settings > Pages, choisir GitHub Actions comme source. Le workflow publie automatiquement le site et adapte le chemin de base au dépôt. Consulter Actions pour les erreurs et l'adresse de publication. Si le SDK stable .NET 11 est disponible, retirer dotnet-quality: preview et remplacer les références NuGet flottantes par une version stable correspondante.

Le site est statique (pas de serveur). Le formulaire de contact envoie le nom, l'e-mail et le message au service Formspree, qui les transmet par e-mail ; aucune autre donnée n'est collectée. Le thème choisi est mémorisé dans le navigateur (localStorage).

## Tests automatisés
`tests/test_portfolio.py` vérifie dans un vrai navigateur le filtrage des projets, la persistance du thème et la validation du formulaire (sans rien envoyer à Formspree). Il s'exécute automatiquement après chaque publication (job « tester » du workflow). En local : `pip install playwright`, `python -m playwright install chromium`, puis `python tests/test_portfolio.py <adresse du site>`.
