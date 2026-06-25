namespace Titanium.Framework;

public static class FrameworkDbProperties
{
    public static string DbTablePrefix { get; set; } = "Framework";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "Framework";
}
