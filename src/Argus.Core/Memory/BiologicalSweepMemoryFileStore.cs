using System.Text.Json;

namespace Argus.Core.Memory;

/// <summary>
/// Byte persistence for Biological Sweep Memory.
///
/// This component does not decide whether a sweep should start.
///
/// BiologicalSweepMemory owns semantic meaning.
///
/// Missing durable state means no active sweep.
/// </summary>
public sealed class BiologicalSweepMemoryFileStore
{
    private static readonly JsonSerializerOptions JsonOptions =
        new()
        {
            WriteIndented =
                true
        };


    private readonly string _path;


    public BiologicalSweepMemoryFileStore(
        string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            path);


        _path =
            path;
    }


    public BiologicalSweepMemory Load()
    {
        if (!File.Exists(
                _path))
        {
            return
                new BiologicalSweepMemory();
        }


        string json =
            File.ReadAllText(
                _path);


        BiologicalSweep? sweep =
            JsonSerializer.Deserialize<
                BiologicalSweep>(
                    json,
                    JsonOptions);


        return
            BiologicalSweepMemory.Restore(
                sweep);
    }


    public void Save(
        BiologicalSweepMemory memory)
    {
        ArgumentNullException.ThrowIfNull(
            memory);


        BiologicalSweep? sweep =
            memory.ActiveSweep;


        if (sweep is null)
        {
            if (File.Exists(
                    _path))
            {
                File.Delete(
                    _path);
            }


            return;
        }


        string? directory =
            Path.GetDirectoryName(
                _path);


        if (!string.IsNullOrWhiteSpace(
                directory))
        {
            Directory.CreateDirectory(
                directory);
        }


        string json =
            JsonSerializer.Serialize(
                sweep,
                JsonOptions);


        File.WriteAllText(
            _path,
            json);
    }
}
