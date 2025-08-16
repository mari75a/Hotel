using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel
{
    internal class Customer
    {

        public string Name { get; set; }
        public DateTime CheckInDate { get; set; }
        public string RoomType { get; set; }

        public double BarLongueCharge { get; set; }
        public double RestaurantCharge { get; set; }
        public double WellnessCharge { get ; set ;}

        public double AirportPickupCharge { get; set; }
        
        public double NetPrice { get; set; }

        

    }
}
