using NAudio.Wave;
using System;
using System.Windows;

namespace Sandbox2
{
    public partial class MainWindow : Window
    {
        private IWavePlayer waveOut;
        private WaveStream reader;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string url = UrlTextBox.Text.Trim();

                StopPlayback();

                // Используем WasapiOut вместо WaveOutEvent
                reader = new MediaFoundationReader(url);
                waveOut = new WasapiOut();
                waveOut.Init(reader);
                waveOut.Play();

                StartButton.IsEnabled = false;
                StopButton.IsEnabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                StopPlayback();
            }
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            StopPlayback();
            StartButton.IsEnabled = true;
            StopButton.IsEnabled = false;
        }

        private void StopPlayback()
        {
            try
            {
                waveOut?.Stop();
                reader?.Dispose();
                waveOut?.Dispose();
            }
            catch { }
            finally
            {
                waveOut = null;
                reader = null;
            }
        }
    }
}