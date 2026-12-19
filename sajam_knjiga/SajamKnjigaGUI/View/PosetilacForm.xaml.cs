using System.Collections.ObjectModel;
using Core.DAO;
using SajamKnjigaGUI.DTO;
using System;
using System.Windows;
using System.Windows.Controls;
using Core.Models;
using Core.Services;

namespace SajamKnjigaGUI.View
{
    public partial class PosetilacForm : Window
    {
        private readonly PosetilacService _posetilacService;
        private readonly Posetilac? _posetilacZaIzmenu;

        private readonly KupovinaDAO _kupovinaDAO;
        private readonly KnjigaDAO _knjigaDAO;
        private readonly KupovinaService _kupovinaService;

        public ObservableCollection<KupovinaDTO> KupljeneKnjige { get; set; }
        public ObservableCollection<ListaZeljaDTO> KnjigeNaListiZelja { get; set; }


        // Konstruktor za dodavanje
        public PosetilacForm(
            PosetilacService posetilacService,
            KupovinaDAO kupovinaDAO,
            KnjigaDAO knjigaDAO,
            KupovinaService kupovinaService)
        {
            InitializeComponent();

            _posetilacService = posetilacService;
            _kupovinaDAO = kupovinaDAO;
            _knjigaDAO = knjigaDAO;
            _kupovinaService = kupovinaService;

            KupljeneKnjige = new ObservableCollection<KupovinaDTO>();
            KnjigeNaListiZelja = new ObservableCollection<ListaZeljaDTO>();

            DataContext = this;

            Title = "Dodavanje posetioca";
            ProveriValidnost();
        }

        // Konstruktor za izmenu
        public PosetilacForm(
            PosetilacService posetilacService,
            Posetilac posetilac,
            KupovinaDAO kupovinaDAO,
            KnjigaDAO knjigaDAO,
            KupovinaService kupovinaService)
        {
            InitializeComponent();

            _posetilacService = posetilacService;
            _posetilacZaIzmenu = posetilac;
            _kupovinaDAO = kupovinaDAO;
            _knjigaDAO = knjigaDAO;
            _kupovinaService = kupovinaService;

            KupljeneKnjige = new ObservableCollection<KupovinaDTO>();
            KnjigeNaListiZelja = new ObservableCollection<ListaZeljaDTO>();

            DataContext = this;

            Title = "Izmena posetioca";

            PopuniPolja();
            BrojClanskeKarteTextBox.IsReadOnly = true;

            UcitajKupljeneKnjige();
            UcitajListuZelja();

            ProveriValidnost();
        }

