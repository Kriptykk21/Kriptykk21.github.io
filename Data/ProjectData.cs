using Portfolio.Models;

namespace Portfolio.Data;

public static class ProjectData
{
    public static readonly IReadOnlyList<Project> All = new List<Project>
    {
        new(
            Title: "TaskKeep",
            Status: "Live · Blazor PWA · .NET 11",
            Pitch: "A medieval town builder powered by your real-life tasks. Complete quests in real life, earn gold, and grow your own kingdom. Installable on iPhone and works offline.",
            Image: "images/taskkeep.jpeg",
            ImageAlt: "TaskKeep on iPhone: the Town screen with building cards and gold",
            Systems: new[]
            {
                "Game rules in a separate C# library with no UI dependency, ready to reuse in a .NET MAUI app.",
                "Daily reward limits tested with .NET's TimeProvider and a fake clock.",
                "Versioned save data: snapshot records serialized to JSON in local storage.",
                "Reusable Blazor components using the \"data down, events up\" pattern.",
                "53 xUnit tests that run on every push before GitHub Actions deploys the app."
            },
            Tech: new[] { "C#", ".NET 11", "Blazor PWA", "xUnit", "GitHub Actions" },
            CodeUrl: "https://github.com/Kriptykk21/TaskKeep",
            LiveUrl: "https://kriptykk21.github.io/TaskKeep/",
            PhoneImage: true),

        new(
            Title: "Ashen Dominion",
            Status: "In development · 3D · Unity",
            Pitch: "A dark-fantasy real-time strategy game where light is the core resource. The combat is StarCraft-style: unit control, micro and hard counters.",
            Image: "images/ashen.jpg",
            ImageAlt: "Ashen Dominion in-game: base, workers, resource HUD and minimap",
            Systems: new[]
            {
                "Layered economy: ash falls from the sky, embers drop as contested shards, and dead units leave cinders for upgrades.",
                "Asymmetric factions: each faction values resources differently. The Cult runs on its own resource, Umbra.",
                "Faction AI: a shared AI base with different behaviour for the Ashborn and the Cult.",
                "Modular abilities: Ignite, Ambush, Curse, Rally Light, Shield Wall and more, all built on one ability base, plus status effects.",
                "Map generation and a light grid that tracks which parts of the map are lit."
            },
            Tech: new[] { "Unity 3D", "C#", "Git / GitHub" },
            CodeUrl: "https://github.com/Kriptykk21/ashen-dominion-showcase"),

        new(
            Title: "Memory Crumbs",
            Status: "In development · 3D first-person · Unity",
            Pitch: "A cozy first-person escape room. You inherit your late grandma's house, the door jams shut behind you, and her letter turns it into a treasure hunt for a hidden spare key.",
            Image: "images/crumbs-fridge.jpg",
            ImageAlt: "Memory Crumbs: open fridge with an interaction prompt and the inventory hotbar",
            Systems: new[]
            {
                "First-person interaction: one interface for everything usable, with context prompts and openable furniture.",
                "Inventory hotbar: pick up, drop and combine items through recipes.",
                "Inspection mode: pick up any object to rotate and zoom it.",
                "Puzzles built on a shared base class, including a code lock with rotating dials.",
                "A custom editor tool that generates item icons."
            },
            Tech: new[] { "Unity 3D", "C#", "Editor tools" },
            CodeUrl: "https://github.com/Kriptykk21/memory-crumbs-showcase"),

        new(
            Title: "Tower Defense",
            Status: "Learning project · Unity",
            Pitch: "A tower defense game I'm building step by step in my programming classes, to practise clean, structured gameplay code.",
            Image: null,
            ImageAlt: null,
            Systems: new[]
            {
                "Enemy pathing along waypoints",
                "Tower targeting and shooting",
                "Waves, health and currency"
            },
            Tech: new[] { "Unity", "C#" },
            CodeUrl: null)
    };
}