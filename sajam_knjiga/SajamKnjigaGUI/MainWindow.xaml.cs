using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Core.DAO;
using Core.Models;
using Core.Observer;
using Core.Services;
using SajamKnjigaGUI.DTO;
using System.Windows.Threading;
using SajamKnjigaGUI.View;

namespace SajamKnjigaGUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IObserver
    {
        private readonly AutorDAO _autorDAO;
        private readonly KnjigaDAO _knjigaDAO;
        private readonly AdresaDAO _adresaDAO;
        private readonly AutorKnjigaDAO _autorKnjigaDAO;
        private readonly IzdavacDAO _izdavacDAO;
        private readonly AutorService _autorService;
        private readonly PosetilacDAO _posetilacDAO;
        private readonly KupovinaDAO _kupovinaDAO;
        private readonly PosetilacService _posetilacService;
        private readonly KnjigaService _knjigaService;
        private readonly KupovinaService _kupovinaService;

        public ObservableCollection<AutorDTO> Autori { get; set; }
        public ObservableCollection<KnjigaDTO> Knjige { get; set; }
        public ObservableCollection<PosetilacDTO> Posetioci { get; set; }


        public PosetilacDTO? SelectedPosetilac { get; set; }
        public AutorDTO? SelectedAutor { get; set;  }
        public KnjigaDTO? SelectedKnjiga { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            _autorDAO = new AutorDAO();
            _knjigaDAO = new KnjigaDAO();
            _adresaDAO = new AdresaDAO();
            _autorKnjigaDAO = new AutorKnjigaDAO();
            _izdavacDAO = new IzdavacDAO();
            _autorService = new AutorService(_autorDAO, _adresaDAO, _knjigaDAO, _autorKnjigaDAO, _izdavacDAO);
            _posetilacDAO = new PosetilacDAO();
            _kupovinaDAO = new KupovinaDAO();

            _posetilacService = new PosetilacService( _posetilacDAO, _kupovinaDAO, _knjigaDAO);
            _knjigaService = new KnjigaService(_knjigaDAO, _autorKnjigaDAO, _izdavacDAO, _kupovinaDAO, _posetilacDAO);
            _kupovinaService = new KupovinaService(_kupovinaDAO,_posetilacDAO,_knjigaDAO);

            _kupovinaService.PoveziPodatke();


            _autorDAO.Subject.Subscribe(this);
            _knjigaDAO.Subject.Subscribe(this);
            _adresaDAO.Subject.Subscribe(this);
            _autorKnjigaDAO.Subject.Subscribe(this);

            _autorService.PoveziPodatke();
            _knjigaDAO.PoveziIzdavace(_izdavacDAO.GetAllIzdavaci());

            Autori = new ObservableCollection<AutorDTO>();
            Knjige = new ObservableCollection<KnjigaDTO>();
            Posetioci = new ObservableCollection<PosetilacDTO>();

            Update();

            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => DateTimeTextBlock.Text = DateTime.Now.ToString("dd.MM.yyyy. HH:mm:ss");
            timer.Start();
            DateTimeTextBlock.Text = DateTime.Now.ToString("dd.MM.yyyy. HH:mm:ss");
        }

        public void Update()
        {
            Autori.Clear();
            foreach (Autor autor in _autorDAO.GetAllAutori())
            {
                Autori.Add(new AutorDTO(autor));
            }

            Knjige.Clear();
            foreach (Knjiga knjiga in _knjigaDAO.GetAllKnjige())
            {
                Knjige.Add(new KnjigaDTO(knjiga));
            }

            Posetioci.Clear();
            foreach (Posetilac posetilac in _posetilacDAO.GetAllPosetioci())
            {
                Posetioci.Add(new PosetilacDTO(posetilac));
            }
        }

        private void OpenAutori_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 1;
        }

        private void OpenKnjige_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 2;
        }

        private void OpenPosetioci_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 0;
        }

        private void OpenIzdavaci_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Prozor za upravljanje izdavačima.");
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Podaci su sačuvani.", "Sačuvano");
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Aplikacija Sajam knjiga - OISISI projekat.", "About");
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            // Tab Posetioci
            if (MainTabControl.SelectedIndex == 0)
            {
                PosetilacForm form = new PosetilacForm(_posetilacService,_kupovinaDAO,_knjigaDAO, _kupovinaService);
                form.Owner = this;

                if (form.ShowDialog() == true)
                    Update();
            }
            // Tab Autori
            else if (MainTabControl.SelectedIndex == 1)
            {
                AutorForm form = new AutorForm(_autorService);
                form.Owner = this;

                if (form.ShowDialog() == true)
                    Update();
            }
            // Tab Knjige
            else if (MainTabControl.SelectedIndex == 2)
            {
                KnjigaForm form = new KnjigaForm(
                    _knjigaService,
                    _izdavacDAO.GetAllIzdavaci()
                );

                form.Owner = this;

                if (form.ShowDialog() == true)
                    Update();
            }
        }


        private void Izmeni_Click(object sender, RoutedEventArgs e)
        {
            // Tab Posetioci
            if (MainTabControl.SelectedIndex == 0)
            {
                if (SelectedPosetilac == null)
                {
                    MessageBox.Show("Izaberi posetioca za izmenu.", "Upozorenje");
                    return;
                }

                Posetilac? posetilac = _posetilacDAO.GetAllPosetioci()
                    .Find(p => p.BrojClanskeKarte == SelectedPosetilac.BrojClanskeKarte);

                if (posetilac == null)
                    return;

                PosetilacForm form = new PosetilacForm(_posetilacService,posetilac,_kupovinaDAO,_knjigaDAO,_kupovinaService);
                form.Owner = this;

                if (form.ShowDialog() == true)
                {
                    Update();
                }
            }
            // Tab Autori
            else if (MainTabControl.SelectedIndex == 1)
            {
                if (SelectedAutor == null)
                {
                    MessageBox.Show("Izaberi autora za izmenu.", "Upozorenje");
                    return;
                }

                Autor? autor = _autorService.GetAutorById(SelectedAutor.Id);
                if (autor == null) return;

                AutorForm form = new AutorForm(_autorService, autor);
                form.Owner = this;

                if (form.ShowDialog() == true)
                {
                    Update();
                }
            }
            // Tab Knjige
            else if (MainTabControl.SelectedIndex == 2)
            {
                if (SelectedKnjiga == null)
                {
                    MessageBox.Show("Izaberi knjigu za izmenu.", "Upozorenje");
                    return;
                }

                Knjiga? knjiga = _knjigaService.GetKnjigaByIsbn(SelectedKnjiga.ISBN);

                if (knjiga == null) return;

                KnjigaForm form = new KnjigaForm(
                    _knjigaService,
                    _izdavacDAO.GetAllIzdavaci(),
                    knjiga
                );

                form.Owner = this;

                if (form.ShowDialog() == true)
                {
                    Update();
                }
            }
        }




        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedIndex == 0)
            {
                if (SelectedPosetilac == null)
                {
                    MessageBox.Show("Izaberi posetioca kojeg želiš da obrišeš.");
                    return;
                }

                PotvrdaBrisanja potvrda = new PotvrdaBrisanja();
                potvrda.Owner = this;

                if (potvrda.ShowDialog() != true)
                    return;

                bool uspesno = _posetilacService.UkloniPosetioca(
                    SelectedPosetilac.BrojClanskeKarte);

                if (uspesno)
                {
                    SelectedPosetilac = null;
                    Update();
                }
                else
                {
                    MessageBox.Show("Brisanje posetioca nije uspelo.");
                }
            } else if (MainTabControl.SelectedIndex == 1)
            {
                if(SelectedAutor == null)
                {
                    MessageBox.Show("Izaberi autora kojeg želiš da obrišeš.");
                    return;
                }

                PotvrdaBrisanja potvrda = new PotvrdaBrisanja(
                                     "Brisanje autora",
                                     "Da li ste sigurni da želite da obrišete autora?");
                potvrda.Owner = this;

                if (potvrda.ShowDialog() != true)
                    return;

                bool uspesno = _autorService.ObrisiAutora(SelectedAutor.Id, out string poruka);

                if (uspesno)
                {
                    SelectedAutor = null;
                    Update();
                }
                else
                {
                    MessageBox.Show("Brisanje autora nije uspelo.");
                }
            } else if(MainTabControl.SelectedIndex == 2)
            {
                if (SelectedKnjiga == null)
                {
                    MessageBox.Show("Izaberi knjigu koju želiš da obrišeš.");
                    return;
                }

                PotvrdaBrisanja potvrda = new PotvrdaBrisanja(
                                 "Brisanje knjige",
                                 "Da li ste sigurni da želite da obrišete knjigu?");
                potvrda.Owner = this;

                if (potvrda.ShowDialog() != true)
                    return;

                bool uspesno = _knjigaService.ObrisiKnjigu(SelectedKnjiga.ISBN, out string poruka);

                if (uspesno)
                {
                    SelectedKnjiga = null;
                    Update();
                }
                else
                {
                    MessageBox.Show("Brisanje knjige nije uspelo.");
                }
            }
        }



        private void Pretrazi_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
           
            if (Keyboard.Modifiers == ModifierKeys.Control)
            {
                switch (e.Key)
                {
                    case Key.N:
                        Dodaj_Click(this, new RoutedEventArgs());
                        e.Handled = true;
                        break;

                    case Key.S:
                        Save_Click(this, new RoutedEventArgs());
                        e.Handled = true;
                        break;

                    case Key.E:
                        Izmeni_Click(this, new RoutedEventArgs());
                        e.Handled = true;
                        break;

                    case Key.D1:
                        OpenPosetioci_Click(this, new RoutedEventArgs());
                        e.Handled = true;
                        break;

                    case Key.D2:
                        OpenAutori_Click(this, new RoutedEventArgs());
                        e.Handled = true;
                        break;

                    case Key.D3:
                        OpenKnjige_Click(this, new RoutedEventArgs());
                        e.Handled = true;
                        break;
                }
            }
            else if (e.Key == Key.Delete)
            {
                Obrisi_Click(this, new RoutedEventArgs());
                e.Handled = true;
            }
            else if (e.Key == Key.F1)
            {
                About_Click(this, new RoutedEventArgs());
                e.Handled = true;
            }
        }

        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source == MainTabControl)
            {
                TabItem izabraniTab = (TabItem)MainTabControl.SelectedItem;
                AktivniTabTextBlock.Text = " - " + izabraniTab.Header.ToString();
            }
        }
    }


    }
