namespace Garethp.ModsOfMistriaInstallerLib.Utils;

// The game's assets.zip has been seen in two layouts:
//   rooted - every entry sits under "assets/" ("assets/fiddle/locations.toml")
//   flat   - the zip root *is* the assets folder ("fiddle/locations.toml")
//
// MOMI addresses everything by its rooted name ("assets/..."), because that is
// how mods, the seam catalog and the installers all spell paths. This class is
// the single place that translates between those logical names and the entry
// names actually stored in the archive, so the rest of the installer does not
// care which layout the current game build ships.
public static class AssetsArchiveLayout
{
    public const string Root = "assets/";

    // Top-level folders that only exist in the game's own asset tree. Used to
    // recognise a flat archive without mistaking an empty or marker-only zip
    // (for example one that only holds manifest.toml) for one.
    private static readonly string[] GameRoots = ["fiddle/", "gml/", "animations/", "tiled/"];

    public static bool IsFlat(IEnumerable<string> entryNames)
    {
        var sawGameRoot = false;
        foreach (var raw in entryNames)
        {
            var name = raw.Replace('\\', '/');
            if (name.StartsWith(Root, StringComparison.Ordinal)) return false;
            if (!sawGameRoot && GameRoots.Any(root => name.StartsWith(root, StringComparison.Ordinal)))
                sawGameRoot = true;
        }

        return sawGameRoot;
    }

    // Logical ("assets/...") path -> the name the archive stores it under.
    // Paths outside assets/ (such as the manifest.toml marker) are untouched.
    public static string ToEntryName(string path, bool flat)
    {
        path = path.Replace('\\', '/');
        if (flat && path.StartsWith(Root, StringComparison.Ordinal))
            return path[Root.Length..];

        return path;
    }

    // Archive entry name -> logical ("assets/...") path.
    public static string ToLogicalName(string entryName, bool flat)
    {
        if (!flat || entryName == "manifest.toml" || entryName.StartsWith(Root, StringComparison.Ordinal))
            return entryName;

        return Root + entryName;
    }
}
