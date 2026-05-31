using InformationSystem.Services;

namespace InformationSystem;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Contains("--generate-templates", StringComparer.OrdinalIgnoreCase))
        {
            ExcelTemplateBuilder.EnsureTemplatesExist();
            Console.WriteLine($"Templates created in: {ExcelTemplateBuilder.TemplatesDirectory}");
            return;
        }

        ApplicationConfiguration.Initialize();
        try
        {
            ExcelTemplateBuilder.EnsureTemplatesExist();
        }
        catch
        {
            // Templates are recreated when opening Report generator if needed.
        }

        Application.Run(new Forms.LoginForm());
    }
}
