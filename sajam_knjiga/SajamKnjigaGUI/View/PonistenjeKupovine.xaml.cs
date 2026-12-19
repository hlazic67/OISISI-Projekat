using System.Windows;

namespace SajamKnjigaGUI.View
{
    public partial class PotvrdaPonistavanjaKupovine : Window
    {
        public PotvrdaPonistavanjaKupovine()
        {
            InitializeComponent();
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}