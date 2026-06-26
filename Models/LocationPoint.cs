using System;
using SQLite;

namespace LocationTracker.Models
{
    [Table("LocationPoints")]
    public class LocationPoint
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public double Latitude { get; set; }

        [Indexed]
        public double Longitude { get; set; }

        public DateTime Timestamp { get; set; }
    }
}
