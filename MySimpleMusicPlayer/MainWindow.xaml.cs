using Microsoft.Win32;
using MySimpleMusicPlayer.ViewModels;
using NAudio.Lame;
using NAudio.Wave;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MySimpleMusicPlayer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        #region Members

        MainViewModel viewModel;
        private IWavePlayer waveOut;
        private AudioFileReader audioFile;

        #endregion Members

        public MainWindow()
        {
            InitializeComponent();
            viewModel = new MainViewModel();
            this.DataContext = viewModel;

            viewModel.SetupViewModel(waveOut, audioFile);
            viewModel.WaveOutPlaybackStopped += ViewModel_WaveOutPlaybackStopped;
        }

       

        private void buttonOpen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new();
            dlg.Filter = "Audio Files|*.mp3;*.wav;*.flac;*.aac;*.wma;*.ogg;*.m4a";
         
            bool? result = dlg.ShowDialog();

            if (result == true)
            {
                LoadDirectory(dlg.FileName);
            }
        }

       private void PlayPauseBtn_Click(object sender, RoutedEventArgs e)
        {
            viewModel.PlayPause();
        }

        private void buttonPrevious_Click(object sender, RoutedEventArgs e)
        {
            viewModel.PlayPrevious();
        }

        private void buttonStop_Click(object sender, RoutedEventArgs e)
        {
            viewModel.Stop();
        }
       
       private void buttonNext_Click(object sender, RoutedEventArgs e)
        {
            viewModel.PlayNext();
        }

        private void PlaylistBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            viewModel.OpenSelectedAudioFile();
            //if (PlaylistBox.SelectedIndex >= 0 && PlaylistBox.SelectedIndex < playlist.Count)
            //{
            //    currentIndex = PlaylistBox.SelectedIndex;
            //    LoadAndPlay(playlist[currentIndex]);
            //}
        }

        private void ProgressSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            viewModel.UpdateAudioSliderPositionValue();

            if (ProgressSlider.Value >= 99.1)
            {
                if (viewModel.IsContinuousPlaybackChecked)
                {
                    buttonNext.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                }
            }
            //if (isDragging && audioFile != null)
            //{
            //    audioFile.Position = (long)(audioFile.Length * ProgressSlider.Value / 100.0);
            //}
        }


        private async void ConvertToMP3_Click(object sender, RoutedEventArgs e)
        {
            int currentIndex = viewModel.CurrentIndex; 
            int playlistCount = viewModel.GetAudioFileListCount();

            if (currentIndex < 0 || currentIndex >= playlistCount)
            {
                MessageBox.Show("Please select a file to convert.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string inputFile = viewModel.GetSelectedAudioFilePath();
            string ext = Path.GetExtension(inputFile).ToLower();

            if (ext == ".mp3")
            {
                MessageBox.Show("File is already in MP3 format.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "MP3 Files|*.mp3",
                FileName = Path.GetFileNameWithoutExtension(inputFile) + ".mp3"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
               bool result = await ConvertToMP3(inputFile, saveFileDialog.FileName);
            }
        }

        private void Window_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            
        }

        private void Window_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            
        }
        private void ProgressSlider_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            //base.OnMouseLeftButtonDown(e);
            //if (e.OriginalSource is System.Windows.Shapes.Rectangle)
                viewModel.IsDragging = true;
                //viewModel.UpdateAudioSliderPositionValue();
        }

        private void ProgressSlider_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
           // base.OnMouseLeftButtonUp(e);
        //    viewModel.UpdateAudioSliderPositionValue();
        }
        private void ProgressSlider_GotMouseCapture(object sender, System.Windows.Input.MouseEventArgs e)
        {
            viewModel.IsDragging = true;
        }

        private void ProgressSlider_LostMouseCapture(object sender, System.Windows.Input.MouseEventArgs e)
        {
            viewModel.IsDragging = false;
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            viewModel.Stop();
            //base.OnClosed(e);
        }

        #region Methods

        private void ViewModel_WaveOutPlaybackStopped(object? sender, EventArgs e)
        {
            //Dispatcher.Invoke(() =>
            //{
               
             
            //});
            //Dispatcher.Invoke(() => viewModel.PlayNext());
        }

        private void LoadDirectory(string aFilePath)
        { 
            viewModel.LoadAudioFilesFromDirectory(aFilePath);
        }

       private Task<bool> ConvertToMP3(string inputPath, string outputPath)
        {

            return Task.Run(() =>
            {
                try
                {
                    using (var reader = new AudioFileReader(inputPath))
                    using (var writer = new LameMP3FileWriter(outputPath, reader.WaveFormat, LAMEPreset.STANDARD))
                    {
                        reader.CopyTo(writer);
                    }

                    MessageBox.Show($"Conversion complete!\n{outputPath}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error converting file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

                    return false;
                }
            });            
        }







        #endregion Methods


    }
}