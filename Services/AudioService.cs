using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using NAudio.Wave;

namespace MusicShop.Services
{
    public class AudioService : IDisposable
    {
        private IWavePlayer? _waveOut;
        private AudioFileReader? _reader;

        public bool IsPlaying => _waveOut?.PlaybackState == PlaybackState.
            Playing;

        public void Play(string fileName)
        {
            Stop();

            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                "Assets", "Audio", fileName);

            //отладка
            //System.Windows.MessageBox.Show($"Проверено: {path}\nСуществует: {File.Exists(path)}");

            if (!File.Exists(path) )
                throw new FileNotFoundException($"Аудиофайл не найден: {path}");

            _reader = new AudioFileReader(path);
            _waveOut = new WaveOutEvent();
            _waveOut.Init(_reader);
            _waveOut.Play();
        }
        public void Stop()
        {
            _waveOut?.Stop();
            _waveOut?.Dispose();
            _reader?.Dispose();
            _waveOut = null;
            _reader = null;
        }

        public void Dispose()
        {
            Stop();
            GC.SuppressFinalize(this);
        }
    }
}
