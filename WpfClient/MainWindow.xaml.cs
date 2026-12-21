using System.Collections.ObjectModel;
using System.Windows;
using Core.Model;
using Core.Observer;
using Core.Services;
using WpfClient.Controllers;
using WpfClient.DTO;
using System.Windows.Controls;
using System.Windows.Threading;
using System.ComponentModel;
using WpfClient.View;

namespace WpfClient;

// Preuzeto sa vezbi (MVCExample)
public partial class MainWindow : Window, IObserver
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
    private readonly DispatcherTimer _sat;
    private readonly IzdavacController _izdavacController;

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
        _izdavacController = new IzdavacController(podaci);

        Posetioci = new ObservableCollection<PosetilacDTO>();
        Autori = new ObservableCollection<AutorDTO>();
        Knjige = new ObservableCollection<KnjigaDTO>();
        Update();

        _glavniController.Subscribe(this);
        DataContext = this;
        
        _sat = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _sat.Tick += (s, e) => OsveziVreme();
        _sat.Start();
        OsveziVreme();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        OsveziNazivTaba();
    }
    
    private void OsveziVreme()
    {
        txtStatusVreme.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");
    }

    private void OsveziNazivTaba()
    {
        if (tabovi.SelectedItem is TabItem tab)
        {
            txtStatusNaziv.Text = $"Sajam knjiga - {tab.Header}";
        }
    }

    private void Tabovi_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.Source != tabovi) return;
        OsveziNazivTaba();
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
    
    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        _glavniController.Sacuvaj();
    }

    private void Sacuvaj_Click(object sender, RoutedEventArgs e)
    {
        _glavniController.Sacuvaj();
        MessageBox.Show("Podaci su sačuvani.", "Sačuvaj", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void OtvoriPosetioce_Click(object sender, RoutedEventArgs e)
    {
        tabovi.SelectedItem = tabPosetioci;
    }

    private void OtvoriKnjige_Click(object sender, RoutedEventArgs e)
    {
        tabovi.SelectedItem = tabKnjige;
    }

    private void OtvoriAutore_Click(object sender, RoutedEventArgs e)
    {
        tabovi.SelectedItem = tabAutori;
    }

    private void OtvoriIzdavace_Click(object sender, RoutedEventArgs e)
    {
        UpravljanjeIzdavacima prozor = new UpravljanjeIzdavacima(_izdavacController);
        prozor.Owner = this;
        prozor.ShowDialog();
    }

    private void Zatvori_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void About_Click(object sender, RoutedEventArgs e)
    {
        string poruka = "Sajam knjiga, verzija 1.0\n\n" +
                        "Aplikacija za referenta sajma knjiga. Omogućava rad sa posetiocima, autorima, " +
                        "knjigama, kupovinama i izdavačima.\n\n" +
                        "Autori:\n" +
                        "Filip Cvejić - student Fakulteta tehničkih nauka u Novom Sadu.\n" +
                        "Ognjen Kostadinović - student Fakulteta tehničkih nauka u Novom Sadu.";
        MessageBox.Show(poruka, "O aplikaciji", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Novi_Click(object sender, RoutedEventArgs e)
    {
        if (tabovi.SelectedItem == tabPosetioci)
        {
            DodajPosetioca prozor = new DodajPosetioca(_posetilacController);
            prozor.Owner = this;
            prozor.ShowDialog();
        }
        else if (tabovi.SelectedItem == tabAutori)
        {
            DodajAutora prozor = new DodajAutora(_autorController);
            prozor.Owner = this;
            prozor.ShowDialog();
        }
        else if (tabovi.SelectedItem == tabKnjige)
        {
            DodajKnjigu prozor = new DodajKnjigu(_knjigaController);
            prozor.Owner = this;
            prozor.ShowDialog();
        }
    }

    private void Izmeni_Click(object sender, RoutedEventArgs e)
    {
        if (tabovi.SelectedItem == tabPosetioci)
        {
            Posetilac? posetilac = IzabraniPosetilac == null ? null : _posetilacController.PronadjiPoId(IzabraniPosetilac.Id);
            if (posetilac == null)
            {
                MessageBox.Show("Izaberite posetioca u tabeli.", "Izmena", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IzmeniPosetioca prozor = new IzmeniPosetioca(_posetilacController, posetilac);
            prozor.Owner = this;
            prozor.ShowDialog();
        }
        else if (tabovi.SelectedItem == tabAutori)
        {
            Autor? autor = IzabraniAutor == null ? null : _autorController.PronadjiPoId(IzabraniAutor.Id);
            if (autor == null)
            {
                MessageBox.Show("Izaberite autora u tabeli.", "Izmena", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IzmeniAutora prozor = new IzmeniAutora(_autorController, autor);
            prozor.Owner = this;
            prozor.ShowDialog();
        }
        else if (tabovi.SelectedItem == tabKnjige)
        {
            Knjiga? knjiga = IzabranaKnjiga == null ? null : _knjigaController.PronadjiPoId(IzabranaKnjiga.Id);
            if (knjiga == null)
            {
                MessageBox.Show("Izaberite knjigu u tabeli.", "Izmena", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IzmeniKnjigu prozor = new IzmeniKnjigu(_knjigaController, knjiga);
            prozor.Owner = this;
            prozor.ShowDialog();
        }
    }

    private void Obrisi_Click(object sender, RoutedEventArgs e)
    {
        if (tabovi.SelectedItem == tabPosetioci)
        {
            if (IzabraniPosetilac == null)
            {
                MessageBox.Show("Izaberite posetioca u tabeli.", "Brisanje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult odgovor = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete posetioca {IzabraniPosetilac.Ime} {IzabraniPosetilac.Prezime}?",
                "Brisanje posetioca", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (odgovor == MessageBoxResult.Yes)
            {
                _posetilacController.Obrisi(IzabraniPosetilac.Id);
            }
        }
        else if (tabovi.SelectedItem == tabAutori)
        {
            if (IzabraniAutor == null)
            {
                MessageBox.Show("Izaberite autora u tabeli.", "Brisanje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult odgovor = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete autora {IzabraniAutor.Ime} {IzabraniAutor.Prezime}?",
                "Brisanje autora", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (odgovor == MessageBoxResult.Yes)
            {
                try
                {
                    _autorController.Obrisi(IzabraniAutor.Id);
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        else if (tabovi.SelectedItem == tabKnjige)
        {
            if (IzabranaKnjiga == null)
            {
                MessageBox.Show("Izaberite knjigu u tabeli.", "Brisanje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult odgovor = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete knjigu \"{IzabranaKnjiga.Naziv}\"?",
                "Brisanje knjige", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (odgovor == MessageBoxResult.Yes)
            {
                _knjigaController.Obrisi(IzabranaKnjiga.Id);
            }
        }
    }

    private void Pretrazi_Click(object sender, RoutedEventArgs e)
    {
    }
}