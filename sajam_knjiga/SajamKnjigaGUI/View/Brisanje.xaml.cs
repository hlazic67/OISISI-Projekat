
using System.Windows;

namespace SajamKnjigaGUI.View
{
    public partial class PotvrdaBrisanja : Window
    {
        public PotvrdaBrisanja()
        {
            InitializeComponent();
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
