using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using CrazyZoo.Commands;
using CrazyZoo.Core.Events;
using CrazyZoo.Core.Interfaces;
using CrazyZoo.Core.Models;
using CrazyZoo.Core.Repositories;
using CrazyZoo.Services;
using System.Diagnostics;
using CrazyZoo.Core.DTOs;
using CrazyZoo.Storage;
using System.IO;

namespace CrazyZoo.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly MonkeyRepository monkeyRepository = new();
    private readonly PenguinRepository penguinRepository = new();
    private readonly LionRepository lionRepository = new();
    private readonly TigerRepository tigerRepository = new();
    private readonly BearRepository bearRepository = new();
    private readonly WolfRepository wolfRepository = new();
    private readonly FoxRepository foxRepository = new();
    private readonly IWorldStorage storage;
    private readonly DatabaseWorldStorage databaseStorage =
    new();

    public ObservableCollection<Animal> Animals { get; } = new();

    public ObservableCollection<Animal> FilteredAnimals { get; } = new();

    public ObservableCollection<string> Log { get; } = new();

    public ObservableCollection<string> Statistics { get; } = new();
    public ObservableCollection<CalculationResult> Results { get; } = new();

    private readonly CalculationRunner calculationRunner = new();

    private CancellationTokenSource? cancellationTokenSource;

    private int workload = 10000000;

    public int Workload
    {
        get => workload;
        set
        {
            workload = value;
            OnPropertyChanged(nameof(Workload));
        }
    }

    private string executionTime = "";

    public string ExecutionTime
    {
        get => executionTime;
        set
        {
            executionTime = value;
            OnPropertyChanged(nameof(ExecutionTime));
        }
    }

    private Animal? selectedAnimal;

    public Animal? SelectedAnimal
    {
        get => selectedAnimal;
        set
        {
            selectedAnimal = value;
            OnPropertyChanged(nameof(SelectedAnimal));
        }
    }

    private string searchText = "";

    public string SearchText
    {
        get => searchText;
        set
        {
            searchText = value;
            OnPropertyChanged(nameof(SearchText));
            ApplyFilter();
        }
    }

    public ICommand AddMonkeyCommand { get; }
    public ICommand AddPenguinCommand { get; }
    public ICommand AddLionCommand { get; }
    public ICommand AddTigerCommand { get; }
    public ICommand AddBearCommand { get; }
    public ICommand AddWolfCommand { get; }
    public ICommand AddFoxCommand { get; }

    public ICommand RemoveAnimalCommand { get; }
    public ICommand NormalActionCommand { get; }
    public ICommand CrazyActionCommand { get; }
    public ICommand SpecialActionCommand { get; }
    public ICommand RunSequentialCommand { get; }
    public ICommand RunParallelCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand SaveWorldCommand { get; }
    public ICommand LoadWorldCommand { get; }
    public ICommand SaveXmlCommand { get; }
    public ICommand LoadXmlCommand { get; }
    public ICommand SaveDbCommand { get; }
    public ICommand LoadDbCommand { get; }

    public MainViewModel(IWorldStorage storage)
    {
        this.storage = storage;
        Subscribe(monkeyRepository);
        Subscribe(penguinRepository);
        Subscribe(lionRepository);
        Subscribe(tigerRepository);
        Subscribe(bearRepository);
        Subscribe(wolfRepository);
        Subscribe(foxRepository);

        AddMonkeyCommand = new RelayCommand(AddMonkey);
        AddPenguinCommand = new RelayCommand(AddPenguin);
        AddLionCommand = new RelayCommand(AddLion);
        AddTigerCommand = new RelayCommand(AddTiger);
        AddBearCommand = new RelayCommand(AddBear);
        AddWolfCommand = new RelayCommand(AddWolf);
        AddFoxCommand = new RelayCommand(AddFox);

        RemoveAnimalCommand = new RelayCommand(RemoveAnimal);
        NormalActionCommand = new RelayCommand(NormalAction);
        CrazyActionCommand = new RelayCommand(CrazyAction);
        SpecialActionCommand = new RelayCommand(SpecialAction);
        RunSequentialCommand =
    new RelayCommand(async () => await RunSequential());

        RunParallelCommand =
            new RelayCommand(async () => await RunParallel());

        CancelCommand =
            new RelayCommand(CancelCalculations);
        SaveWorldCommand =
    new RelayCommand(async () => await SaveWorld());

        LoadWorldCommand =
            new RelayCommand(async () => await LoadWorld());
        SaveXmlCommand =
            new RelayCommand(async () => await SaveXml());

        LoadXmlCommand =
            new RelayCommand(async () => await LoadXml());
        SaveDbCommand =
            new RelayCommand(async () => await SaveDatabase());

        LoadDbCommand =
            new RelayCommand(async () => await LoadDatabase());
        _ = databaseStorage.InitializeAsync();
    }

    private void Subscribe<T>(AnimalRepositoryBase<T> repository)
        where T : Animal
    {
        repository.AnimalAdded += AnimalAdded;
        repository.AnimalRemoved += AnimalRemoved;
        repository.CrazyActionPerformed += CrazyActionPerformed;
        repository.ReactionGenerated += ReactionGenerated;
    }

    private void AnimalAdded(object? sender, AnimalEventArgs e)
    {
        Log.Add($"{e.SourceAnimal.Name} added");
    }

    private void AnimalRemoved(object? sender, AnimalEventArgs e)
    {
        Log.Add($"{e.SourceAnimal.Name} removed");
    }

    private void CrazyActionPerformed(object? sender, AnimalEventArgs e)
    {
        Log.Add($"{e.SourceAnimal.Name} performed crazy action");
    }

    private void ReactionGenerated(object? sender, AnimalReactionEventArgs e)
    {
        Log.Add(e.Message);
    }

    private void AddMonkey()
    {
        var animal = new Monkey("Monkey");

        monkeyRepository.AddAnimal(animal);

        Animals.Add(animal);

        RefreshCollections();
    }

    private void AddPenguin()
    {
        var animal = new Penguin("Penguin");

        penguinRepository.AddAnimal(animal);

        Animals.Add(animal);

        RefreshCollections();
    }

    private void AddLion()
    {
        var animal = new Lion("Lion");

        lionRepository.AddAnimal(animal);

        Animals.Add(animal);

        RefreshCollections();
    }

    private void AddTiger()
    {
        var animal = new Tiger("Tiger");

        tigerRepository.AddAnimal(animal);

        Animals.Add(animal);

        RefreshCollections(); }
        
        private void AddBear()
    {
        var animal = new Bear("Bear");

        bearRepository.AddAnimal(animal);

        Animals.Add(animal);

        RefreshCollections();
    }

    private void AddWolf()
    {
        var animal = new Wolf("Wolf");

        wolfRepository.AddAnimal(animal);

        Animals.Add(animal);

        RefreshCollections();
    }

    private void AddFox()
    {
        var animal = new Fox("Fox");

        foxRepository.AddAnimal(animal);

        Animals.Add(animal);

        RefreshCollections();
    }
    
    private void RemoveAnimal()
    {
        if (SelectedAnimal == null)
            return;

        switch (SelectedAnimal)
        {
            case Monkey monkey:
                monkeyRepository.RemoveAnimal(monkey);
                break;

            case Penguin penguin:
                penguinRepository.RemoveAnimal(penguin);
                break;

            case Lion lion:
                lionRepository.RemoveAnimal(lion);
                break;

            case Tiger tiger:
                tigerRepository.RemoveAnimal(tiger);
                break;
            case Bear bear:
                bearRepository.RemoveAnimal(bear);
                break;

            case Wolf wolf:
                wolfRepository.RemoveAnimal(wolf);
                break;

            case Fox fox:
                foxRepository.RemoveAnimal(fox);
                break;
        }

        Animals.Remove(SelectedAnimal);

        SelectedAnimal = null;

        RefreshCollections();
    }

    private void NormalAction()
    {
        if (SelectedAnimal == null)
            return;

        Log.Add(SelectedAnimal.NormalAction());

        OnPropertyChanged(nameof(SelectedAnimal));
    }

    private void CrazyAction()
    {
        if (SelectedAnimal == null)
            return;

        switch (SelectedAnimal)
        {
            case Monkey monkey:
                monkeyRepository.PerformCrazyAction(monkey);
                break;

            case Penguin penguin:
                penguinRepository.PerformCrazyAction(penguin);
                break;

            case Lion lion:
                lionRepository.PerformCrazyAction(lion);
                break;

            case Tiger tiger:
                tigerRepository.PerformCrazyAction(tiger);
                break;
            case Bear bear:
                bearRepository.PerformCrazyAction(bear);
                break;

            case Wolf wolf:
                wolfRepository.PerformCrazyAction(wolf);
                break;

            case Fox fox:
                foxRepository.PerformCrazyAction(fox);
                break;
        }

        OnPropertyChanged(nameof(SelectedAnimal));
    }

    private void SpecialAction()
    {
        if (SelectedAnimal == null)
            return;

        if (SelectedAnimal is IFly flyer)
        {
            Log.Add(flyer.Fly());
        }
        else if (SelectedAnimal is IClimb climber)
        {
            Log.Add(climber.Climb());
        }
        else if (SelectedAnimal is ISwimmable swimmer)
        {
            Log.Add(swimmer.Swim());
        }

        OnPropertyChanged(nameof(SelectedAnimal));
    }

    private void RefreshCollections()
    {
        ApplyFilter();
        UpdateStatistics();
    }

    private void ApplyFilter()
    {
        FilteredAnimals.Clear();

        var filtered = Animals
            .Where(a => a.Name.Contains(
                SearchText,
                StringComparison.OrdinalIgnoreCase))
            .OrderBy(a => a.Name);

        foreach (var animal in filtered)
        {
            FilteredAnimals.Add(animal);
        }
    }

    private void UpdateStatistics()
    {
        Statistics.Clear();

        var groups = Animals
            .GroupBy(a => a.GetType().Name)
            .OrderBy(g => g.Key);

        foreach (var group in groups)
        {
            Statistics.Add($"{group.Key}: {group.Count()}");
        }
    }
    private async Task SaveXml()
    {
        IWorldStorage storage =
            new XmlWorldStorage();

        var world = new WorldDto();

        foreach (var animal in Animals)
        {
            world.Animals.Add(
                new AnimalDto
                {
                    Id = Guid.NewGuid(),
                    Type = animal.GetType().Name,
                    Name = animal.Name,
                    Energy = animal.Energy
                });
        }

        await storage.SaveAsync(
            world,
            "zoo.xml");

        Log.Add("World saved to zoo.xml");
    }

    private async Task LoadXml()
    {
        IWorldStorage storage =
            new XmlWorldStorage();

        if (!File.Exists("zoo.xml"))
        {
            Log.Add("zoo.xml not found");
            return;
        }

        var world =
            await storage.LoadAsync("zoo.xml");

        Animals.Clear();

        foreach (var dto in world.Animals)
        {
            Animal animal = dto.Type switch
            {
                "Monkey" => new Monkey(dto.Name),
                "Penguin" => new Penguin(dto.Name),
                "Lion" => new Lion(dto.Name),
                "Tiger" => new Tiger(dto.Name),
                "Bear" => new Bear(dto.Name),
                "Wolf" => new Wolf(dto.Name),
                "Fox" => new Fox(dto.Name),
                _ => null!
            };

            animal.Energy = dto.Energy;

            Animals.Add(animal);
        }

        RefreshCollections();

        Log.Add("World loaded from zoo.xml");
    }
    private async Task SaveDatabase()
    {
        var world = new WorldDto();

        foreach (var animal in Animals)
        {
            world.Animals.Add(
                new AnimalDto
                {
                    Id = Guid.NewGuid(),
                    Type = animal.GetType().Name,
                    Name = animal.Name,
                    Energy = animal.Energy
                });
        }

        await databaseStorage.SaveAsync(world);

        Log.Add("World saved to database");
    }

    private async Task LoadDatabase()
    {
        var world =
            await databaseStorage.LoadAsync();

        Animals.Clear();

        foreach (var dto in world.Animals)
        {
            Animal animal = dto.Type switch
            {
                "Monkey" => new Monkey(dto.Name),
                "Penguin" => new Penguin(dto.Name),
                "Lion" => new Lion(dto.Name),
                "Tiger" => new Tiger(dto.Name),
                "Bear" => new Bear(dto.Name),
                "Wolf" => new Wolf(dto.Name),
                "Fox" => new Fox(dto.Name),
                _ => null!
            };

            animal.Energy = dto.Energy;

            Animals.Add(animal);
        }

        RefreshCollections();

        Log.Add("World loaded from database");
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private async Task SaveWorld()
    {
        var world = new WorldDto();

        foreach (var animal in Animals)
        {
            world.Animals.Add(
            new AnimalDto
            {
                Id = Guid.NewGuid(),
                Type = animal.GetType().Name,
                Name = animal.Name,
                Energy = animal.Energy
            });
        }

        await storage.SaveAsync(
        world,
        "zoo.json");

        Log.Add("World saved to zoo.json");
    }

    private async Task LoadWorld()
    {
        if (!File.Exists("zoo.json"))
        {
            Log.Add("zoo.json not found");
            return;
        }

        var world =
        await storage.LoadAsync("zoo.json");

        Animals.Clear();

        foreach (var dto in world.Animals)
        {
            Animal animal = dto.Type switch
            {
                "Monkey" => new Monkey(dto.Name),
                "Penguin" => new Penguin(dto.Name),
                "Lion" => new Lion(dto.Name),
                "Tiger" => new Tiger(dto.Name),
                "Bear" => new Bear(dto.Name),
                "Wolf" => new Wolf(dto.Name),
                "Fox" => new Fox(dto.Name),
                _ => null!
            };

            animal.Energy = dto.Energy;

            Animals.Add(animal);
        }

        RefreshCollections();

        Log.Add("World loaded from zoo.json");
    }
    private async Task RunSequential()
    {
        

        Results.Clear();

        cancellationTokenSource = new CancellationTokenSource();

        var stopwatch = Stopwatch.StartNew();

        var animals = Animals.Take(3);

        var results = await calculationRunner.RunSequential(
            animals,
            Workload,
            cancellationTokenSource.Token);

        foreach (var result in results)
        {
            Results.Add(result);
        }
        

        stopwatch.Stop();

        ExecutionTime =
            $"Sequential: {stopwatch.Elapsed.TotalSeconds:F2} sec";
    }

    private async Task RunParallel()
    {
        

        Results.Clear();

        cancellationTokenSource = new CancellationTokenSource();

        var stopwatch = Stopwatch.StartNew();

        var animals = Animals.Take(3);

        var results = await calculationRunner.RunParallel(
            animals,
            Workload,
            cancellationTokenSource.Token);

        

        foreach (var result in results)
        {
            Results.Add(result);
        }
        

        stopwatch.Stop();

        ExecutionTime =
            $"Parallel: {stopwatch.Elapsed.TotalSeconds:F2} sec";
    }

    private void CancelCalculations()
    {
        cancellationTokenSource?.Cancel();
    }

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
   
}