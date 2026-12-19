using System.Windows;
using Core.Model;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.View;

// Preuzeto sa vezbi (ValidationExample, AddVehicle)
public partial class DodajKnjigu : Window
{
    public KnjigaDTO Knjiga { get; set; }
    public List<Autor> Autori { get; }
    public List<Izdavac> Izdavaci { get; }

    private readonly KnjigaController _knjigaController;

    public DodajKnjigu(KnjigaController knjigaController)
    {
        InitializeComponent();
        _knjigaController = knjigaController;

        Autori = _knjigaController.DobaviAutore();
        Izdavaci = _knjigaController.DobaviIzdavace();
        Knjiga = new KnjigaDTO { GodinaIzdanja = DateTime.Now.Year };
        Knjiga.PropertyChanged += (s, e) => btnPotvrdi.IsEnabled = Knjiga.IsValid;

        DataContext = this;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (!Knjiga.IsValid || Knjiga.AutorId == null) return;

        try
        {
            _knjigaController.Dodaj(Knjiga.ToKnjiga(), Knjiga.AutorId.Value);
            Close();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Odustani_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
