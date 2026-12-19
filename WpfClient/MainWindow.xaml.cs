using System.Collections.ObjectModel;
using System.Windows;
using Core.Model;
using Core.Services;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient;

// Preuzeto sa vezbi (MVCExample)
public partial class MainWindow : Window
{
    public ObservableCollection<PosetilacDTO> Posetioci { get; set; }
    public PosetilacDTO? IzabraniPosetilac { get; set; }
    public ObservableCollection<AutorDTO> Autori { get; set; }
    public AutorDTO? IzabraniAutor { get; set; }
    public ObservableCollection<KnjigaDTO> Knjige { get; set; }
    public KnjigaDTO? IzabranaKnjiga { get; set; }

    private readonly AutorController _autorController;
    private readonly KnjigaController _knjigaController;
    private readonly GlavniController _glavniController;
    private readonly PosetilacController _posetilacController;

    public MainWindow()
    {
        InitializeComponent();

        Width = SystemParameters.PrimaryScreenWidth * 3 / 4;
        Height = SystemParameters.PrimaryScreenHeight * 3 / 4;

        PodaciSajma podaci = new PodaciSajma();
        _posetilacController = new PosetilacController(podaci);
        _glavniController = new GlavniController(podaci);
        _autorController = new AutorController(podaci);
        _knjigaController = new KnjigaController(podaci);

        Autori = new ObservableCollection<AutorDTO>();
        Knjige = new ObservableCollection<KnjigaDTO>();
        Update();

        DataContext = this;
    }

    public void Update()
    {
        Posetioci.Clear();
        foreach (Posetilac posetilac in _posetilacController.DobaviSve()) Posetioci.Add(new PosetilacDTO(posetilac));

        Autori.Clear();
        foreach (Autor autor in _autorController.DobaviSve()) Autori.Add(new AutorDTO(autor));

        Knjige.Clear();
        foreach (Knjiga knjiga in _knjigaController.DobaviSve()) Knjige.Add(new KnjigaDTO(knjiga));
    }

    private void Novi_Click(object sender, RoutedEventArgs e)
    {
    }

    private void Izmeni_Click(object sender, RoutedEventArgs e)
    {
    }

    private void Obrisi_Click(object sender, RoutedEventArgs e)
    {
    }

    private void Pretrazi_Click(object sender, RoutedEventArgs e)
    {
    }
}