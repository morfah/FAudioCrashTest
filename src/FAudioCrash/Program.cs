using Microsoft.Xna.Framework;
using Serilog;

namespace FAudioCrash;

public class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.FromLogContext()
            .WriteTo.Console(Serilog.Events.LogEventLevel.Verbose)
            .CreateLogger();

        // Piping FNA logging through Serilog
        FNALoggerEXT.LogInfo = Log.Logger.Information;
        FNALoggerEXT.LogWarn = Log.Logger.Warning;
        FNALoggerEXT.LogError = Log.Logger.Error;

        using Game1 g = new();
        g.Run();
    }
}