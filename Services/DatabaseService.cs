using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using SQLite;
using LocationTracker.Models;

namespace LocationTracker.Services
{
    /// <summary>
    /// Service to handle local SQLite database operations for storing location data.
    /// </summary>
    public class DatabaseService : IAsyncDisposable
    {
        private SQLiteAsyncConnection _database;
        private bool _initialized = false;

        /// <summary>
        /// Initializes the database connection and creates the table if it doesn't exist.
        /// </summary>
        private async Task InitAsync()
        {
            if (_initialized)
                return;

            // Set up the path to the local database file
            string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LocationTracker.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            
            // Create the table based on our LocationPoint model
            await _database.CreateTableAsync<LocationPoint>();
            _initialized = true;
        }

        /// <summary>
        /// Saves a new location point to the database.
        /// </summary>
        /// <param name="point">The location coordinate to save</param>
        public async Task SaveLocationAsync(LocationPoint point)
        {
            await InitAsync();
            await _database.InsertAsync(point);
        }

        /// <summary>
        /// Retrieves all saved locations from the database, ordered by time.
        /// </summary>
        /// <returns>A list of location points</returns>
        public async Task<List<LocationPoint>> GetAllLocationsAsync()
        {
            await InitAsync();
            return await _database.Table<LocationPoint>().OrderBy(p => p.Timestamp).ToListAsync();
        }

        /// <summary>
        /// Cleans up the database connection when the service is disposed.
        /// </summary>
        public async ValueTask DisposeAsync()
        {
            if (_database != null)
            {
                await _database.CloseAsync();
                _database = null;
            }
        }
    }
}
