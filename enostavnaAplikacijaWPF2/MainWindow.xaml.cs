using System.Collections.ObjectModel;
using System.Windows;

namespace enostavnaAplikacijaWPF2
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<DnevnikZapisi> DnevnikZapisis { get; }

        public MainWindow()
        {
            InitializeComponent();

            DnevnikZapisis = new ObservableCollection<DnevnikZapisi>();
            lstDnevnik.ItemsSource = DnevnikZapisis;
        }

        private void btnDodaj_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatum.Text)
                || string.IsNullOrWhiteSpace(txtVsebina.Text)
                || string.IsNullOrWhiteSpace(txtAvtor.Text))
            {
                MessageBox.Show("Izpolnite datum, avtorja in vsebino.", "Manjkajoči podatki",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DnevnikZapisis.Add(new DnevnikZapisi
            {
                Datum = txtDatum.Text.Trim(),
                Vsebina = txtVsebina.Text.Trim(),
                Avtor = txtAvtor.Text.Trim()
            });

            txtDatum.Clear();
            txtVsebina.Clear();
            txtAvtor.Clear();
            txtDatum.Focus();
        }
    }
}
