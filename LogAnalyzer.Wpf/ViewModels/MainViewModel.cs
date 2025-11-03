using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Logger.Core.Model;
using LogAnalyzer.Wpf.Services;
using System.Windows.Forms;

namespace LogAnalyzer.Wpf.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly LogReader _reader = new LogReader();
        private string _folder;
        private string _searchText;
        private DateTime? _selectedDate;
        private LogLevel? _selectedLevel;
        private List<LogEvent> _all = new List<LogEvent>();

        public ObservableCollection<LogEvent> Events { get; } = new ObservableCollection<LogEvent>();
        public LogEvent Selected { get; set; }

        public IEnumerable<LogLevel?> LogLevels { get; } =
            new LogLevel?[] { null, LogLevel.Trace, LogLevel.Debug, LogLevel.Information, LogLevel.Warning, LogLevel.Error, LogLevel.Critical };

        public string Folder
        {
            get => _folder;
            set { _folder = value; OnPropertyChanged(); Load(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public DateTime? SelectedDate
        {
            get => _selectedDate;
            set { _selectedDate = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public LogLevel? SelectedLevel
        {
            get => _selectedLevel;
            set { _selectedLevel = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public ICommand BrowseCommand { get; }
        public ICommand RefreshCommand { get; }

        // Статистика по уровням
        private string _statsSummary;
        public string StatsSummary
        {
            get => _statsSummary;
            set { _statsSummary = value; OnPropertyChanged(); }
        }

        public MainViewModel()
        {
            BrowseCommand = new RelayCommand(_ => Browse());
            RefreshCommand = new RelayCommand(_ => Load());
        }

        private void Browse()
        {
            var dlg = new FolderBrowserDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
                Folder = dlg.SelectedPath;
        }

        private void Load()
        {
            Events.Clear();
            _all = string.IsNullOrWhiteSpace(Folder)
                ? new List<LogEvent>()
                : _reader.ReadFolder(Folder).ToList();

            ApplyFilters();
        }

        // 🔍 Фильтрация и поиск
        private void ApplyFilters()
        {
            Events.Clear();

            var filtered = _all.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
                filtered = filtered.Where(e => e.Message?.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0);

            if (SelectedDate.HasValue)
                filtered = filtered.Where(e => e.TimestampUtc.Date == SelectedDate.Value.Date);

            if (SelectedLevel.HasValue)
                filtered = filtered.Where(e => e.Level == SelectedLevel.Value);

            foreach (var evt in filtered.Take(50000))
                Events.Add(evt);

            UpdateStats(filtered);
        }

        private void UpdateStats(IEnumerable<LogEvent> data)
        {
            var grouped = data.GroupBy(e => e.Level)
                              .Select(g => $"{g.Key}: {g.Count()}")
                              .ToList();

            StatsSummary = grouped.Any()
                ? string.Join("   |   ", grouped)
                : "Нет данных для отображения.";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
