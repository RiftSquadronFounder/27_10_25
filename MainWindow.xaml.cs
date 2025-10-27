using Microsoft.Win32;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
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
using System.Windows.Threading;

namespace _27_10_25
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1,3);

        DispatcherTimer timer = new DispatcherTimer();
        public int ProgressProgress = 0;
        public int MaxProgress = 100;
        public Process process = new Process();
        public string ProgressProgressStr { get {
                if (ProgressProgress >= 0) { return $"{ProgressProgress}/{GUI_ProgressBar.Maximum}"; }
                else if (ProgressProgress == -1) { return ""; }
                else if (ProgressProgress == MaxProgress) { return "Загрузка завершена успешно"; }
                else if (ProgressProgress == -3) { return "Загрузка завершена с ошибкой"; }
                else { return ""; }
            } 
        }
        public MainWindow()
        {
            InitializeComponent();
        }
        public async Task RefreshProgress() {
            await Dispatcher.InvokeAsync(() => { GUI_ProgressBar.Value = ProgressProgress; });
            await Dispatcher.InvokeAsync(() => { GUI_ProgressText.Text = ProgressProgressStr; });
        }

        private async void StartNotepad_Click(object sender, RoutedEventArgs e)
        {
            


            List<int> IDs = new List<int>();
            var notepadIDs = Process.GetProcessesByName("notepad").Select(x=>x.Id);

            foreach (var notepad in notepadIDs) {
                IDs.Add(notepad);
                await Dispatcher.InvokeAsync(() => { GUI_TextOutput.Text += $"был - {notepad}\n"; });
            }
            await Dispatcher.InvokeAsync(() => { GUI_TextOutput.Text += $"\n\n"; });

            

            process = new Process();
            process.StartInfo.FileName = "notepad.exe";
            process.EnableRaisingEvents = true;
            process.Start();


            notepadIDs = Process.GetProcessesByName("notepad").Select(x => x.Id);

            foreach (var notepad in notepadIDs)
            {
                Debug.WriteLine(notepad);
                if (!IDs.Contains(notepad) || notepad == null) {
                    await Dispatcher.InvokeAsync(() => { GUI_TextOutput.Text += $"новый - {notepad}\n\n_______ новая запись\n"; });

                    process.Exited += (sender, e) => Dispatcher.InvokeAsync(() => { GUI_TextOutput.Text += $"ПРОЦЕСС УЕБАН"; });
                    
                }
            }
        }


        public async void OnNotepadClosed()
        {
            await Dispatcher.InvokeAsync(() => { GUI_TextOutput.Text += $"ПРОЦЕСС УЕБАН"; });
        }

        

        private async void LoadFile_Click(object sender, RoutedEventArgs e)
        {


            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text documents (.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.ShowDialog();

            Thread thread = new Thread(() =>
            {
                LoadFileMethod(openFileDialog.FileName);
            });
            thread.Start();



        }
        private async Task LoadFileMethod(string Filename)
        {
            int totalLines = (await Task.Run(() => File.ReadLines(Filename).Count()));
            Dispatcher.Invoke(() => { GUI_ProgressBar.Maximum = totalLines; });
            MaxProgress = totalLines;
            string AllLines = string.Empty;

            for (int i = 0; i < totalLines; i++)
            {
                AllLines += File.ReadAllLines(Filename)[i];
                AllLines += "\n";
                ProgressProgress = i+1;
                await RefreshProgress();
            }
            await Dispatcher.InvokeAsync(() => { GUI_ProgressText.Text = "Загрузка завершена успешно"; });
            await Dispatcher.InvokeAsync(() => { GUI_TextOutput.Text = AllLines; });
        }
    }
}