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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace findPassport
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool workedPath;
        public string filePath= "D:\\Пароли и Почты.txt", oldFilePath;
        string[] domains = { ".ru", ".com", ".kz", ".net", ".org", ".by", ".su", ".xyz", ".online", ".me" }; //домены для определения почты
        Dictionary<string, uint> mails = new Dictionary<string, uint>();//почта - номер строки
        List<string> lines= new List<string>(); //данные для копирования

        private void btnExit_Click(object sender, RoutedEventArgs e)
        { Close(); }

        private void btncopy_Click(object sender, RoutedEventArgs e) 
        {
            if (listboxLines.ItemsSource!=null & listboxLines.SelectedIndex!=-1)
            {
                string ToCopy = listboxLines.SelectedItem.ToString().Trim();
                if(ToCopy.Contains(":")) ToCopy = ToCopy.Substring(ToCopy.IndexOf(":")+1).Trim();
                if (!string.IsNullOrEmpty(ToCopy))
                {
                    try
                    {
                        System.Windows.Clipboard.SetText(ToCopy);
                    }
                    catch (System.Runtime.InteropServices.COMException)
                    {
                        // Буфер обмена занят другим приложением
                        System.Windows.MessageBox.Show("Не удалось получить доступ к буферу обмена. Попробуйте еще раз.");
                    }
                }
            }
        }

        private void btnsearch_Click(object sender, RoutedEventArgs e)
        {
            if (workedPath) {
                List<string> allLines = File.ReadAllLines(filePath).ToList(); //Листсо всеми строками файла
                string input = textboxinput.Text;
                if (!String.IsNullOrWhiteSpace(input))
                {
                    if (input.ToLower() == "mails")
                    {
                        allLines = File.ReadAllLines(filePath).ToList();
                        for (int i = 0; i < allLines.Count - 1; i++)
                        {
                            if (allLines[i].Contains("@") & domains.Any(d => allLines[i].Contains(d)))
                            {
                                string line = allLines[i].Substring(allLines[i].IndexOf(":") + 1);
                                if (!mails.Keys.Contains(line)) mails.Add(line, (uint)i + 1);
                            }
                        }
                        Results(mails.Keys.ToArray());
                    }
                    else if (input.ToLower() == "logs")
                    {
                        Results(lines.ToArray());
                    }
                    else
                    {
                        List<string> matchedLines = new List<string>(), linesForSections = new List<string>(allLines);
                        string upperInput = input.ToUpper();
                        int matchIndex = linesForSections.FindIndex(line => line.Equals(upperInput, StringComparison.Ordinal));
                        while (matchIndex != -1)
                        {
                            matchIndex = linesForSections.FindIndex(line => line.Equals(upperInput, StringComparison.Ordinal));
                            if (matchIndex > -1)
                            {
                                var block = linesForSections.Skip(matchIndex + 1).TakeWhile(line => !string.IsNullOrWhiteSpace(line))
                                    .ToList();
                                matchedLines.AddRange(block);
                                linesForSections.RemoveRange(0, matchIndex + 1 + block.Count);
                            }
                        }
                        var regularMatches = allLines.Where(line => line.IndexOf(input, StringComparison.OrdinalIgnoreCase) >= 0 &&
                            !matchedLines.Contains(line) &&
                            !line.Equals(upperInput, StringComparison.Ordinal)).ToList();

                        if (matchedLines.Any() || regularMatches.Any())
                        {
                            lines.Clear();
                            string[] fullLinesArr = matchedLines.Concat(regularMatches).ToArray();
                            if (matchedLines.Count > 0) foreach (var line in matchedLines)
                                {
                                    Console.WriteLine("    " + line);
                                    if (!String.IsNullOrWhiteSpace(line)) lines.Add(line);
                                }
                            if (regularMatches.Count > 0) foreach (var line in regularMatches)
                                {
                                    Console.WriteLine("  " + line);
                                    if (!String.IsNullOrWhiteSpace(line)) lines.Add(line);
                                }
                            Results(fullLinesArr);
                        }
                    }
                    //вывод результатов
                }
            }
        }
        void Results(string[]results)
        {
            ResultsWindow window = new ResultsWindow(textboxinput.Text, results);
            listboxLines.ItemsSource = results;
            if (chckbxshowresult.IsChecked == true) window.ShowDialog();
        }

        private void btnSwitchFilePath_Click(object sender, RoutedEventArgs e)
        {
            SwitchFilePathWindow newWin = new SwitchFilePathWindow();
            newWin.ShowDialog();
        }

        //ConsoleColor dfltColorLabel = ConsoleColor.#FF00CCFF;
        public MainWindow()
        {
            InitializeComponent();
            try
            {
                var allLines = File.ReadAllLines(filePath);
                labelpath.Content = $"путь к файлу: {filePath}";
                workedPath = true;
            }
            catch
            {
                labelpath.Content = "Ошибка в считывания файла!";
                workedPath = false;
            }
        }
    }
}
