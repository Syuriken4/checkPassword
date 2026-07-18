using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для ResultsWindow.xaml
    /// </summary>
    public partial class ResultsWindow : Window
    {
        public ResultsWindow(string input, string[]data)
        {
            InitializeComponent();
            lblResultsTitle.Content += input;
            if (data != null) foreach (string line in data) textboxResults.Text += line.Trim() + Environment.NewLine;
            if(String.IsNullOrWhiteSpace(textboxResults.Text.Trim())) textboxResults.Text = "Ничего не найдено по запросу";
        }
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
