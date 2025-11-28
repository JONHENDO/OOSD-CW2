using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _40714077
{
    public class BusStop // defining the BusStop class
    {
        // private fields, encapsulation
        private string id = "";
        private string name = "";
        private double latitude;
        private double longitude;
        private int passengers;

        public void board() // board method, simulates someone getting on the bus
        {
            passengers += 1; // increments passengers by 1
            Console.WriteLine("Someone boarded the bus!");


        }

        public string Id // getting and setting the stop ID
        {
            get { return id; } // read
            set
            {
                if (value != null && value != "0") // checks if ID is not null and not "0"
                {
                    id = value;

                }
            }
        }

        public string Name // getting and setting the name of the stop
        {
            get { return name; } // read
            set
            {
                if (value != null) // checks if name is not null
                {
                    name = value;

                }
            }
        }

        public double Latitude // getting and setting the latitude
        {
            get { return latitude; } // read
            set
            {
                if (value >= 55.8 && value <= 55.9) // checks if latitude is between 55.8 and 55.9
                {
                    latitude = value;

                }
            }
        }

        public double Longitude // getting and setting the longitude
        {
            get { return longitude; } // read
            set
            {
                if (value <= -3 && value >= -3.4) // flip signs because it's negative, checks if longitude is between -3 and -3.4
                {
                    longitude = value;

                }
            }
        }

        public int Passengers // getting and setting the number of passengers
        {
            get { return passengers; } // read
            set
            {
                if (value >= 0 && value <= 999999) // checks if passenger number is between 0 and 999999
                {
                    passengers = value;

                }
            }
        }

        public BusStop(string id, string name, double latitude, double longitude, int passengers) // constructor
        {
            Id = id;
            Name = name;
            Latitude = latitude;
            Longitude = longitude;
            Passengers = passengers;
        }

        class Program // main program class
        {
            static void Main(string[] args)
            {
                // declare variables to hold input values
                string id = "";
                string name = "";
                double latitude = 0;
                double longitude = 0;
                int passengers = 0;

                // ask for stop ID until it's valid
                while (true)
                {

                    try
                    {
                        Console.WriteLine("Enter Stop ID:");
                        id = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(id) || id == "0")
                        {
                            Console.WriteLine("Invalid ID: must not be empty or '0'. Please try again.");
                            continue;
                        }


                        Console.WriteLine("Valid ID entered");
                        break; // valid input, exit loop

                    }
                    catch
                    {
                        Console.WriteLine("Error reading ID. Please try again.");
                    }
                }

                // ask for stop name until it's valid
                while (true)
                {
                    try
                    {
                        Console.WriteLine("Enter Stop Name:");
                        name = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(name))
                        {
                            Console.WriteLine("Invalid Name: cannot be empty. Please try again.");
                            continue;
                        }
                        break; // valid input, exit loop
                    }
                    catch
                    {
                        Console.WriteLine("Error reading Name. Please try again.");
                    }


                }

                // ask for latitude until it's valid
                while (true)
                {
                    try
                    {
                        Console.WriteLine("Enter Latitude (between 55.8 and 55.9):");
                        string latInput = Console.ReadLine();

                        if (!double.TryParse(latInput, out latitude))
                        {
                            Console.WriteLine("Latitude must be a valid number. Please try again.");
                            continue;
                        }
                        if (latitude < 55.8 || latitude > 55.9)
                        {
                            Console.WriteLine("Invalid Latitude: must be between 55.8 and 55.9. Please try again.");
                            continue;
                        }
                        break; // valid input, exit loop
                    }
                    catch
                    {
                        Console.WriteLine("Error reading Latitude. Please try again.");
                    }
                }

                // ask for longitude until it's valid
                while (true)
                {
                    try
                    {
                        Console.WriteLine("Enter Longitude (between -3.4 and -3):");
                        string longInput = Console.ReadLine();

                        if (!double.TryParse(longInput, out longitude))
                        {
                            Console.WriteLine("Longitude must be a valid number. Please try again.");
                            continue;
                        }
                        if (longitude < -3.4 || longitude > -3)
                        {
                            Console.WriteLine("Invalid Longitude: must be between -3.4 and -3. Please try again.");
                            continue;
                        }
                        break; // valid input, exit loop
                    }
                    catch
                    {
                        Console.WriteLine("Error reading Longitude. Please try again.");
                    }
                }

                // ask for number of passengers until it's valid
                while (true)
                {
                    try
                    {
                        Console.WriteLine("Enter number of passengers (0 - 999999):");
                        string passengerInput = Console.ReadLine();

                        if (!int.TryParse(passengerInput, out passengers))
                        {
                            Console.WriteLine("Passengers must be a valid integer. Please try again.");
                            continue;
                        }
                        if (passengers < 0 || passengers > 999999)
                        {
                            Console.WriteLine("Invalid Passengers: must be between 0 and 999999. Please try again.");
                            continue;
                        }
                        break; // valid input, exit loop
                    }
                    catch
                    {
                        Console.WriteLine("Error reading number of passengers. Please try again.");


                    }

                }

                // create a new BusStop object using the user's input
                BusStop stop = new BusStop(id, name, latitude, longitude, passengers);
                stop.board();

                // display the details back to the user
                Console.WriteLine($"\nBus stop ID: {stop.Id}");
                Console.WriteLine($"Bus stop name: {stop.Name}");
                Console.WriteLine($"Bus stop latitude: {stop.Latitude}");
                Console.WriteLine($"Bus stop longitude: {stop.Longitude}");
                Console.WriteLine($"Number of passengers: {stop.Passengers}");

                Console.WriteLine("\nPress any key to exit");
                Console.ReadKey();


            }
        }
    }
}