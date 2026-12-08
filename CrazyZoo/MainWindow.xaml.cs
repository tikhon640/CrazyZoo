using System.Windows;
using CrazyZoo.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace CrazyZoo;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext =
            App.Services.GetRequiredService<MainViewModel>();
    }
}