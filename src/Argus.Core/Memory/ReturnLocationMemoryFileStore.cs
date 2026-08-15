using System.Text.Json;

namespace Argus.Core.Memory;

/// <summary>
/// Durable byte storage for bounded return-location Memory.
///
/// This class does not decide what should be remembered, whether the Commander
/// has left, whether a return occurred, or whether ARGUS should communicate.
///
/// ReturnLocationMemory owns those semantics.
///
/// This store only saves and restores the semantic record.
/// </summary>
public sealed class ReturnLocationMemoryFileStore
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


    public ReturnLocationMemoryFileStore(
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
            "return-location-open-loop.json");
    }


    public ReturnLocationMemory Load()
    {
        if (!File.Exists(
                _filePath))
        {
            return
                new ReturnLocationMemory();
        }


        string json =
            File.ReadAllText(
                _filePath);


        try
        {
            ReturnLocationOpenLoop? stored =
                JsonSerializer.Deserialize<
                    ReturnLocationOpenLoop>(
                        json,
                        JsonOptions);


            if (stored is null)
            {
                throw new InvalidDataException(
                    "Return-location Memory file contained no Memory record.");
            }


            Validate(
                stored);


            return
                ReturnLocationMemory.Restore(
                    stored);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException(
                "Return-location Memory file is not valid JSON.",
                exception);
        }
    }


    public void Save(
        ReturnLocationMemory memory)
    {
        ArgumentNullException.ThrowIfNull(
            memory);


        ReturnLocationOpenLoop? current =
            memory.Current;


        if (current is null)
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
            current);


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
                    current,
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
        ReturnLocationOpenLoop memory)
    {
        if (
            memory.ArmedAtUtc.HasValue &&
            memory.ArmedAtUtc.Value <=
                memory.CreatedAtUtc
        )
        {
            throw new InvalidDataException(
                "Return-location Memory was not armed later than it was created.");
        }


        if (
            memory.ResolvedAtUtc.HasValue &&
            !memory.ArmedAtUtc.HasValue
        )
        {
            throw new InvalidDataException(
                "Resolved return-location Memory has no proven departure.");
        }


        if (
            memory.ResolvedAtUtc.HasValue &&
            memory.ArmedAtUtc.HasValue &&
            memory.ResolvedAtUtc.Value <=
                memory.ArmedAtUtc.Value
        )
        {
            throw new InvalidDataException(
                "Return-location Memory did not resolve later than its proven departure.");
        }
    }
}
