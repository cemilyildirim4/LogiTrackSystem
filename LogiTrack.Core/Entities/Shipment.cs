using LogiTrack.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogiTrack.Core.Entities
{
    public class Shipment
    {
        public int Id { get; set; }
        public int DriverId { get; set; }
        public string Destination { get; set; }
        public decimal Weight { get; set; }
        public ShipmentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public Driver Driver { get; set; }
    }
}
