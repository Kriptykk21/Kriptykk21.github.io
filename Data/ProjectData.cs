using Portfolio.Models;

namespace Portfolio.Data;

public static class ProjectData
{
    public static readonly IReadOnlyList<Project> All = new List<Project>
    {
        new(
            Title: "TaskKeep",
            Status: "Live · Blazor PWA · .NET 11",
            Pitch: "A habit and task app disguised as a medieval city builder. Complete real-life quests, earn gold, and grow an isometric town where every building has a job: daily harvests, habit streaks, a forge, market deals and achievements. Installable on iPhone and works offline.",
            Image: "images/taskkeep.jpeg",
            ImageAlt: "TaskKeep on iPhone: an isometric medieval town with buildings, trees and a lake",
            Systems: new[]
            {
                "8 × 8 isometric map with free placement: a ghost building follows the mouse or finger and turns green or red, plus drag and pinch-to-zoom.",
                "Every building has a job: farm harvests, Tavern habits with streaks, Blacksmith upgrades, daily Market deals and Castle achievements with titles.",
                "All game rules in a separate C# library with no UI, ready to reuse in a .NET MAUI app.",
                "Testable time with .NET's TimeProvider, a versioned save format (v10, every old save still loads) and deterministic daily deals.",
                "XXX xUnit tests that run on every push before GitHub Actions deploys the app."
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