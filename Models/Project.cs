namespace Portfolio.Models;

public record Project(
    string Title,
    string Status,
    string Pitch,
    string? Image,
    string? ImageAlt,
    string[] Systems,
    string[] Tech,
    string? CodeUrl,
    string? LiveUrl = null,
    bool PhoneImage = false);