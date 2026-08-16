using System.Text.Json;
using Argus.Core;

namespace Argus.Core.Memory;

/// <summary>
/// Byte persistence for Biological Sweep Memory.
///
/// BiologicalSweepMemory owns semantic meaning.
///
/// This store owns only serialization, restoration and durable-file mechanics.
///
/// Missing durable state means no active sweep.
///
/// Corrupt or incomplete durable state is rejected rather than silently
/// becoming invented empty Memory.
///
/// The persistence document deliberately keeps CandidateBodyKeys optional so
/// the original BSR-01 JSON shape containing only StartedAtUtc remains
/// readable.
/// </summary>
public sealed class BiologicalSweepMemoryFileStore
    : IBiologicalSweepMemoryStore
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
            BiologicalSweepMemoryDocument? stored =
                JsonSerializer.Deserialize<
                    BiologicalSweepMemoryDocument>(
                        json,
                        JsonOptions);


            if (stored is null)
            {
                throw new InvalidDataException(
                    "Biological Sweep Memory file contained no active sweep record.");
            }


            ValidateStartTime(
                stored.StartedAtUtc);


            BodyBiologyKey[] candidates =
                stored.CandidateBodyKeys ??
                Array.Empty<BodyBiologyKey>();


            ValidateCandidateIdentities(
                candidates);


            return
                BiologicalSweepMemory.Restore(
                    new BiologicalSweep(
                        StartedAtUtc:
                            stored
                                .StartedAtUtc
                                .ToUniversalTime()),
                    candidates);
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


        ValidateStartTime(
            sweep.StartedAtUtc);

        ValidateCandidateIdentities(
            memory.CandidateBodyKeys);


        var stored =
            new BiologicalSweepMemoryDocument(
                StartedAtUtc:
                    sweep
                        .StartedAtUtc
                        .ToUniversalTime(),
                CandidateBodyKeys:
                    memory
                        .CandidateBodyKeys
                        .ToArray());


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
                    stored,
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


    private static void ValidateStartTime(
        DateTimeOffset startedAtUtc)
    {
        if (startedAtUtc == default)
        {
            throw new InvalidDataException(
                "Biological Sweep Memory contained no valid start time.");
        }
    }


    private static void ValidateCandidateIdentities(
        IEnumerable<BodyBiologyKey> candidates)
    {
        var seen =
            new HashSet<BodyBiologyKey>();


        foreach (BodyBiologyKey candidate in candidates)
        {
            if (!seen.Add(
                    candidate))
            {
                throw new InvalidDataException(
                    "Biological Sweep Memory contained duplicate candidate body identity.");
            }
        }
    }


    private sealed record BiologicalSweepMemoryDocument(
        DateTimeOffset StartedAtUtc,
        BodyBiologyKey[]? CandidateBodyKeys =
            null);
}