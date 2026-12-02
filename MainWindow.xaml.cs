using Microsoft.Win32;
using structural_patterns_11trpo.Models;
using structural_patterns_11trpo.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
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

namespace structural_patterns_11trpo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {

       public ObservableCollection<FilesList> FilesLists { get; set; } = new();
        int _steps = 3;
        string _selectedPath = "C:\\Users\\admin\\Documents\\TestFolder";
        public int Steps { get=>_steps; set { _steps = value; OnPropertyChanged(); } } 
        public string SelectedPath { get=>_selectedPath; set { _selectedPath = value; OnPropertyChanged(); } }
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "Выберите папку сканирования",
                Multiselect = false
            };
            if (dialog.ShowDialog() == true)
            {
                SelectedPath = dialog.FolderName;
            }
        }

        private void StartScan_Click(object sender, RoutedEventArgs e)
        {
            try
            {

            FilesLists.Clear();
            var facade = new DirectoryScanFacade();
            var result = facade.Scan(SelectedPath, Steps);
            ConvertToList(result, 0);
        }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Сканирование остановлено.\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ConvertToList(DirectoriesClass directory, int steps)
        {
            FilesLists.Add(new FilesList(directory.Name, directory.CalculateSize(), steps, true));

            foreach (var child in directory.GetChildren())
            {
                if (child is DirectoriesClass subDirectory)
                {
                    ConvertToList(subDirectory, steps + 1);
                }
                else if (child is FilesClass file)
                {
                    FilesLists.Add(new FilesList(file.Name, file.CalculateSize(), steps+1, false));
                }
            }
        }
    }
}