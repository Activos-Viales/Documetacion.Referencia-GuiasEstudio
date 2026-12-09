# EJ-N4.15 · Salida

Una lectura, no una corrida de la app: el repositorio público en la revisión citada, y las líneas que cita la tabla de T-N4.8.2, con su número.

## Qué se corrió

- **Fecha:** 2026-12-09, a las 10:23 (hora de Argentina).
- **Código:** https://github.com/hdcm-dev/Lab-E2E.WebBlazor, revisión `1f02f402054f8b256489e875e10879852dcfc16d`, carpeta `src/MovilidadUrbana.MAUI/`.
- **Herramientas:** sólo `git` 2.47.3 y las de la consola (`ls`, `cat -n`, `sed`, `grep`). Sin contenedores: no se compila nada.

## Resultado

| Qué | Dónde | Lo que dice |
| --- | --- | --- |
| La plataforma | `MovilidadUrbana.MAUI.csproj`, L9 y L12 | `net10.0-android` y `<UseMaui>true</UseMaui>` |
| Los paquetes | el mismo, L34 a L37 | MAUI en `$(MauiVersion)` (la pone el workload); `Microsoft.EntityFrameworkCore.Sqlite` 10.0.11 y `CommunityToolkit.Mvvm` 8.4.2 |
| El tipo que la vista espera | `Pages/LocalidadesPage.xaml`, L6 | `x:DataType="vm:LocalidadesViewModel"` |
| Los enlaces | el mismo, L14, L20, L30 y L32 | `SearchText`, `Provincias` y `Provincia`, `LoadCommand` e `IsRefreshing`, `Visible` |
| Los estados de la lista en la vista | el mismo, L62 a L64 y L69 | `IsLoading`, `IsEmpty` e `IsFilteredEmpty` |
| El comando de alta | el mismo, L84 | `AddCommand` |
| El contexto de enlace | `Pages/LocalidadesPage.xaml.cs`, L12 | `BindingContext = _vm = vm;`, con el ViewModel que llega al constructor (L9) |
| Los estados | `Presentation/ListState.cs`, L8 a L13 | `Cargando`, `ConDatos`, `Vacio`, `FiltradoSinResultados` |
| Las propiedades observables y su reacción | `Presentation/Localidades/LocalidadesViewModel.cs`, L24 a L35 y L47 a L49 | `[ObservableProperty]` sobre cuatro campos; `State` avisa también a `IsLoading`, `IsEmpty`, `IsFilteredEmpty` y `Resumen` (L31); buscar o cambiar la provincia vuelve a filtrar |
| La traducción del estado | el mismo, L37 a L41 | una propiedad por estado |
| Los comandos | el mismo, L51, L68, L71 y L74 | cuatro `[RelayCommand]` |
| Los datos | `MauiProgram.cs`, L40 y L41 | una base SQLite en la carpeta de la app (`movilidad.db`) |
| Quién crea el ViewModel y la página | el mismo, L49 y L53 | los dos con vida *transient* |

## Salida completa

Lo que imprimió cada orden, tal cual. Cada orden empieza con `$` y termina con su código de salida (`[rc=…]`). La primera línea es la hora de inicio, y la última, la de fin.

````text
2026-12-09T10:23:26-03:00
$ git --version
git version 2.47.3
[rc=0]

$ git clone -q https://github.com/hdcm-dev/Lab-E2E.WebBlazor.git
[rc=0]

$ git checkout -q 1f02f40 && git rev-parse HEAD
1f02f402054f8b256489e875e10879852dcfc16d
[rc=0]

$ ls Pages Presentation Presentation/Localidades
Pages:
EncuestaPage.xaml
EncuestaPage.xaml.cs
LocalidadEditorPage.xaml
LocalidadEditorPage.xaml.cs
LocalidadesPage.xaml
LocalidadesPage.xaml.cs

Presentation:
Abstractions
Encuestas
ListState.cs
Localidades

Presentation/Localidades:
LocalidadEditorViewModel.cs
LocalidadesViewModel.cs
LocalidadItem.cs
[rc=0]

