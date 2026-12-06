using MultiEmulator.Spectrum.Services;

namespace MultiEmulator.Spectrum.Tests;

[Collection("AppPathsSerial")]
public class JuegosDownloadCacheTests
{
    [Fact]
    public void GetOrCreateJuegosDirectory_CreatesUnderTestRoot()
    {
        using var scope = new AppPathsTestScope();
        string dir = AppPaths.GetOrCreateJuegosDirectory();
        Assert.True(Directory.Exists(dir));
        Assert.StartsWith(scope.TempRoot, dir, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(
            "Juegos",
            Path.GetFileName(dir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)),
            ignoreCase: true);
    }

    [Fact]
    public async Task DownloadAsync_ReusesExistingFileInJuegos_WithoutHttp()
    {
        using var scope = new AppPathsTestScope();
        string cached = Path.Combine(scope.JuegosDir, "Arkanoid.tap.zip");
        byte[] payload = Enumerable.Repeat((byte)0x42, 2048).ToArray();
        await File.WriteAllBytesAsync(cached, payload);

        // HttpClient que fallaría si se intentara red.
        using var http = new HttpClient(new FailAllHandler());
        var cat = new CatalogService(http);
        var entry = SpectrumComputingUrls.CreateEntry("Arkanoid", "arkanoid-cache-test", "Arkanoid");

        string path = await cat.DownloadAsync(entry, RomDownloadSource.SpectrumComputing, RomMediaFormat.Tap);
        Assert.Equal(Path.GetFullPath(cached), Path.GetFullPath(path));
        Assert.True(File.Exists(path));
    }

    [Fact]
    public void ClearLocalCache_DoesNotDeleteJuegosDownloads()
    {
        using var scope = new AppPathsTestScope();
        string game = Path.Combine(scope.JuegosDir, "ManicMiner.tzx.zip");
        File.WriteAllBytes(game, new byte[] { 1, 2, 3, 4 });
        File.WriteAllText(Path.Combine(AppPaths.Downloads, "tmp.zip"), "x");

        AppPaths.ClearLocalCache();

        Assert.True(File.Exists(game));
        Assert.False(File.Exists(Path.Combine(AppPaths.Downloads, "tmp.zip")));
    }

    private sealed class FailAllHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            throw new InvalidOperationException("No se debe re-descargar si ya está en Juegos.");
    }
}
