using System.Windows;

namespace SystemeDefensePro
{
    public partial class MainWindow : Window
    {
        public MainWindow() => InitializeComponent();

        protected override void OnInitialized(System.EventArgs e)
        {
            base.OnInitialized(e);
            DataContext = new MainViewModel();
        }
    }
}


