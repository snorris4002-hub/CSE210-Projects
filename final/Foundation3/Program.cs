using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        Address address1 = new Address(
            "RN33", "Timbuktu",
            "Timbuktu", "Mali");

        Address address2 = new Address(
            "45 corp St", "Oklamhoma City",
            "Oklahoma", "USA");

        Address address3 = new Address(
            "5 Arden Rd SW", "Roanoke",
            "Virginia", "USA");

        Lecture lecture = new Lecture(
            "History of the Mali Empire",
            "Learn the rich history of the Mali Empire.",
            "Febuary 14, 2027",
            "10:30 AM",
            address1,
            "Jerome Jenkins",
            100);

        Reception reception = new Reception(
            "Company Party",
            "Celebrate another good year with the company!",
            "December 30, 2026",
            "5:00 PM",
            address2,
            "GenericC0rp@mail.com");

        OutdoorGathering gathering =
            new OutdoorGathering(
                "Development Team backyard party",
                "Fresh BBQ and lemonade provided!",
                "April 4, 2024",
                "1:00 PM",
                address3,
                "overcast with possible light rain");

        List<Event> events = new List<Event>();

        events.Add(lecture);
        events.Add(reception);
        events.Add(gathering);

        foreach (Event eventItem in events)
        {
            Console.WriteLine("STANDARD DETAILS");
            Console.WriteLine(
                eventItem.GetStandardDetails());

            Console.WriteLine();

            Console.WriteLine("FULL DETAILS");
            Console.WriteLine(
                eventItem.GetFullDetails());

            Console.WriteLine();

            Console.WriteLine("SHORT DESCRIPTION");
            Console.WriteLine(
                eventItem.GetShortDescription());

            Console.WriteLine("------------------------");
        }
    }
}