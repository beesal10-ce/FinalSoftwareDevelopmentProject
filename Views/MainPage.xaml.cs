using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Graphics;
using LocationTracker.ViewModels;
using LocationTracker.Models;
using LocationTracker.Services;

namespace LocationTracker.Views
{
    public partial class MainPage : ContentPage
    {
        private readonly MainViewModel _viewModel;
        private readonly DatabaseService _databaseService;

        public MainPage(MainViewModel viewModel, DatabaseService databaseService)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _databaseService = databaseService;
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            _viewModel.LocationUpdated += OnLocationUpdated;
            
            // Load initial history
            var history = await _databaseService.GetAllLocationsAsync();
            if (history != null && history.Count > 0)
            {
                DrawPath(history);
                
                // Move map to the last known point
                var lastPoint = history[history.Count - 1];
                TrackerMap.MoveToRegion(MapSpan.FromCenterAndRadius(new Location(lastPoint.Latitude, lastPoint.Longitude), Distance.FromKilometers(1)));
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _viewModel.LocationUpdated -= OnLocationUpdated;
        }

        private async void OnLocationUpdated(LocationPoint point)
        {
            var history = await _databaseService.GetAllLocationsAsync();
            DrawPath(history);

            // Center map on new point
            TrackerMap.MoveToRegion(MapSpan.FromCenterAndRadius(new Location(point.Latitude, point.Longitude), Distance.FromKilometers(0.5)));
        }

        private void DrawPath(List<LocationPoint> points)
        {
            // Clear existing map elements
            TrackerMap.MapElements.Clear();

            if (points == null || points.Count == 0) return;

            var polyline = new Polyline
            {
                StrokeColor = Color.FromArgb("#FF0000"), // Solid red path
                StrokeWidth = 6
            };

            foreach (var point in points)
            {
                var location = new Location(point.Latitude, point.Longitude);
                
                // Add to polyline trail
                polyline.Geopath.Add(location);

                // Add an accent circle geometry at every point
                var circle = new Circle
                {
                    Center = location,
                    Radius = Distance.FromMeters(15), 
                    StrokeColor = Colors.White,
                    StrokeWidth = 2,
                    FillColor = Color.FromArgb("#007AFF") // Solid blue pin/circle
                };
                
                TrackerMap.MapElements.Add(circle);
            }

            // Finally, add the polyline itself
            TrackerMap.MapElements.Add(polyline);
        }
    }
}
