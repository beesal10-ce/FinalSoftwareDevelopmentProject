using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using LocationTracker.Models;
using LocationTracker.Services;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Controls;

namespace LocationTracker.ViewModels
{
    /// <summary>
    /// ViewModel that handles the business logic for tracking location and updating the UI.
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _databaseService;
        private bool _isTracking;
        private CancellationTokenSource _cts;

        public event PropertyChangedEventHandler PropertyChanged;
        
        /// <summary>
        /// Event fired whenever a new location point is recorded so the UI can update the map.
        /// </summary>
        public event Action<LocationPoint> LocationUpdated;

        /// <summary>
        /// Tracks whether the app is currently listening for location updates.
        /// </summary>
        public bool IsTracking
        {
            get => _isTracking;
            set
            {
                if (_isTracking != value)
                {
                    _isTracking = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TrackingButtonText));
                }
            }
        }

        public string TrackingButtonText => IsTracking ? "Stop Tracking" : "Start Tracking";

        public ICommand ToggleTrackingCommand { get; }

        public MainViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            ToggleTrackingCommand = new Command(async () => await ToggleTrackingAsync());
            
            // Subscribe to device location changes
            Geolocation.Default.LocationChanged += OnLocationChanged;
        }

        /// <summary>
        /// Event handler triggered by the device GPS when the user moves.
        /// </summary>
        private async void OnLocationChanged(object sender, GeolocationLocationChangedEventArgs e)
        {
            if (e.Location != null && IsTracking)
            {
                var point = new LocationPoint
                {
                    Latitude = e.Location.Latitude,
                    Longitude = e.Location.Longitude,
                    Timestamp = DateTime.UtcNow
                };

                // Save to SQLite Database
                await _databaseService.SaveLocationAsync(point);
                
                // Ensure UI updates happen on the main thread
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    LocationUpdated?.Invoke(point);
                });
            }
        }

        /// <summary>
        /// Starts or stops the foreground GPS tracking service based on the current state.
        /// </summary>
        private async Task ToggleTrackingAsync()
        {
            if (IsTracking)
            {
                IsTracking = false;
                Geolocation.Default.StopListeningForeground();
            }
            else
            {
                // Verify we have permission to use the GPS before starting
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                    if (status != PermissionStatus.Granted)
                    {
                        // Handle permission denied
                        return;
                    }
                }

                IsTracking = true;
                
                // Request best accuracy updates every 2 seconds
                var request = new GeolocationListeningRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(2));
                await Geolocation.Default.StartListeningForegroundAsync(request);
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
