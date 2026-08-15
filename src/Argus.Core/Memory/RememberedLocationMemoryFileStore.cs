using System.Text.Json;

namespace Argus.Core.Memory;

/// <summary>
/// FM-049.
///
/// Durable byte storage for explicitly remembered locations.
///
/// RememberedLocationMemory owns semantic meaning and duplicate behaviour.
///
/// This store owns only durable serialization, restoration and validation.
///
/// Body-scoped remembered locations are deliberately rejected by this first
/// implementation because authoritative fulfilment of the currently understood
/// "Remember this planet." request has not yet been earned.
/// </summary>
public sealed class RememberedLocationMemoryFileStore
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


    public RememberedLocationMemoryFileStore(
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
            "remembered-locations.json");
    }


    public RememberedLocationMemory Load()
    {
        if (!File.Exists(
                _filePath))
        {
            return
                new RememberedLocationMemory();
        }


        string json =
            File.ReadAllText(
                _filePath);


        try
        {
            List<RememberedLocation?>? stored =
                JsonSerializer.Deserialize<
                    List<RememberedLocation?>>(
                        json,
                        JsonOptions);


            if (stored is null)
            {
                throw new InvalidDataException(
                    "Remembered-location Memory file contained no location collection.");
            }


            var restored =
                new List<RememberedLocation>();

            var identities =
                new HashSet<(long SystemAddress, int? BodyId)>();


            foreach (RememberedLocation? location in stored)
            {
                if (location is null)
                {
                    throw new InvalidDataException(
                        "Remembered-location Memory contained a null location.");
                }


                ValidateSupportedLocation(
                    location);


                if (!identities.Add(
                        (
                            location.SystemAddress,
                            location.BodyId
                        )))
                {
                    throw new InvalidDataException(
                        "Remembered-location Memory contained duplicate stable location identity.");
                }


                restored.Add(
                    location with
                    {
                        RememberedAtUtc =
                            location
                                .RememberedAtUtc
                                .ToUniversalTime()
                    });
            }


            return
                RememberedLocationMemory.Restore(
                    restored);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException(
                "Remembered-location Memory file is not valid JSON.",
                exception);
        }
    }


    public void Save(
        RememberedLocationMemory memory)
    {
        ArgumentNullException.ThrowIfNull(
            memory);


        ValidateCollection(
            memory.Locations);


        if (memory.Locations.Count == 0)
        {
            if (File.Exists(
                    _filePath))
            {
                File.Delete(
                    _filePath);
            }


            return;
        }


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
                    memory.Locations,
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


    private static void ValidateCollection(
        IReadOnlyList<RememberedLocation> locations)
    {
        var identities =
            new HashSet<(long SystemAddress, int? BodyId)>();


        foreach (RememberedLocation location in locations)
        {
            ValidateSupportedLocation(
                location);


            if (!identities.Add(
                    (
                        location.SystemAddress,
                        location.BodyId
                    )))
            {
                throw new InvalidDataException(
                    "Remembered-location Memory contained duplicate stable location identity.");
            }
        }
    }


    private static void ValidateSupportedLocation(
        RememberedLocation location)
    {
        if (location.BodyId.HasValue)
        {
            throw new InvalidDataException(
                "Body-scoped remembered locations are not supported by the current FM-049 implementation.");
        }
    }
}
