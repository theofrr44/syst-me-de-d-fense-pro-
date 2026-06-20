using System;
using System.Windows;

namespace SystemeDefensePro
{
    public class Program
    {
        [STAThread]
        public static void Main()
        {
            try
            {
                new App().Run();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur critique: {ex.Message}\n{ex.StackTrace}", "Erreur Application", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}