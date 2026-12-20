
using System.Windows;

namespace SajamKnjigaGUI.View
{
    public partial class PotvrdaBrisanja : Window
    {
        public PotvrdaBrisanja(string naslov = "Brisanje posetioca",
            string poruka = "Da li ste sigurni da želite da obrišete posetioca?")
        {
            InitializeComponent();
            Title = naslov;
            PorukaTextBlock.Text = poruka;
        }

        private void Ne_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void Da_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
