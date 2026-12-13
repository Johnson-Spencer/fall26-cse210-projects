
using System;

class Program
{
    static void Main(string[] args)
    {
        // Create addresses
        Address lectureAddress = new Address(
            "123 Main Street", "Idaho Falls", "Idaho", "USA", "83401");

        Address receptionAddress = new Address(
            "456 Park Avenue", "Idaho Falls", "Idaho", "USA", "83402");

        Address outdoorAddress = new Address(
            "789 River Road", "Idaho Falls", "Idaho", "USA", "83403");

        // Create a Lecture event
        Lecture lecture = new Lecture(
            "Cybersecurity Conference",
            "Learn about online security and protecting personal information.",
            "December 20, 2026",
            "10:00 AM",
            lectureAddress,
            "John Smith",
            100
        );

        // Create a Reception event
        Reception reception = new Reception(
            "Company Christmas Reception",
            "Join us for an evening of food and networking.",
            "December 22, 2026",
            "6:00 PM",
            receptionAddress,
            "rsvp@company.com"
        );

        // Create an Outdoor Gathering event
        OutdoorGathering outdoor = new OutdoorGathering(
            "Community Picnic",
            "Enjoy food, games, and activities with the community.",
            "December 27, 2026",
            "12:00 PM",
            outdoorAddress,
            "Cloudy skies with temperatures around 65 degrees."
        );

        // Put all events into a list
        List<Event> events = new List<Event>
        {
            lecture,
            reception,
            outdoor
        };

        // Display marketing messages for each event
        foreach (Event eventItem in events)
        {
            Console.WriteLine("==============================");
            Console.WriteLine("STANDARD DETAILS");
            Console.WriteLine(eventItem.GetStandardDetails());

            Console.WriteLine("\nFULL DETAILS");
            Console.WriteLine(eventItem.GetFullDetails());

            Console.WriteLine("\nSHORT DESCRIPTION");
            Console.WriteLine(eventItem.GetShortDescription());

            Console.WriteLine();
        }
    }
}
