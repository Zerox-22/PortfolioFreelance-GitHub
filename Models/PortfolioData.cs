namespace PortfolioFreelance.Models;

/// <summary>
/// Catégories de projets disponibles pour le filtrage.
/// </summary>
public enum CategorieProjet
{
    JeuxVideo,
    ApplicationsMobiles,
    Web,
    Outils,
    Creation3D
}

/// <summary>
/// Représente un projet présenté dans le portfolio.
/// </summary>
public record Projet(
    string Nom,
    CategorieProjet Categorie,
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
/// Représente un service freelance envisagé.
/// </summary>
public record Service(string Titre, string Description);

/// <summary>
/// Données statiques du portfolio.
/// </summary>
public static class PortfolioData
{
    public const string FormspreeUrl = "https://formspree.io/f/meakjanb";
    public const string Github = "https://github.com/Zerox-22";
    public const string SiteWeb = "https://zerox-22.github.io/Site_jeux_videos/";

    public static readonly (CategorieProjet? Categorie, string Libelle)[] Filtres =
    [
        (null, "Tous"),
        (CategorieProjet.JeuxVideo, "Jeux vidéo"),
        (CategorieProjet.ApplicationsMobiles, "Applications mobiles"),
        (CategorieProjet.Web, "Web"),
        (CategorieProjet.Outils, "Outils"),
        (CategorieProjet.Creation3D, "Création 3D")
    ];

    public static readonly Projet[] Projets =
    [
        new("Flappy Copter", CategorieProjet.JeuxVideo, "Publié sur Google Play",
            "Jeu arcade Android avec boutique, missions et progression.",
            "Unity · C# · Android", "✦",
            "https://play.google.com/store/apps/details?id=jpc.com",
            "Voir sur Google Play"),
        new("Amzer", CategorieProjet.ApplicationsMobiles, "Publié sur Google Play",
            "Application Météo & Prévisions.",
            "Android · Météo", "☀",
            "https://play.google.com/store/apps/details?id=com.jpc.v2&hl=fr",
            "Voir sur Google Play"),
        new("GameForge Prefab AI", CategorieProjet.Outils, "En développement",
            "Outils de génération de prefabs, navigation et comportements de PNJ.",
            "Unity · C# · NavMesh", "⌘",
            "https://drive.google.com/file/d/1LhIulUVT8KLHIbAiADf32MBnQcUltMqU/view?usp=drive_link",
            "Télécharger sur Google Drive"),
        new("World Generator", CategorieProjet.JeuxVideo, "En développement",
            "Projet de génération de mondes 3D et intégration de personnages.",
            "Unity · 3D", "◇",
            "https://drive.google.com/file/d/17ZKZOWDdbTm2tZhcfiKSb5IX2K4sKGKk/view?usp=sharing",
            "Télécharger sur Google Drive"),
        new("GameDev OS", CategorieProjet.Outils, "Projet personnel",
            "Organisation gamifiée des activités, projets et objectifs. Démonstration avec données fictives.",
            "LibreOffice Calc · ODS", "▦",
            "https://drive.google.com/file/d/1DM9VufJM_NRY30S2gvcpgzqRgu9IC0Pn/view",
            "Télécharger la démo (.ods)"),
        new("ProWebBrowser", CategorieProjet.Outils, "Projet personnel",
            "Projet de navigateur web pour Windows avec une interface Windows Forms.",
            "C++/CLI · Windows Forms · Visual Studio", "◉",
            "https://drive.google.com/file/d/1nP0PG8wM5KL7GRpmkRA42i1Lnod-QXZj/view",
            "Télécharger sur Google Drive"),
        new("ProWord", CategorieProjet.Outils, "Projet personnel",
            "Projet de traitement de texte pour Windows avec une interface Windows Forms.",
            "C++/CLI · Windows Forms · Visual Studio", "▤",
            "https://drive.google.com/file/d/1gMf3mLASwJD58W8Ph-Ub8_orN1eXz1ua/view",
            "Télécharger sur Google Drive"),
        new("ProCopyPaste", CategorieProjet.Outils, "Version compilée",
            "Projet d’outil de copier-coller pour Windows. Archive contenant l’exécutable et ses fichiers .NET ; exécution non vérifiée.",
            ".NET · Windows", "▣",
            "https://drive.google.com/file/d/118Q6WXXW3-FkCkPq_pEONxQJqvF2NYUQ/view",
            "Télécharger sur Google Drive"),
        new("Site de jeux vidéo", CategorieProjet.Web, "En ligne",
            "Site web consacré aux jeux vidéo.",
            "Web · GitHub Pages", "◎",
            SiteWeb, "Visiter le site"),
        new("Jeu de cartes Unity", CategorieProjet.JeuxVideo, "Projet envisagé",
            "Projet de jeu de cartes à collectionner numérique.",
            "Unity · C#", "♠"),
        new("Créations Blender", CategorieProjet.Creation3D, "Apprentissage",
            "Modélisation et création de ressources 3D.",
            "Blender · 3D", "△",
            "https://drive.google.com/file/d/1MHOYP2arisMizU6unETUPKdh-RYAZnis/view",
            "Télécharger sur Google Drive")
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

    public static readonly Service[] Services =
    [
        new("Sites web", "Sites vitrines, portfolios et interfaces responsives avec Blazor."),
        new("Développement C#", "Prototypes, outils et automatisation de tâches."),
        new("Création de jeux", "Prototypes Unity, interfaces et systèmes de gameplay.")
    ];
}
