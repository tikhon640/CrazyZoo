using System.Windows;
using CrazyZoo.EF;
using CrazyZoo.Storage;
using CrazyZoo.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CrazyZoo;

public partial class App : Application
{
    public static ServiceProvider Services { get; private set; }

    protected override void OnStartup(
        StartupEventArgs e)
    {
        var services = new ServiceCollection();

        services.AddDbContext<ZooDbContext>(
            options =>
                options.UseSqlServer(
                    @"Server=(localdb)\MSSQLLocalDB;
                      Database=CrazyZooEfDb;
                      Integrated Security=true;"));

        services.AddSingleton<IWorldStorage,
            JsonWorldStorage>();

        services.AddTransient<MainViewModel>();

        Services = services.BuildServiceProvider();

        base.OnStartup(e);
    }
}
