namespace PortfolioFreelance.Models;

/// <summary>
/// Représente un projet présenté dans le portfolio.
/// </summary>
public record Projet(
    string Nom,
    string Categorie,
    string Statut,
    string Description,
    string Tech,
    string Symbole,
    string Url = "",
    string Lien = "Visiter");

/// <summary>
/// Représente une compétence technique ou un domaine d'apprentissage.
/// </summary>
public record Competence(string Titre, string Description);

/// <summary>
/// Données statiques du portfolio.
/// </summary>
public static class PortfolioData
{
    public const string FormspreeUrl = "https://formspree.io/f/meakjanb";
    public const string Github = "https://github.com/Zerox-22";
    public const string PortfolioWeb = "https://zerox-22.github.io/PortfolioFreelance/";
    public const string SiteWeb = "https://zerox-22.github.io/Site_jeux_videos/";

    public static readonly string[] Filtres =
        ["Tous", "Jeux vidéo", "Applications mobiles", "Web", "Outils", "Création 3D"];

    public static readonly Projet[] Projets =
    [
        new("Flappy Copter", "Jeux vidéo", "Publié sur Google Play",
            "Jeu arcade Android avec boutique, missions et progression.",
            "Unity · C# · Android", "✦",
            "https://play.google.com/store/search?q=flappy+copter&c=apps&hl=fr",
            "Rechercher sur Google Play"),
        new("Amzer", "Applications mobiles", "Publié sur Google Play",
            "Application Météo & Prévisions.",
            "Android · Météo", "☀",
            "https://play.google.com/store/apps/details?id=com.jpc.v2&hl=fr",
            "Voir sur Google Play"),
        new("GameForge Prefab AI", "Outils", "En développement",
            "Outils de génération de prefabs, navigation et comportements de PNJ.",
            "Unity · C# · NavMesh", "⌘"),
        new("World Generator", "Jeux vidéo", "En développement",
            "Projet de génération de mondes 3D et intégration de personnages.",
            "Unity · 3D", "◇"),
        new("Portfolio Freelance", "Web", "En ligne",
            "Site personnel présentant mes créations et mon parcours.",
            "Blazor · C# · .NET 11 · GitHub Pages", "</>",
            PortfolioWeb, "Visiter le portfolio"),
        new("GameDev OS", "Outils", "Projet personnel",
            "Organisation gamifiée des activités, projets et objectifs.",
            "Excel · Calc", "▦"),
        new("Site de jeux vidéo", "Web", "En ligne",
            "Site web consacré aux jeux vidéo.",
            "Web · GitHub Pages", "◎",
            SiteWeb, "Visiter le site"),
        new("Jeu de cartes Unity", "Jeux vidéo", "Projet envisagé",
            "Projet de jeu de cartes à collectionner numérique.",
            "Unity · C#", "♠"),
        new("Créations Blender", "Création 3D", "Apprentissage",
            "Modélisation et création de ressources 3D.",
            "Blender · 3D", "△")
    ];

    public static readonly Competence[] Competences =
    [
        new("C# et .NET", "Programmation et développement applicatif."),
        new("Blazor et web", "Interfaces interactives, HTML et CSS."),
        new("Unity", "Gameplay, UI, Android et outils éditeur."),
        new("Blender", "Modélisation et création 3D."),
        new("GitHub", "Gestion de versions et publication web."),
        new("Excel et Calc", "Tableaux de bord et organisation.")
    ];
}
