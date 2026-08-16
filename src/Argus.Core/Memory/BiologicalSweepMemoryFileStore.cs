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
///
/// Corrupt or incomplete durable state is rejected rather than silently
/// becoming invented empty Memory.
/// </summary>
public sealed class BiologicalSweepMemoryFileStore
{
    private static readonly JsonSerializerOptions JsonOptions =
        new()
        {
            WriteIndented =
                true,

            RespectRequiredConstructorParameters =
                true
        };


    private readonly string _filePath;


    public BiologicalSweepMemoryFileStore(
        string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            filePath);


        _filePath =
            Path.GetFullPath(
                filePath);
    }


    public string FilePath =>
        _filePath;


    public static string GetDefaultFilePath()
    {
        string localApplicationData =
            Environment.GetFolderPath(
                Environment.SpecialFolder
                    .LocalApplicationData);


        return Path.Combine(
            localApplicationData,
            "ARGUS",
            "memory",
            "biological-sweep.json");
    }


    public BiologicalSweepMemory Load()
    {
        if (!File.Exists(
                _filePath))
        {
            return
                new BiologicalSweepMemory();
        }


        string json =
            File.ReadAllText(
                _filePath);


        try
        {
            BiologicalSweep? sweep =
                JsonSerializer.Deserialize<
                    BiologicalSweep>(
                        json,
                        JsonOptions);


            if (sweep is null)
            {
                throw new InvalidDataException(
                    "Biological Sweep Memory file contained no active sweep record.");
            }


            Validate(
                sweep);


            return
                BiologicalSweepMemory.Restore(
                    sweep);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException(
                "Biological Sweep Memory file is not valid durable sweep data.",
                exception);
        }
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
                    _filePath))
            {
                File.Delete(
                    _filePath);
            }


            return;
        }


        Validate(
            sweep);


        string? directory =
            Path.GetDirectoryName(
                _filePath);


        if (!string.IsNullOrWhiteSpace(
                directory))
        {
            Directory.CreateDirectory(
                directory);
        }


        string temporaryPath =
            _filePath +
            "." +
            Guid.NewGuid().ToString("N") +
            ".tmp";


        try
        {
            string json =
                JsonSerializer.Serialize(
                    sweep,
                    JsonOptions);


            File.WriteAllText(
                temporaryPath,
                json);


            File.Move(
                temporaryPath,
                _filePath,
                overwrite:
                    true);
        }
        finally
        {
            if (File.Exists(
                    temporaryPath))
            {
                File.Delete(
                    temporaryPath);
            }
        }
    }


    private static void Validate(
        BiologicalSweep sweep)
    {
        if (
            sweep.StartedAtUtc ==
                default)
        {
            throw new InvalidDataException(
                "Biological Sweep Memory contained no valid start time.");
        }
    }
}
