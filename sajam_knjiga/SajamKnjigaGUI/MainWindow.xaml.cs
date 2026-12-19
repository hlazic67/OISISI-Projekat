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

        public ObservableCollection<AutorDTO> Autori { get; set; }
        public ObservableCollection<KnjigaDTO> Knjige { get; set; }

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

            _autorDAO.Subject.Subscribe(this);
            _knjigaDAO.Subject.Subscribe(this);
            _adresaDAO.Subject.Subscribe(this);
            _autorKnjigaDAO.Subject.Subscribe(this);

            _autorService.PoveziPodatke();

            Autori = new ObservableCollection<AutorDTO>();
            Knjige = new ObservableCollection<KnjigaDTO>();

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
        }

        private void OpenAutori_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 0;
        }

        private void OpenKnjige_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 1;
        }

        private void OpenPosetioci_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 2;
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
            if (MainTabControl.SelectedIndex == 0) // Autori
            {
                AutorForm form = new AutorForm(_autorService);
                form.Owner = this;
                if (form.ShowDialog() == true)
                {
                    Update();
                }
            }
        }

        private void Izmeni_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedIndex == 0) // Autori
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
        }

        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {
          
        }

        private void Pretrazi_Click(object sender, RoutedEventArgs e)
        {
            
        }
    }
}