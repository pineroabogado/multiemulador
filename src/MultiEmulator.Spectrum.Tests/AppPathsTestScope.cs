using MultiEmulator.Spectrum.Services;

namespace MultiEmulator.Spectrum.Tests;

/// <summary>
/// Aísla <see cref="AppPaths"/> (incl. <c>Juegos/</c>) bajo un directorio temporal.
/// </summary>
internal sealed class AppPathsTestScope : IDisposable
{
    private readonly string _tempRoot;

    public AppPathsTestScope()
    {
        _tempRoot = Path.Combine(
            Path.GetTempPath(),
            "MULTIEMULADOR-AppPaths-" + Guid.NewGuid().ToString("N"));
        AppPaths.SetRootForTests(_tempRoot);
        AppPaths.EnsureCreated();
    }

    public string TempRoot => _tempRoot;

    public string JuegosDir => AppPaths.GetOrCreateJuegosDirectory();

    public void Dispose()
    {
        AppPaths.SetRootForTests(null);
        try
        {
            if (Directory.Exists(_tempRoot))
                Directory.Delete(_tempRoot, recursive: true);
        }
        catch
        {
            // ignore cleanup
        }
    }
}
