using System.IO.Compression;
using SixLabors.ImageSharp.Advanced;

namespace Garethp.ModsOfMistriaInstallerLib.Utils;

public class ZipFileModifier(ZipArchive archive) : IFileModifier
{
    private ZipArchive _archive = archive;

    // Detected once, up front: the archive is only ever extended in the
    // logical layout it was opened with.
    private readonly bool _flat = AssetsArchiveLayout.IsFlat(archive.Entries.Select(entry => entry.FullName));

    private string Entry(string file) => AssetsArchiveLayout.ToEntryName(file, _flat);

    public bool Exists(string file)
    {
        file = Entry(file);
        return _archive.GetEntry(file) != null || _archive.GetEntry($"{file}/") != null;
    }

    public string[] FindFiles(string path, string pattern)
    {
        path = Entry(path);
        return _archive
                .Entries
                .Select(entry => entry.FullName)
                .Where(name =>
                    name.StartsWith(path) && name.Contains(pattern) && !name.EndsWith('/')
                )
                .Select(name => AssetsArchiveLayout.ToLogicalName(name, _flat))
                .ToArray()
            ;
    }

    public string Read(string file)
    {
        var stream = GetReadStream(file);
        using var reader = new StreamReader(stream);
        var contents = reader.ReadToEnd();

        reader.Close();

        return contents;
    }

    public Stream GetReadStream(string file)
    {
        var logical = file.Replace('\\', '/');
        file = Entry(file);
        var entry = _archive.GetEntry(file);
        if (entry == null)
            throw new FileNotFoundException(logical);

        return entry.Open();
    }

    public void Write(string file, string contents)
    {
        var stream = GetWriteStream(file);
        stream.SetLength(contents.Length);
        using var writer = new StreamWriter(stream);
        writer.Write(contents);
        writer.Close();
    }

    public void Write(string file, byte[] contents)
    {
        // Update mode opens existing entries in place, so truncate first or a
        // shorter write keeps the old entry's tail
        using var stream = GetWriteStream(file);
        stream.SetLength(0);
        stream.Write(contents);
    }

    public Stream GetWriteStream(string file)
    {
        file = Entry(file);
        var entry = _archive.GetEntry(file);
        if (entry == null)
            entry = _archive.CreateEntry(file);

        var stream = entry.Open();
        return stream;
    }

    public bool ConditionalRestoreBackup(string file, Func<bool> condition)
    {
        return true;
    }

    public void Close()
    {
        _archive.Dispose();
    }
}