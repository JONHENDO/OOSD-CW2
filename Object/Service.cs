using System;
using System.Collections.Generic;
using System.Text;

namespace BusNet.Object
{
    public class Service
    {
        private string serviceID;
        private string operatorName;
        private string destination;
        private List<BusStop> stops;

        public Service(string serviceID, string operatorName, string destination)
        {
            this.serviceID = serviceID;
            this.operatorName = operatorName;
            this.destination = destination;
            this.stops = new List<BusStop>();
        }

        public void addStop(BusStop stop)
        {
            if (stop != null)
            {
                stops.Add(stop);
            }
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Service {serviceID} ({operatorName}) to {destination}");
            sb.AppendLine($"  Number of stops: {stops.Count}");
            foreach (var stop in stops)
            {
                sb.AppendLine($"    - {stop.ToString()}");
            }
            return sb.ToString();
        }
    }
}