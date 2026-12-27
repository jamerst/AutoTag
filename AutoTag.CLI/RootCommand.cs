using System.Text.Json;
using AutoTag.CLI.Settings;
using AutoTag.Core.Config;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Spectre.Console.Json;

namespace AutoTag.CLI;

public class RootCommand(IAnsiConsole console) : AsyncCommand<RootCommandSettings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, RootCommandSettings cmdSettings,
        CancellationToken cancellationToken)
    {
        if (cmdSettings.PrintVersion)
        {
            console.WriteLine(CLIInterface.GetVersion());
            return 0;
        }

        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { DisableDefaults = true });
        builder.Services.AddCoreServices(ThisAssembly.Constants.TMDBApiKey);
        builder.Services.AddSingleton(console);
        builder.Services.AddScoped<IUserInterface, CLIInterface>();

        using var host = builder.Build();

        var configService = host.Services.GetRequiredService<IAutoTagConfigService>();
        var config = await configService.LoadOrGenerateConfigAsync(cmdSettings.ConfigPath);

        if (config is null)
        {
            return 1;
        }

        cmdSettings.UpdateConfig(config);

        if (cmdSettings.SetDefault)
        {
            await configService.SaveToDiskAsync();
        }

        if (cmdSettings.PrintConfig)
        {
            var jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            jsonOptions.Converters.Add(new IgnoredFileJsonConverter());
            console.Write(new JsonText(JsonSerializer.Serialize(config, jsonOptions)));
            return 0;
        }

        var ui = (CLIInterface)host.Services.GetRequiredService<IUserInterface>();
        return await ui.RunAsync(cmdSettings.Paths);
    }
}