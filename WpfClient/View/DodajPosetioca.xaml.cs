using System.Windows;
using Core.Model;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.View;

// Preuzeto sa vezbi (ValidationExample, AddVehicle)
public partial class DodajPosetioca : Window
{
    public PosetilacDTO Posetilac { get; set; }
    public StatusPosetioca[] Statusi { get; }

    private readonly PosetilacController _posetilacController;

    public DodajPosetioca(PosetilacController posetilacController)
    {
        InitializeComponent();
        _posetilacController = posetilacController;

        Statusi = Enum.GetValues<StatusPosetioca>();
        Posetilac = new PosetilacDTO { TrenutnaGodinaClanstva = DateTime.Now.Year };
        Posetilac.PropertyChanged += (s, e) => btnPotvrdi.IsEnabled = Posetilac.IsValid;

        DataContext = this;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (!Posetilac.IsValid) return;

        try
        {
            _posetilacController.Dodaj(Posetilac.ToPosetilac(), Posetilac.ToAdresa());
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
