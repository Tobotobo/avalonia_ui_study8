// https://github.com/AvaloniaUI/Avalonia.Markup.Declarative/blob/master/src/Samples/MvuTemplate/App.cs
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Declarative;
using Avalonia.Markup.Xaml.Styling;
// using Avalonia.Themes.Fluent;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using DotNetStudy;
using System.Threading.Tasks;
using Avalonia.Browser;
using System;
using Avalonia.Themes.Fluent;

var services = new ServiceCollection();
// services.AddSingleton<SampleDataService>();

// var lifetime = new ClassicDesktopStyleApplicationLifetime { Args = args, ShutdownMode = ShutdownMode.OnLastWindowClose };

var serviceProvider = services.BuildServiceProvider();

// var dataGridTheme = new StyleInclude(new Uri("avares://Avalonia.Controls.DataGrid"))
// {
//     Source = new Uri("avares://Avalonia.Controls.DataGrid/Themes/Fluent.xaml")
// };

await AppBuilder.Configure<App>()
    .WithInterFont()
    .AfterSetup(b => b.Instance?.Styles.Add(new FluentTheme()))
.UseServiceProvider(serviceProvider)
.UseComponentControlFactory(new ControlFactory(serviceProvider))
    .StartBrowserAppAsync("out");
// .UsePlatformDetect();
// .AfterSetup(b => b.Instance?.Styles.Add(new FluentTheme()))
// .AfterSetup(b => b.Instance?.Styles.Add(dataGridTheme))
// .UseServiceProvider(serviceProvider)
// .UseComponentControlFactory(new ControlFactory(serviceProvider))
// // uncomment the line below to enable rider ht reload workaround
// //.UseRiderHotReload()
// .SetupWithLifetime(lifetime);

// lifetime.MainWindow = new Window()
//     .Title("Avalonia MVU Template")
//     .Width(800)
//     .Height(600)
//     .Content(new MainView());

// #if DEBUG
// lifetime.MainWindow.AttachDevTools();
// #endif

// lifetime.Start(args);

// This is a factory class that create controls and injects services into them
public class ControlFactory(IServiceProvider serviceProvider) : IComponentControlFactory
{
    public TControl CreateControlInstance<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TControl>()
        where TControl : Control => ActivatorUtilities.CreateInstance<TControl>(serviceProvider);
}

class App : Application
{
    public App()
    {
        Console.WriteLine("App");
    }

    public override void OnFrameworkInitializationCompleted()
    {
        Console.WriteLine("OnFrameworkInitializationCompleted");

        if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            Console.WriteLine("ISingleViewApplicationLifetime");
            singleViewPlatform.MainView = new MainView
            {
                // DataContext = new MainViewModel()
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}