        private void PopuniPolja()
        {
            BrojClanskeKarteTextBox.Text =
                _posetilacZaIzmenu.BrojClanskeKarte;

            ImeTextBox.Text = _posetilacZaIzmenu.Ime;
            PrezimeTextBox.Text = _posetilacZaIzmenu.Prezime;

            DatumRodjenjaPicker.SelectedDate =
                _posetilacZaIzmenu.DatumRodjenja.ToDateTime(
                    TimeOnly.MinValue);

            TelefonTextBox.Text =
                _posetilacZaIzmenu.KontaktTelefon;

            EmailTextBox.Text =
                _posetilacZaIzmenu.EMail;

            StatusComboBox.SelectedIndex =
                _posetilacZaIzmenu.Status == TStatus.R ? 0 : 1;

            if (_posetilacZaIzmenu.Adresa != null)
            {
                AdresaTextBox.Text =
                    $"{_posetilacZaIzmenu.Adresa.Ulica} " +
                    $"{_posetilacZaIzmenu.Adresa.Broj}, " +
                    $"{_posetilacZaIzmenu.Adresa.Grad}, " +
                    $"{_posetilacZaIzmenu.Adresa.Drzava}";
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

        private void Status_Changed(object sender, SelectionChangedEventArgs e)
        {
            ProveriValidnost();
        }

        private void UcitajKupljeneKnjige()
        {
            KupljeneKnjige.Clear();

            if (_posetilacZaIzmenu == null)
                return;

            List<Kupovina> kupovine =
                _kupovinaDAO.GetKupovinePosetioca(
                    _posetilacZaIzmenu.BrojClanskeKarte);

            foreach (Kupovina kupovina in kupovine)
            {
                Knjiga? knjiga = _knjigaDAO.GetKnjigaByIsbn(
                    kupovina.KnjigaISBN);

                if (knjiga != null)
                {
                    KupljeneKnjige.Add(
                        new KupovinaDTO(kupovina, knjiga));
                }
            }

            double prosecnaOcena = KupljeneKnjige.Where(k => k.Ocena > 0).Select(k => k.Ocena).DefaultIfEmpty(0).Average();
            double potroseno = KupljeneKnjige.Sum(k => k.Cena);

            ProsecnaOcenaTextBlock.Text = prosecnaOcena == 0
                ? "0.00"
                : prosecnaOcena.ToString("F2");

            PotrosenoTextBlock.Text = potroseno.ToString("F2") + " RSD";
        }

        private void UcitajListuZelja()
        {
            KnjigeNaListiZelja.Clear();

            if (_posetilacZaIzmenu == null)
                return;

            foreach (Knjiga knjiga in _posetilacZaIzmenu.ListaZelja)
            {
                Knjiga? punaKnjiga = _knjigaDAO.GetKnjigaByIsbn(knjiga.ISBN);

                if (punaKnjiga != null)
                {
                    KnjigeNaListiZelja.Add(
                        new ListaZeljaDTO(punaKnjiga));
                }
            }
        }

        private void ProveriValidnost()
        {
            if (PotvrdiButton == null)
                return;

            bool osnovnaPolja =
                !string.IsNullOrWhiteSpace(ImeTextBox.Text) &&
                !string.IsNullOrWhiteSpace(PrezimeTextBox.Text) &&
                DatumRodjenjaPicker.SelectedDate.HasValue &&
                !string.IsNullOrWhiteSpace(TelefonTextBox.Text) &&
                !string.IsNullOrWhiteSpace(EmailTextBox.Text) &&
                StatusComboBox.SelectedItem != null &&
                !string.IsNullOrWhiteSpace(AdresaTextBox.Text) &&
                !string.IsNullOrWhiteSpace(BrojClanskeKarteTextBox.Text);

            PotvrdiButton.IsEnabled = osnovnaPolja;
        }

        private bool ParsirajAdresu(string tekst, out Adresa adresa)
        {
            adresa = new Adresa();

            string[] delovi = tekst.Split(',');

            if (delovi.Length != 3)
                return false;

            string ulicaIBroj = delovi[0].Trim();
            string grad = delovi[1].Trim();
            string drzava = delovi[2].Trim();

            int poslednjiRazmak = ulicaIBroj.LastIndexOf(' ');

            if (poslednjiRazmak <= 0 ||
                string.IsNullOrWhiteSpace(grad) ||
                string.IsNullOrWhiteSpace(drzava))
                return false;

            adresa = new Adresa
            {
                Ulica = ulicaIBroj.Substring(0, poslednjiRazmak).Trim(),
                Broj = ulicaIBroj.Substring(poslednjiRazmak + 1).Trim(),
                Grad = grad,
                Drzava = drzava
            };

            return true;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!ParsirajAdresu(AdresaTextBox.Text.Trim(), out Adresa adresa))
            {
                MessageBox.Show(
                    "Unesi adresu u formatu: ulica i broj, grad, država.",
                    "Neispravna adresa",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            DateOnly datum = DateOnly.FromDateTime(
                DatumRodjenjaPicker.SelectedDate.Value);

            ComboBoxItem izabraniStatus =
                (ComboBoxItem)StatusComboBox.SelectedItem;

            TStatus status = (TStatus)Enum.Parse(
                typeof(TStatus),
                izabraniStatus.Tag.ToString());

            Posetilac posetilac = new Posetilac
            {
                BrojClanskeKarte = BrojClanskeKarteTextBox.Text.Trim(),
                Ime = ImeTextBox.Text.Trim(),
                Prezime = PrezimeTextBox.Text.Trim(),
                DatumRodjenja = datum,
                KontaktTelefon = TelefonTextBox.Text.Trim(),
                EMail = EmailTextBox.Text.Trim(),
                Status = status,
                Adresa = adresa,

                // Kod izmene zadržavamo postojeću godinu članstva.
                TrenutnaGodinaClanstva =
                    _posetilacZaIzmenu == null
                        ? DateTime.Now.Year
                        : _posetilacZaIzmenu.TrenutnaGodinaClanstva,

                AdresaId =
                    _posetilacZaIzmenu == null
                        ? 0
                        : _posetilacZaIzmenu.AdresaId,

                ProsecnaOcenaRecenzija =
                    _posetilacZaIzmenu == null
                        ? 0
                        : _posetilacZaIzmenu.ProsecnaOcenaRecenzija
            };

            string? greska;

            if (_posetilacZaIzmenu == null)
            {
                // Dodavanje
                greska = _posetilacService.DodajPosetioca(posetilac);
            }
            else
            {
                // Izmena
                greska = _posetilacService.IzmeniPosetioca(
                    _posetilacZaIzmenu.BrojClanskeKarte,
                    posetilac);
            }

            if (greska != null)
            {
                MessageBox.Show(
                    greska,
                    "Greška",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (_posetilacZaIzmenu == null)
            {
                MessageBox.Show(
                    "Posetilac je uspešno dodat.\nBroj članske karte: " +
                    posetilac.BrojClanskeKarte,
                    "Uspešno dodavanje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(
                    "Podaci o posetiocu su uspešno izmenjeni.",
                    "Uspešna izmena",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }

            DialogResult = true;
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void PonistiKupovinu_Click(object sender, RoutedEventArgs e)
        {
            KupovinaDTO izabranaKupovina =
                KupljeneDataGrid.SelectedItem as KupovinaDTO;

            if (izabranaKupovina == null)
            {
                MessageBox.Show(
                    "Izaberi kupovinu koju želiš da poništiš.",
                    "Obaveštenje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }
            PotvrdaPonistavanjaKupovine dijalog =
                new PotvrdaPonistavanjaKupovine();

            dijalog.Owner = this;

            bool? rezultat = dijalog.ShowDialog();

            if (rezultat != true)
                return;

            bool uspesno = _kupovinaService.UkloniKupovinu(
                _posetilacZaIzmenu.BrojClanskeKarte,
                izabranaKupovina.ISBN,
                izabranaKupovina.DatumKupovine);

            if (!uspesno)
            {
                MessageBox.Show("Poništavanje kupovine nije uspelo.");
                return;
            }

            UcitajKupljeneKnjige();
            UcitajListuZelja();

            MessageBox.Show(
                "Kupovina je uspešno poništena.",
                "Uspešno",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void DodajZelju_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ObrisiZelju_Click(object sender, RoutedEventArgs e)
        {

        }

        private void KupovinaZelje_Click(object sender, RoutedEventArgs e)
        {

        }
    }


}
