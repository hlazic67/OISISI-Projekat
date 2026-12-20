using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Core.Models;
using Core.Services;

namespace SajamKnjigaGUI.View
{
    public partial class KnjigaForm : Window
    {
        private readonly KnjigaService _knjigaService;
        private readonly Knjiga? _knjigaZaIzmenu;

        // Konstruktor za dodavanje
        public KnjigaForm(KnjigaService knjigaService, List<Izdavac> izdavaci)
        {
            InitializeComponent();

            _knjigaService = knjigaService;
            _knjigaZaIzmenu = null;

            Title = "Dodavanje knjige";
            IzdavacComboBox.ItemsSource = izdavaci;
            AutoriTab.Visibility = Visibility.Collapsed;

            ProveriValidnost();
        }

        // Konstruktor za izmenu
        public KnjigaForm(KnjigaService knjigaService,
                          List<Izdavac> izdavaci,
                          Knjiga knjiga)
        {
            InitializeComponent();

            _knjigaService = knjigaService;
            _knjigaZaIzmenu = knjiga;

            Title = "Izmena knjige";
            IzdavacComboBox.ItemsSource = izdavaci;
            AutoriTab.Visibility = Visibility.Visible;

            PopuniPolja(knjiga);
            AutoriDataGrid.ItemsSource = knjiga.Autori;

            ISBNTextBox.IsReadOnly = true;

            ProveriValidnost();
        }

        private void PopuniPolja(Knjiga knjiga)
        {
            ISBNTextBox.Text = knjiga.ISBN;
            NazivTextBox.Text = knjiga.Naziv;
            ZanrTextBox.Text = knjiga.Zanr;
            GodinaTextBox.Text = knjiga.GodinaIzdanja.ToString();
            CenaTextBox.Text = knjiga.Cena.ToString(CultureInfo.CurrentCulture);
            BrojStranaTextBox.Text = knjiga.BrojStrana.ToString();

            IzdavacComboBox.SelectedValue = knjiga.IzdavacSifra;
        }

        private void Polje_Changed(object sender, TextChangedEventArgs e)
        {
            ProveriValidnost();
        }

        private void Izdavac_Changed(object sender, SelectionChangedEventArgs e)
        {
            ProveriValidnost();
        }

        private void ProveriValidnost()
        {
            if (PotvrdiButton == null) return;

            bool osnovnaPolja =
                !string.IsNullOrWhiteSpace(ISBNTextBox.Text) &&
                !string.IsNullOrWhiteSpace(NazivTextBox.Text) &&
                !string.IsNullOrWhiteSpace(ZanrTextBox.Text) &&
                int.TryParse(GodinaTextBox.Text, out int godina) && godina > 0 &&
                double.TryParse(CenaTextBox.Text, NumberStyles.Number,
                    CultureInfo.CurrentCulture, out double cena) && cena >= 0 &&
                int.TryParse(BrojStranaTextBox.Text, out int brojStrana) && brojStrana > 0;

            bool izdavacIzabran = IzdavacComboBox.SelectedItem != null;

            PotvrdiButton.IsEnabled = osnovnaPolja && izdavacIzabran;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            Knjiga knjiga = new Knjiga
            {
                ISBN = ISBNTextBox.Text.Trim(),
                Naziv = NazivTextBox.Text.Trim(),
                Zanr = ZanrTextBox.Text.Trim(),
                GodinaIzdanja = int.Parse(GodinaTextBox.Text.Trim()),
                Cena = double.Parse(CenaTextBox.Text.Trim(),
                    NumberStyles.Number, CultureInfo.CurrentCulture),
                BrojStrana = int.Parse(BrojStranaTextBox.Text.Trim()),
                IzdavacSifra = (int)IzdavacComboBox.SelectedValue
            };

            bool uspesno;
            string poruka;

            if (_knjigaZaIzmenu == null)
            {
                uspesno = _knjigaService.DodajKnjigu(knjiga, out poruka);
            }
            else
            {
                knjiga.Autori = _knjigaZaIzmenu.Autori;
                knjiga.PosetiociKojiSuKupili = _knjigaZaIzmenu.PosetiociKojiSuKupili;
                knjiga.PosetiociNaListiZelja = _knjigaZaIzmenu.PosetiociNaListiZelja;

                uspesno = _knjigaService.IzmeniKnjigu(knjiga, out poruka);
            }

            if (!uspesno)
            {
                MessageBox.Show(poruka, "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show(poruka, "Uspešno",
                MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
        private void DodajAutora_Click(object sender, RoutedEventArgs e)
        {
        }

        private void UkloniAutora_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}
