using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Argus.MissionControl.Presentation;

// =============================================================================
// OPERATION NEW EYES - COMPOSITION EYE BRIDGE
//
// Mission Control owns the external Eye process lifecycle.
//
// The bridge is presentation orchestration only.
//
// It does not interpret telemetry.
// It does not establish cognition.
// It does not decide whether ARGUS should communicate.
// =============================================================================

public sealed class CompositionEyeBridge :
    IDisposable
{
    private readonly object _sync =
        new();


    private readonly Queue<EyeWireMessage> _pending =
        new();


    private NamedPipeServerStream? _pipe;

    private StreamWriter? _writer;

    private Process? _process;


    private bool _started;

    private bool _disposed;


    public bool IsStarted
    {
        get
        {
            lock (_sync)
            {
                return _started;
            }
        }
    }


    public async Task StartAsync(
        IntPtr ownerWindowHandle = default)
    {
        lock (_sync)
        {
            ObjectDisposedException.ThrowIf(
                _disposed,
                this);


            if (_started)
            {
                return;
            }


            _started =
                true;
        }


        string pipeName =
            $"ARGUS.EYE.{Environment.ProcessId}.{Guid.NewGuid():N}";


        _pipe =
            new NamedPipeServerStream(
                pipeName,
                PipeDirection.Out,
                maxNumberOfServerInstances:
                    1,
                PipeTransmissionMode.Byte,
                PipeOptions.Asynchronous);


        string repositoryRoot =
            FindRepositoryRoot();


        // -------------------------------------------------------------
        // DEVELOPMENT EXECUTABLE
        //
        // F5 has already built the complete solution before Mission
        // Control starts.
        //
        // Do not invoke `dotnet run` here: doing so performs another
        // project evaluation/build and was responsible for the repeated
        // ~9 second delay before NEW EYES appeared.
        //
        // The solution currently maps EyePrototype to x86, so use that
        // already-built development output directly.
        // -------------------------------------------------------------

        string eyeBuildRoot =
            Path.Combine(
                repositoryRoot,
                "src",
                "Argus.EyePrototype",
                "bin",
                "x86",
                "Debug");


        if (
            !Directory.Exists(
                eyeBuildRoot))
        {
            throw new DirectoryNotFoundException(
                $"Built Composition Eye directory was not found: {eyeBuildRoot}");
        }


        string? eyeExecutable =
            Directory
                .EnumerateFiles(
                    eyeBuildRoot,
                    "Argus.EyePrototype.exe",
                    SearchOption.AllDirectories)
                .OrderByDescending(
                    File.GetLastWriteTimeUtc)
                .FirstOrDefault();


        if (
            string.IsNullOrWhiteSpace(
                eyeExecutable) ||
            !File.Exists(
                eyeExecutable))
        {
            throw new FileNotFoundException(
                "The already-built Composition Eye executable could not be found.",
                eyeBuildRoot);
        }


        var startInfo =
            new ProcessStartInfo
            {
                FileName =
                    eyeExecutable,

                WorkingDirectory =
                    repositoryRoot,

                UseShellExecute =
                    false,

                CreateNoWindow =
                    true
            };


        startInfo.ArgumentList.Add(
            "--pipe");

        startInfo.ArgumentList.Add(
            pipeName);


        if (
            ownerWindowHandle !=
            IntPtr.Zero)
        {
            startInfo.ArgumentList.Add(
                "--owner-hwnd");

            startInfo.ArgumentList.Add(
                ownerWindowHandle
                    .ToInt64()
                    .ToString());
        }


        _process =
            Process.Start(
                startInfo)
            ?? throw new InvalidOperationException(
                "Composition Eye process could not be started.");


        using var timeout =
            new CancellationTokenSource(
                TimeSpan.FromSeconds(
                    20));


        await _pipe
            .WaitForConnectionAsync(
                timeout.Token);


        lock (_sync)
        {
            if (_disposed)
            {
                return;
            }


            _writer =
                new StreamWriter(
                    _pipe,
                    new UTF8Encoding(
                        encoderShouldEmitUTF8Identifier:
                            false),
                    bufferSize:
                        1024,
                    leaveOpen:
                        true)
                {
                    AutoFlush =
                        true
                };


            while (
                _pending.TryDequeue(
                    out EyeWireMessage? message))
            {
                WriteLocked(
                    message);
            }
        }
    }


    public void ApplyVisualRequest(
        VisualRequest request)
    {
        ArgumentNullException.ThrowIfNull(
            request);


        Send(
            new EyeWireMessage
            {
                Command =
                    EyeWireCommand.VisualRequest,

                Intent =
                    request.Intent,

                Importance =
                    request.Importance,

                Progress =
                    request.Progress,

                Symbol =
                    request.Symbol
            });
    }


    public void SetRetainedBiologicalProgress(
        double progress,
        bool dormant)
    {
        Send(
            new EyeWireMessage
            {
                Command =
                    EyeWireCommand.RetainedBiologicalProgress,

                Progress =
                    Math.Clamp(
                        progress,
                        0.0,
                        1.0),

                Dormant =
                    dormant
            });
    }


    public void SetVisible(
        bool visible)
    {
        Send(
            new EyeWireMessage
            {
                Command =
                    EyeWireCommand.Visibility,

                Visible =
                    visible
            });
    }


    public void SetBounds(
        int x,
        int y,
        int width,
        int height)
    {
        Send(
            new EyeWireMessage
            {
                Command =
                    EyeWireCommand.Bounds,

                X =
                    x,

                Y =
                    y,

                Width =
                    Math.Max(
                        1,
                        width),

                Height =
                    Math.Max(
                        1,
                        height)
            });
    }


    private void Send(
        EyeWireMessage message)
    {
        lock (_sync)
        {
            if (_disposed)
            {
                return;
            }


            if (_writer is null)
            {
                _pending.Enqueue(
                    message);

                return;
            }


            WriteLocked(
                message);
        }
    }


    private void WriteLocked(
        EyeWireMessage message)
    {
        if (_writer is null)
        {
            _pending.Enqueue(
                message);

            return;
        }


        string json =
            JsonSerializer.Serialize(
                message);


        try
        {
            _writer.WriteLine(
                json);
        }
        catch (
            IOException)
        {
            // The renderer process has disappeared.
            //
            // Presentation loss must not damage cognition or authoritative
            // state. Mission Control continues operating.
        }
        catch (
            ObjectDisposedException)
        {
            // Normal during coordinated shutdown.
        }
    }


    private static string FindRepositoryRoot()
    {
        DirectoryInfo? directory =
            new(
                AppContext.BaseDirectory);


        while (directory is not null)
        {
            string solution =
                Path.Combine(
                    directory.FullName,
                    "src",
                    "Argus.slnx");


            if (File.Exists(
                    solution))
            {
                return directory.FullName;
            }


            directory =
                directory.Parent;
        }


        throw new DirectoryNotFoundException(
            "ARGUS repository root could not be resolved from the running Mission Control binary.");
    }


    public void Dispose()
    {
        lock (_sync)
        {
            if (_disposed)
            {
                return;
            }


            if (_writer is not null)
            {
                try
                {
                    WriteLocked(
                        new EyeWireMessage
                        {
                            Command =
                                EyeWireCommand.Shutdown
                        });


                    _writer.Flush();
                }
                catch
                {
                    // Cleanup continues below.
                }
            }


            _disposed =
                true;
        }


        if (_process is not null)
        {
            try
            {
                if (
                    !_process.HasExited &&
                    !_process.WaitForExit(
                        1500))
                {
                    _process.Kill(
                        entireProcessTree:
                            true);
                }
            }
            catch
            {
                // Final cleanup is best effort.
            }
            finally
            {
                _process.Dispose();

                _process =
                    null;
            }
        }


        try
        {
            _writer?.Dispose();
        }
        catch (
            IOException)
        {
            // The Eye may close its pipe immediately after receiving the
            // coordinated Shutdown command.
            //
            // StreamWriter.Dispose performs a final flush. A broken pipe at
            // this point is therefore normal peer closure, not an ARGUS
            // application failure.
        }
        catch (
            ObjectDisposedException)
        {
            // Normal if presentation cleanup already closed the writer.
        }
        finally
        {
            _writer =
                null;
        }


        try
        {
            _pipe?.Dispose();
        }
        catch (
            IOException)
        {
            // Final presentation-channel cleanup is best effort.
        }
        catch (
            ObjectDisposedException)
        {
            // Normal during coordinated shutdown.
        }
        finally
        {
            _pipe =
                null;
        }
    }
}