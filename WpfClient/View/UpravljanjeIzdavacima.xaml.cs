using System.Collections.ObjectModel;
using System.Windows;
using Core.Model;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.View;

public partial class UpravljanjeIzdavacima : Window
{
    public ObservableCollection<IzdavacDTO> Izdavaci { get; set; }
    public IzdavacDTO? IzabraniIzdavac { get; set; }

    private readonly IzdavacController _izdavacController;

    public UpravljanjeIzdavacima(IzdavacController izdavacController)
    {
        InitializeComponent();
        _izdavacController = izdavacController;

        Izdavaci = new ObservableCollection<IzdavacDTO>();
        foreach (Izdavac izdavac in _izdavacController.DobaviSve()) Izdavaci.Add(new IzdavacDTO(izdavac));

        DataContext = this;
    }
}