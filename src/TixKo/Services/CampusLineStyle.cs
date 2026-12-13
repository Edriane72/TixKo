namespace TixKo.Services;

public readonly record struct CampusLineMeta(
    string Code,
    string Subtitle,
    string ColorKey,
    string DotClass,
    string LineClass,
    string BorderColor,
    string TextColor);

public static class CampusLineStyle
{
    public static CampusLineMeta Get(string? campusName)
    {
        var name = campusName?.Trim() ?? string.Empty;

        if (name.Contains("Sta. Mesa", StringComparison.OrdinalIgnoreCase))
            return new("M", "Main Concourse", "red", "tk-dot-red", "tk-line-red", "#c81e17", "#c81e17");
        if (name.Contains("CEA", StringComparison.OrdinalIgnoreCase))
            return new("E", "Engineering Wing", "blue", "tk-dot-blue", "tk-line-blue", "#0039a6", "#0039a6");
        if (name.Contains("Quezon", StringComparison.OrdinalIgnoreCase))
            return new("Q", "North Campus", "blue", "tk-dot-blue", "tk-line-blue", "#0039a6", "#0039a6");
        if (name.Contains("Taguig", StringComparison.OrdinalIgnoreCase))
            return new("T", "South Campus", "yellow", "tk-dot-yellow", "tk-line-yellow", "#ca8a04", "#9a5b00");
        if (name.Contains("San Juan", StringComparison.OrdinalIgnoreCase))
            return new("S", "Metro East Line", "green", "tk-dot-green", "tk-line-green", "#00933c", "#007a32");
        if (name.Contains("COC", StringComparison.OrdinalIgnoreCase))
            return new("C", "Communications Hub", "purple", "tk-dot-purple", "tk-line-purple", "#6b21a8", "#6b21a8");
        if (name.Contains("Hasmin", StringComparison.OrdinalIgnoreCase))
            return new("H", "Hospitality Campus", "teal", "tk-dot-teal", "tk-line-teal", "#0f766e", "#0f766e");

        var code = string.IsNullOrEmpty(name) ? "P" : name[0].ToString().ToUpperInvariant();
        return new(code, "PUP Campus Line", "ink", "tk-dot-ink", "tk-line-ink", "#0b0c0e", "#0b0c0e");
    }
}
