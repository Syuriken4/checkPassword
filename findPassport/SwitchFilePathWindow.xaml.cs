using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace findPassport
{
    /// <summary>
    /// Логика взаимодействия для SwitchFilePathWindow.xaml
    /// </summary>
    public partial class SwitchFilePathWindow : Window
    {
        MainWindow mainWindow = new MainWindow();
        public SwitchFilePathWindow()
        {
            InitializeComponent();
            labelOldPathFile.Content = $"старый путь: {mainWindow.filePath}";
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        { Close(); }

        private void btnSwitchFilePath_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var testRead = File.ReadAllLines(textboxinput.Text).ToList();
                mainWindow.filePath = textboxinput.Text;
                mainWindow.labelpath.Content = $"путь к файлу: {textboxinput.Text}";
                Close();
            }
            catch
            {
                MessageBox.Show("Путь к файлу не действителен","Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);
            }
        }
    }
}
