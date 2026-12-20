using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Core.Models;
using Core.Services;
using System.Text.RegularExpressions;

namespace SajamKnjigaGUI.View
{
    /// <summary>
    /// Interaction logic for AutorForm.xaml
    /// </summary>
    public partial class AutorForm : Window
    {
        private readonly AutorService _autorService;
        private readonly Autor? _autorZaIzmenu;

        // Konstruktor za DODAVANJE novog autora
        public AutorForm(AutorService autorService)
        {
            InitializeComponent();
            _autorService = autorService;
            _autorZaIzmenu = null;
            Title = "Dodavanje autora";
            KnjigeTab.Visibility = Visibility.Collapsed;
            ProveriValidnost();
        }

        // Konstruktor za IZMENU postojećeg autora
        public AutorForm(AutorService autorService, Autor autor)
        {
            InitializeComponent();
            _autorService = autorService;
            _autorZaIzmenu = autor;
            Title = "Izmena autora";
            KnjigeTab.Visibility = Visibility.Visible;

            PopuniPolja(autor);
            KnjigeDataGrid.ItemsSource = autor.Knjige;
            ProveriValidnost();
        }

        private void PopuniPolja(Autor autor)
        {
            ImeTextBox.Text = autor.Ime;
            PrezimeTextBox.Text = autor.Prezime;
            DatumRodjenjaPicker.SelectedDate = autor.DatumRodjenja.ToDateTime(TimeOnly.MinValue);
            TelefonTextBox.Text = autor.Telefon;
            EmailTextBox.Text = autor.Email;
            BrojLkTextBox.Text = autor.BrojLicneKarte;
            GodineIskustvaTextBox.Text = autor.GodineIskustva.ToString();

            if (autor.Adresa != null)
            {
                UlicaTextBox.Text = autor.Adresa.Ulica;
                BrojTextBox.Text = autor.Adresa.Broj;
                GradTextBox.Text = autor.Adresa.Grad;
                DrzavaTextBox.Text = autor.Adresa.Drzava;
            }
        }

        private void Polje_Changed(object sender, TextChangedEventArgs e)
        {
            ProveriValidnost();
        }

        private void Datum_Changed(object sender, SelectionChangedEventArgs e)
        {
            ProveriValidnost();
        }

        private void ProveriValidnost()
        {
            if (PotvrdiButton == null) return;

            bool imeValidno = !string.IsNullOrWhiteSpace(ImeTextBox.Text) &&
                              Regex.IsMatch(ImeTextBox.Text.Trim(), @"^[\p{L}\s\-\.]+$");

            bool prezimeValidno = !string.IsNullOrWhiteSpace(PrezimeTextBox.Text) &&
                                  Regex.IsMatch(PrezimeTextBox.Text.Trim(), @"^[\p{L}\s\-]+$");

            bool datumValidan = DatumRodjenjaPicker.SelectedDate.HasValue &&
                                DatumRodjenjaPicker.SelectedDate.Value.Date <= DateTime.Today;

            bool telefonValidan = !string.IsNullOrWhiteSpace(TelefonTextBox.Text) &&
                                  Regex.IsMatch(TelefonTextBox.Text.Trim(), @"^[\d\+\-\s\/]{6,}$");

            bool emailValidan = !string.IsNullOrWhiteSpace(EmailTextBox.Text) &&
                                Regex.IsMatch(EmailTextBox.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

            bool brojLkValidan = !string.IsNullOrWhiteSpace(BrojLkTextBox.Text) &&
                                 Regex.IsMatch(BrojLkTextBox.Text.Trim(), @"^\d+$");

            bool godineValidne = int.TryParse(GodineIskustvaTextBox.Text.Trim(), out int god) && god >= 0;

            bool adresaValidna =
                !string.IsNullOrWhiteSpace(UlicaTextBox.Text) &&
                !string.IsNullOrWhiteSpace(BrojTextBox.Text) &&
                !string.IsNullOrWhiteSpace(GradTextBox.Text) &&
                !string.IsNullOrWhiteSpace(DrzavaTextBox.Text);

            PotvrdiButton.IsEnabled = imeValidno && prezimeValidno && datumValidan &&
                                      telefonValidan && emailValidan && brojLkValidan &&
                                      godineValidne && adresaValidna;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            Adresa adresa = new Adresa
            {
                Ulica = UlicaTextBox.Text.Trim(),
                Broj = BrojTextBox.Text.Trim(),
                Grad = GradTextBox.Text.Trim(),
                Drzava = DrzavaTextBox.Text.Trim()
            };

            DateOnly datum = DateOnly.FromDateTime(DatumRodjenjaPicker.SelectedDate!.Value);
            int godineIskustva = int.Parse(GodineIskustvaTextBox.Text.Trim());

            if (_autorZaIzmenu == null)
            {
                Autor noviAutor = new Autor
                {
                    Ime = ImeTextBox.Text.Trim(),
                    Prezime = PrezimeTextBox.Text.Trim(),
                    DatumRodjenja = datum,
                    Telefon = TelefonTextBox.Text.Trim(),
                    Email = EmailTextBox.Text.Trim(),
                    BrojLicneKarte = BrojLkTextBox.Text.Trim(),
                    GodineIskustva = godineIskustva
                };

                _autorService.DodajAutora(noviAutor, adresa);
            }
            else
            {
                _autorZaIzmenu.Ime = ImeTextBox.Text.Trim();
                _autorZaIzmenu.Prezime = PrezimeTextBox.Text.Trim();
                _autorZaIzmenu.DatumRodjenja = datum;
                _autorZaIzmenu.Telefon = TelefonTextBox.Text.Trim();
                _autorZaIzmenu.Email = EmailTextBox.Text.Trim();
                _autorZaIzmenu.BrojLicneKarte = BrojLkTextBox.Text.Trim();
                _autorZaIzmenu.GodineIskustva = godineIskustva;

                _autorService.IzmeniAutora(_autorZaIzmenu, adresa);
            }

            DialogResult = true;
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void DodajKnjigu_Click(object sender, RoutedEventArgs e)
        {
        }

        private void UkloniKnjigu_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}