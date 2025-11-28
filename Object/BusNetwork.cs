using System;
using System.Collections.Generic;
using System.Text;

namespace BusNet.Object
{
    public class BusNetwork
    {
        private List<BusStop> stops;
        private List<Service> services;

        public BusNetwork()
        {
            this.stops = new List<BusStop>();
            this.services = new List<Service>();
        }

        public void addStop(BusStop stop)
        {
            if (stop != null)
            {
                stops.Add(stop);
            }
        }

        public void addRoute(Service service)
        {
            if (service != null)
            {
                services.Add(service);
            }
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== Edinburgh Bus Network ===");
            sb.AppendLine($"Total Bus Stops: {stops.Count}");
            sb.AppendLine($"Total Services: {services.Count}");
            sb.AppendLine();
            
            sb.AppendLine("Services:");
            foreach (var service in services)
            {
                sb.AppendLine(service.ToString());
                sb.AppendLine();
            }
            
            return sb.ToString();
        }
    }
}