$ cat -n MovilidadUrbana.MAUI.csproj | sed -n '9p;12p;34,37p'
     9	    <TargetFramework>net10.0-android</TargetFramework>
    12	    <UseMaui>true</UseMaui>
    34	    <PackageReference Include="Microsoft.Maui.Controls" Version="$(MauiVersion)" />
    35	    <PackageReference Include="Microsoft.Extensions.Logging.Debug" Version="10.0.11" />
    36	    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="10.0.11" />
    37	    <PackageReference Include="CommunityToolkit.Mvvm" Version="8.4.2" />
[rc=0]

$ cat -n Pages/LocalidadesPage.xaml | sed -n '6p;14p;20p;30p;32p;62,64p;69p;84p'
     6	             x:DataType="vm:LocalidadesViewModel"
    14	                <SearchBar Text="{Binding SearchText}" Placeholder="Nombre o código postal"
    20	                    <Picker ItemsSource="{Binding Provincias}" SelectedItem="{Binding Provincia}"
    30	        <RefreshView Grid.Row="2" Command="{Binding LoadCommand}" IsRefreshing="{Binding IsRefreshing}"
    32	            <CollectionView ItemsSource="{Binding Visible}" SelectionMode="None" AutomationId="lista-localidades">
    62	                            <ActivityIndicator IsRunning="{Binding IsLoading}" IsVisible="{Binding IsLoading}"
    63	                                               Color="{StaticResource Marca}" VerticalOptions="Start" />
    64	                            <VerticalStackLayout IsVisible="{Binding IsEmpty}" Spacing="12" AutomationId="estado-vacio">
    69	                            <VerticalStackLayout IsVisible="{Binding IsFilteredEmpty}" Spacing="12" AutomationId="estado-sin-resultados">
    84	                Command="{Binding AddCommand}" AutomationId="agregar"
[rc=0]

$ cat -n Pages/LocalidadesPage.xaml.cs | sed -n '9,13p'
     9	    public LocalidadesPage(LocalidadesViewModel vm)
    10	    {
    11	        InitializeComponent();
    12	        BindingContext = _vm = vm;
    13	    }
[rc=0]

$ grep -n -A5 'enum ListState' Presentation/ListState.cs
8:public enum ListState
9-{
10-    Cargando,
11-    ConDatos,
12-    Vacio,
13-    FiltradoSinResultados
[rc=0]

$ cat -n Presentation/Localidades/LocalidadesViewModel.cs | sed -n '24,41p;47,49p'
    24	    [ObservableProperty]
    25	    private string _searchText = string.Empty;
    26	
    27	    [ObservableProperty]
    28	    private string _provincia = AllProvincias;
    29	
    30	    [ObservableProperty]
    31	    [NotifyPropertyChangedFor(nameof(IsLoading), nameof(IsEmpty), nameof(IsFilteredEmpty), nameof(Resumen))]
    32	    private ListState _state = ListState.Cargando;
    33	
    34	    [ObservableProperty]
    35	    private bool _isRefreshing;
    36	
    37	    public bool IsLoading => State == ListState.Cargando;
    38	
    39	    public bool IsEmpty => State == ListState.Vacio;
    40	
    41	    public bool IsFilteredEmpty => State == ListState.FiltradoSinResultados;
    47	    partial void OnSearchTextChanged(string value) => ApplyFilter();
    48	
    49	    partial void OnProvinciaChanged(string value) => ApplyFilter();
[rc=0]

$ grep -n 'RelayCommand' Presentation/Localidades/LocalidadesViewModel.cs
51:    [RelayCommand]
68:    [RelayCommand]
71:    [RelayCommand]
74:    [RelayCommand]
[rc=0]

$ cat -n MauiProgram.cs | sed -n '40,41p;49p;53p'
    40	        var archivo = Path.Combine(FileSystem.AppDataDirectory, "movilidad.db");
    41	        builder.Services.AddInfrastructure($"Data Source={archivo};Default Timeout=30");
    49	        builder.Services.AddTransient(sp => sp.GetRequiredService<DeviceSession>().Create<LocalidadesViewModel>());
    53	        builder.Services.AddTransient<LocalidadesPage>();
[rc=0]

2026-12-09T10:23:27-03:00
````
