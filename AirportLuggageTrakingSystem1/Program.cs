using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AirportLuggageTrakingSystem1
{
    class Program
    {
        // In-memory store so the app runs immediately in Antigravity IDE without SQL Server
        static readonly List<Luggage> LuggageList = new List<Luggage>
        {
            new Luggage
            {
                LuggageId = 101,
                TagNumber = "TAG-101",
                PassengerName = "Rahul Sharma",
                FlightNo = "AI-202",
                SourcePlace = "Bangalore",
                Destination = "Delhi",
                WeightKg = 18.5m,
                Status = "Checked-In",
                Email = "rahul@gmail.com",
                AddedDate = DateTime.Today
            },
            new Luggage
            {
                LuggageId = 102,
                TagNumber = "TAG-102",
                PassengerName = "Priya Nair",
                FlightNo = "6E-405",
                SourcePlace = "Mumbai",
                Destination = "Goa",
                WeightKg = 12.0m,
                Status = "In-Transit",
                Email = "priya@gmail.com",
                AddedDate = DateTime.Today
            }
        };

        // 1. LUGGAGE ID
        static int ReadLuggageId()
        {
            while (true)
            {
                Console.Write("Enter the LuggageId: ");
                if (!int.TryParse(Console.ReadLine(), out int lid) || lid <= 0)
                {
                    Console.WriteLine("Enter a valid LuggageId (positive number).");
                    continue;
                }
                return lid;
            }
        }

        // 2. TAG NUMBER = Only TAG-101 format
        static string ReadTagNumber()
        {
            while (true)
            {
                Console.Write("TagNumber (TAG-101): ");
                string tagNumber = (Console.ReadLine() ?? string.Empty).Trim().ToUpper();
                if (string.IsNullOrEmpty(tagNumber))
                {
                    Console.WriteLine("NULL NOT ALLOWED!");
                    continue;
                }
                if (!Regex.IsMatch(tagNumber, @"^TAG-\d{3}$"))
                {
                    Console.WriteLine("ERROR: Invalid TagNumber!");
                    Console.WriteLine("Format: TAG-001");
                    continue;
                }
                return tagNumber;
            }
        }

        // 3. PASSENGER NAME = Only alphabets (3-30 chars)
        static string ReadPassengerName()
        {
            while (true)
            {
                Console.Write("PassengerName (Only Alphabets): ");
                string passengerName = (Console.ReadLine() ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(passengerName))
                {
                    Console.WriteLine("NULL NOT ALLOWED! Name is required.");
                    continue;
                }
                if (!Regex.IsMatch(passengerName, @"^[a-zA-Z ]{3,30}$"))
                {
                    Console.WriteLine("WRONG! Name must contain only alphabets (3-30 letters). No numbers.");
                    continue;
                }
                return passengerName;
            }
        }

        // 4. FLIGHT NO = Only Airport Flight Numbers
        static string ReadFlightNo()
        {
            while (true)
            {
                Console.Write("Enter FlightNo (AI/6E/UK/SG-202): ");
                string flightNo = (Console.ReadLine() ?? string.Empty).Trim().ToUpper();
                if (!Regex.IsMatch(flightNo, @"^(AI|6E|UK|SG)-\d{3}$"))
                {
                    Console.WriteLine(">> ERROR: Must be AI-202 format!");
                    continue;
                }
                return flightNo;
            }
        }

        // 5 & 6. SOURCE / DESTINATION = Only City Names
        static string ReadCity(string field)
        {
            string[] cities = { "Bangalore", "Delhi", "Mumbai", "Hyderabad", "Chennai", "Kolkata", "Goa" };

            while (true)
            {
                Console.Write($"{field} ({string.Join("/", cities)}): ");
                string city = (Console.ReadLine() ?? string.Empty).Trim();

                if (string.IsNullOrWhiteSpace(city))
                {
                    Console.WriteLine("NULL NOT ALLOWED!");
                    continue;
                }

                string match = cities.FirstOrDefault(
                    c => c.Equals(city, StringComparison.OrdinalIgnoreCase));

                if (match != null)
                {
                    return match;
                }

                Console.WriteLine($"WRONG! {field} must be a city from the list.");
            }
        }

        // 7. WEIGHT = Only 0-50 kg
        static decimal ReadWeight()
        {
            while (true)
            {
                Console.Write("Enter the WeightKg (max 50): ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal wkg) || wkg <= 0 || wkg > 50)
                {
                    Console.WriteLine(">> ERROR: Weight must be between 0 and 50 only!");
                    continue;
                }
                return wkg;
            }
        }

        // 8. STATUS
        static string ReadStatus()
        {
            string[] statusList = { "Checked-In", "In-Transit", "Arrived", "Lost", "Claimed", "Delivered" };

            while (true)
            {
                Console.Write($"Enter Status ({string.Join("/", statusList)}): ");
                string status = (Console.ReadLine() ?? string.Empty).Trim();

                string match = statusList.FirstOrDefault(
                    s => s.Equals(status, StringComparison.OrdinalIgnoreCase));

                if (match != null)
                {
                    return match;
                }

                Console.WriteLine("WRONG! Status must be from the list only.");
            }
        }

        // 9. EMAIL = Must be Email Format
        static string ReadEmail()
        {
            while (true)
            {
                Console.Write("Enter Email: ");
                string email = (Console.ReadLine() ?? string.Empty).Trim();
                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    Console.WriteLine(">> ERROR: Email format must be like abc@gmail.com!");
                    continue;
                }
                return email;
            }
        }

        // 10. DATE = Must be Date Format
        static DateTime ReadDate()
        {
            while (true)
            {
                Console.Write("Enter AddedDate (yyyy-MM-dd): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime addedDate))
                {
                    Console.WriteLine(">> ERROR: Invalid Date!");
                    continue;
                }
                return addedDate;
            }
        }

        static Luggage ReadInput()
        {
            Luggage l = new Luggage();
            l.LuggageId = ReadLuggageId();
            l.TagNumber = ReadTagNumber();
            l.PassengerName = ReadPassengerName();
            l.FlightNo = ReadFlightNo();
            l.SourcePlace = ReadCity("SourcePlace");

            while (true)
            {
                string destination = ReadCity("Destination");
                if (destination.Equals(l.SourcePlace, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(">> ERROR: Destination cannot be the same as SourcePlace!");
                    continue;
                }
                l.Destination = destination;
                break;
            }

            l.WeightKg = ReadWeight();
            l.Status = ReadStatus();
            l.Email = ReadEmail();
            l.AddedDate = ReadDate();
            return l;
        }

        static void Main(string[] args)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\n===== AIRPORT LUGGAGE TRACKING SYSTEM =====");
                    Console.WriteLine("1. Add Details");
                    Console.WriteLine("2. Modify Details");
                    Console.WriteLine("3. Delete Details");
                    Console.WriteLine("4. Display Details");
                    Console.WriteLine("5. Exit");
                    Console.Write("Enter Your Choice (1-5): ");

                    if (!int.TryParse(Console.ReadLine(), out int choice))
                    {
                        Console.WriteLine("Error: Enter numbers only for choice.");
                        continue;
                    }

                    switch (choice)
                    {
                        case 1:
                            AddDetails();
                            break;
                        case 2:
                            ModifyDetails();
                            break;
                        case 3:
                            DeleteDetails();
                            break;
                        case 4:
                            DisplayDetails();
                            break;
                        case 5:
                            if (Exit())
                                return;
                            break;
                        default:
                            Console.WriteLine("Invalid choice! Enter 1 to 5.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }

                Console.WriteLine("\nPress Enter to continue to main menu...");
                Console.ReadLine();
            }
        }

        static void AddDetails()
        {
            Luggage l = ReadInput();

            if (LuggageList.Any(x => x.LuggageId == l.LuggageId))
            {
                Console.WriteLine($"Insert failed: LuggageId {l.LuggageId} already exists.");
                return;
            }

            LuggageList.Add(l);
            Console.WriteLine("Added Successfully!");
        }

        static void ModifyDetails()
        {
            Luggage l = ReadInput();

            Luggage existing = LuggageList.FirstOrDefault(x => x.LuggageId == l.LuggageId);
            if (existing == null)
            {
                Console.WriteLine("No record found with that LuggageId.");
                return;
            }

            existing.TagNumber = l.TagNumber;
            existing.PassengerName = l.PassengerName;
            existing.FlightNo = l.FlightNo;
            existing.SourcePlace = l.SourcePlace;
            existing.Destination = l.Destination;
            existing.WeightKg = l.WeightKg;
            existing.Status = l.Status;
            existing.Email = l.Email;
            existing.AddedDate = l.AddedDate;

            Console.WriteLine("Modified Successfully!");
        }

        static void DeleteDetails()
        {
            Console.WriteLine("--- Delete Luggage (after Delivered) ---");
            int id = ReadLuggageId();

            Luggage existing = LuggageList.FirstOrDefault(x => x.LuggageId == id);
            if (existing == null)
            {
                Console.WriteLine("No record found with that LuggageId.");
                return;
            }

            LuggageList.Remove(existing);
            Console.WriteLine("Deleted Successfully!");
        }

        static void DisplayDetails()
        {
            Console.WriteLine("\n--- Display Details ---");

            if (LuggageList.Count == 0)
            {
                Console.WriteLine("No luggage details found.");
                return;
            }

            foreach (Luggage l in LuggageList)
            {
                Console.WriteLine("----------------------------------");
                Console.WriteLine("LuggageId     : " + l.LuggageId);
                Console.WriteLine("TagNumber     : " + l.TagNumber);
                Console.WriteLine("PassengerName : " + l.PassengerName);
                Console.WriteLine("FlightNo      : " + l.FlightNo);
                Console.WriteLine("SourcePlace   : " + l.SourcePlace);
                Console.WriteLine("Destination   : " + l.Destination);
                Console.WriteLine("WeightKg      : " + l.WeightKg);
                Console.WriteLine("Status        : " + l.Status);
                Console.WriteLine("Email         : " + l.Email);
                Console.WriteLine("AddedDate     : " + l.AddedDate.ToString("yyyy-MM-dd"));
            }

            Console.WriteLine("----------------------------------");
            Console.WriteLine("Displayed Successfully!");
        }

        static bool Exit()
        {
            Console.Write("Are you sure you want to exit? (y/n): ");
            string confirm = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
            if (confirm == "y" || confirm == "yes")
            {
                Console.WriteLine("Exiting... Thank you so much!");
                return true;
            }

            Console.WriteLine("Exit cancelled. Returning to menu...");
            return false;
        }
    }

    public class Luggage
    {
        public int LuggageId { get; set; }
        public string TagNumber { get; set; }
        public string PassengerName { get; set; }
        public string FlightNo { get; set; }
        public string SourcePlace { get; set; }
        public string Destination { get; set; }
        public decimal WeightKg { get; set; }
        public string Status { get; set; }
        public string Email { get; set; }
        public DateTime AddedDate { get; set; }
    }
}
