using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WinShutdownMonitor.Models;
using WinShutdownMonitor.Services;

namespace WinShutdownMonitor
{
    public partial class MainWindow : Window
    {
        private readonly EventLogService _eventService;

        public MainWindow()
        {
            InitializeComponent();
            _eventService = new EventLogService();
            _ = LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try 
            {
                var events = await Task.Run(() => _eventService.GetShutdownEvents());
                EventListView.ItemsSource = events;
            }
            catch (Exception ex)
            {
                // We could add a status bar or log here, but for now we just show in debug
                Debug.WriteLine("Error: " + ex.Message);
            }
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadDataAsync();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void EventListView_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (EventListView.SelectedItem is ShutdownEvent ev)
            {
                string typeRu = ev.Type == ShutdownType.Unexpected ? "Критическое" : 
                               ev.Type == ShutdownType.Restart ? "Перезагрузка" : "Выключение";
                DetailTitle.Text = typeRu + " событие";
                DetailDescription.Text = string.IsNullOrEmpty(ev.RawMessage) ? ev.Reason : ev.RawMessage;
                DetailTip.Text = ev.DiagnosticTip;
                DetailPanel.Visibility = Visibility.Visible;
            }
        }

        private void CloseDetail_Click(object sender, RoutedEventArgs e)
        {
            DetailPanel.Visibility = Visibility.Collapsed;
            EventListView.SelectedItem = null;
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && e.OriginalSource is not System.Windows.Controls.Button)
            {
                DragMove();
            }
        }
    }
}