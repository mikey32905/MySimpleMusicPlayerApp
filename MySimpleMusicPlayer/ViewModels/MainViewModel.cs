using MySimpleMusicPlayer.Models;
using MySimpleMusicPlayer.Utilities;
using NAudio.Wave;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MySimpleMusicPlayer.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        #region Members

        private DispatcherTimer timer;
        private Random random = new Random();
        private IWavePlayer waveOut;
        private AudioFileReader audioFile;

       // private List<string> playlist = new List<string>();
      //  private int currentIndex = -1;


        private string _timerDisplayText = "00.00/00.00";
       private double _currentSliderProgress = 0.0;
        private int _currentIndex = -1;
        private string _playPauseButtonText = "Play";
        private bool _isContinuousPlaybackChecked = false;
        private bool _isShuffleChecked = false;
        private string? selectedAudioFilePath;
        private string? _selectedAudioFileName;
        private List<AudioFileModel> audioFileList = new List<AudioFileModel>();
        private ObservableCollection<string> _audioPlayList = new ObservableCollection<string>();
        private readonly string[] supportedFormats = { ".mp3", ".wav", ".flac", ".aac", ".wma", ".ogg", ".m4a" };

        #region Event Members

        public event EventHandler WaveOutPlaybackStopped;


        #endregion Event Member

        #endregion Members

        public MainViewModel()
        {
                
        }

        #region Initializing Routines

        public void SetupViewModel(IWavePlayer waveOut, AudioFileReader audioFile)
        {
            this.waveOut = waveOut;
            this.audioFile = audioFile;
            InitializeTimer();
        }

        private void InitializeTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(100);
            timer.Tick += Timer_Tick;
        }

        #endregion Initializing Routines 

        #region Properties
       // public List<string> Playlist { get; set; } = new List<string>();

       public bool IsDragging { get; set; } = false;
       public string TimerDisplayText
        {
            get { return _timerDisplayText; }
            set 
            {
                _timerDisplayText = value;
                OnPropertyChanged(nameof(TimerDisplayText));
            }
        }

        public ObservableCollection<string> AudioPlayList
        {
            get { return _audioPlayList; }
            set
            {
                _audioPlayList = value;
                OnPropertyChanged(nameof(AudioPlayList));
            } 
        }
  
        public int CurrentIndex
        {
            get { return _currentIndex; }
            set
            {
                _currentIndex = value;
                OnPropertyChanged(nameof(CurrentIndex));
            }
        }
 
        public double CurrentSliderProgress
        {
            get { return _currentSliderProgress; }
            set 
            { 
                _currentSliderProgress = value;
                OnPropertyChanged(nameof(CurrentSliderProgress));
            }
        }

        public string PlayPauseButtonText
        {
            get { return _playPauseButtonText; }
            set 
            { 
                _playPauseButtonText = value;
                OnPropertyChanged(nameof(PlayPauseButtonText));
            }
        }


        public bool IsContinuousPlaybackChecked
        {
            get { return _isContinuousPlaybackChecked; }
            set 
            { 
                _isContinuousPlaybackChecked = value; 
                OnPropertyChanged(nameof(IsContinuousPlaybackChecked));
            }
        }


        public bool IsShuffleChecked
        {
            get { return _isShuffleChecked; }
            set
            {
                _isShuffleChecked = value;
                OnPropertyChanged(nameof(IsShuffleChecked));
            }
        }

        public string? SelectedAudioFileName
        {
            get { return _selectedAudioFileName; }
            set
            {
                _selectedAudioFileName = value;
                OnPropertyChanged("SelectedAudioFileName");
            }
        }

        #endregion Properties

        #region Methods

        #region Event Methods

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (audioFile != null && !IsDragging)
            {
                CurrentSliderProgress = audioFile.Position * 100.0 / audioFile.Length;
                TimerDisplayText = $"{audioFile.CurrentTime:mm\\:ss} / {audioFile.TotalTime:mm\\:ss}";
            }
        }

        private void WaveOut_PlaybackStopped(object sender, StoppedEventArgs e)
        {
            if (IsContinuousPlaybackChecked == true && audioFileList.Count > 0)
            {
                WaveOutPlaybackStopped?.Invoke(this, e);
                //Application.Current.Dispatcher.Invoke(() => PlayNext());
            }
        }

        #endregion Event Methods 

        public void LoadAudioFilesFromDirectory(string aFilePath)
        {
            audioFileList.Clear();
            AudioPlayList.Clear();

            string directory = Path.GetDirectoryName(aFilePath);
            var files = Directory.GetFiles(directory)
                .Where(f => supportedFormats.Contains(Path.GetExtension(f).ToLower()))
                .OrderBy(f => f)
                .ToList();

            int audioFileIndex = 0;

            for (int i = 0; i < files.Count; i++)
            {
                var audioFile = new AudioFileModel
                {
                    Id = i,
                    AudioFileName = Path.GetFileName(files[i]),
                    AudioFilePath = files[i]
                };

                audioFileList.Add(audioFile);
            }

            foreach (var audioFile in audioFileList)
            {
                AudioPlayList.Add(audioFile.AudioFileName);
            }

          // AudioPlayList = new ObservableCollection<string>(Playlist);

            OpenSelectedAudioFile(aFilePath);
            //CurrentIndex = Playlist.IndexOf(aFilePath);
            //if (CurrentIndex >= 0)
            //{
            //   // Playlist.SelectedIndex = currentIndex;
            //    LoadAndPlay(Playlist[CurrentIndex]);
            //}
        }

        public void OpenSelectedAudioFile(string aAudioFilePath)
        {
            string? selectedAudioPath = aAudioFilePath;

            if (audioFileList is not null && audioFileList.Count > 0)
            {
                for (int i = 0; i < audioFileList.Count; i++)
                {
                    if (audioFileList[i].AudioFilePath == selectedAudioPath)
                    {
                        CurrentIndex = i;
                        selectedAudioFilePath = audioFileList[i].AudioFilePath;
                        SelectedAudioFileName = audioFileList[i].AudioFileName;
                        break;
                    }
                }

                 LoadAndPlay(selectedAudioFilePath);
           }

          //  SelectedAudioFilePath = selectedAudioPath;
        }

        public void OpenSelectedAudioFile()//string aAudioFilePath
        {
            //string? selectedAudioPath = aAudioFilePath;

            if (audioFileList is not null && audioFileList.Count > 0)
            {
                for (int i = 0; i < audioFileList.Count; i++)
                {
                    if (audioFileList[i].AudioFileName == SelectedAudioFileName)
                    {
                        CurrentIndex = i;
                        selectedAudioFilePath = audioFileList[i].AudioFilePath;
                        SelectedAudioFileName = audioFileList[i].AudioFileName;
                        break;
                    }
                }

                LoadAndPlay(selectedAudioFilePath);
            }

            //  SelectedAudioFilePath = selectedAudioPath;
        }

        private void LoadAndPlay(string filePath)
        {
            try
            {
                Stop();

                audioFile = new AudioFileReader(filePath);
                waveOut = new WaveOutEvent();
                waveOut.Init(audioFile);
                waveOut.PlaybackStopped += WaveOut_PlaybackStopped;
                waveOut.Play();

                PlayPauseButtonText = "Pause";
                timer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error playing file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void Stop()
        {
            timer.Stop();
            waveOut?.Stop();
            waveOut?.Dispose();
            audioFile?.Dispose();
            waveOut = null;
            audioFile = null;
            PlayPauseButtonText = "Play";
            CurrentSliderProgress = 0;
            TimerDisplayText = "";
        }


        public void PlayPrevious()
        {
            if (audioFileList.Count == 0) return;

            int newIndex = (CurrentIndex - 1 + audioFileList.Count) % audioFileList.Count;

            CurrentIndex = newIndex;
            selectedAudioFilePath = audioFileList[CurrentIndex].AudioFilePath;//)currentIndex;
            SelectedAudioFileName = audioFileList[CurrentIndex].AudioFileName;
            OpenSelectedAudioFile(selectedAudioFilePath);
        }

        public void PlayPause()
        {
            if (waveOut == null)
            {
                if (audioFileList.Count > 0)
                {
                    CurrentIndex = 0;
                    selectedAudioFilePath = audioFileList[CurrentIndex].AudioFilePath;
                    SelectedAudioFileName = audioFileList[CurrentIndex].AudioFileName;
                    OpenSelectedAudioFile(selectedAudioFilePath);
                }
                return;
            }

            if (waveOut.PlaybackState == PlaybackState.Playing)
            {
                waveOut.Pause();
                PlayPauseButtonText = "Play";
                timer.Stop();
            }
            else
            {
                waveOut.Play();
                PlayPauseButtonText = "Pause";
                timer.Start();
            }
        }

        public void PlayNext()
        { 
            if (audioFileList.Count == 0) return;

            int nextIndex;

            if (IsShuffleChecked == true)
            {
                nextIndex = random.Next(audioFileList.Count);
            }
            else
            {
                nextIndex = (CurrentIndex + 1) % audioFileList.Count;
            }

            CurrentIndex = nextIndex;
            selectedAudioFilePath = audioFileList[CurrentIndex].AudioFilePath;//currentIndex;
            SelectedAudioFileName = audioFileList[CurrentIndex].AudioFileName;
            OpenSelectedAudioFile(selectedAudioFilePath);
            //LoadAndPlay(selectedAudioFilePath);
        }

        public void UpdateAudioSliderPositionValue()
        {
            if (IsDragging && audioFile != null)
            {
                audioFile.Position = (long)(audioFile.Length * CurrentSliderProgress / 100.0);
            }

            //if (audioFile is null)
            //{
            //    if (IsContinuousPlaybackChecked == true)
            //    {
            //        PlayNext();
            //    }
            //    else
            //    {
            //        Stop();
            //    }
            //}
        }

        public string GetSelectedAudioFilePath()
        {
            return selectedAudioFilePath;
        }

        public int GetAudioFileListCount()
        {
            return audioFileList.Count;
        }

        #endregion Methods
    }
}
