
using System;


public class Address
{
    private string _street;
    private string _city;
    private string _state;
    private string _country;

    public Address(string street, string city, string state, string country)
    {
        _street = street;
        _city = city;
        _state = state;
        _country = country;
    }

    public string GetAddress()
    {
        return $"{_street}, {_city}, {_state}, {_country}";
    }
}


public class Event
{
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private Address _address;

    public Event(string title, string description, string date,
                 string time, Address address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    public string GetStandardDetails()
    {
        return $"Title: {_title}\n" +
               $"Description: {_description}\n" +
               $"Date: {_date}\n" +
               $"Time: {_time}\n" +
               $"Address: {_address.GetAddress()}";
    }

    public virtual string GetFullDetails()
    {
        return GetStandardDetails();
    }

    public virtual string GetShortDescription()
    {
        return $"Event Type: General\n" +
               $"Title: {_title}\n" +
               $"Date: {_date}";
    }
}


public class Lecture : Event
{
    private string _speaker;
    private int _capacity;

    public Lecture(string title, string description, string date,
                   string time, Address address, string speaker, int capacity)
        : base(title, description, date, time, address)
    {
        _speaker = speaker;
        _capacity = capacity;
    }

    public override string GetFullDetails()
    {
        return base.GetStandardDetails() + "\n" +
               "Event Type: Lecture\n" +
               $"Speaker: {_speaker}\n" +
               $"Capacity: {_capacity}";
    }

    public override string GetShortDescription()
    {
        return "Event Type: Lecture\n" +
               base.GetShortDescription();
    }
}


public class Reception : Event
{
    private string _rsvpEmail;

    public Reception(string title, string description, string date,
                     string time, Address address, string rsvpEmail)
        : base(title, description, date, time, address)
    {
        _rsvpEmail = rsvpEmail;
    }

    public override string GetFullDetails()
    {
        return base.GetStandardDetails() + "\n" +
               "Event Type: Reception\n" +
               $"RSVP Email: {_rsvpEmail}";
    }

    public override string GetShortDescription()
    {
        return "Event Type: Reception\n" +
               base.GetShortDescription();
    }
}


public class OutdoorGathering : Event
{
    private string _weather;

    public OutdoorGathering(string title, string description, string date,
                            string time, Address address, string weather)
        : base(title, description, date, time, address)
    {
        _weather = weather;
    }

    public override string GetFullDetails()
    {
        return base.GetStandardDetails() + "\n" +
               "Event Type: Outdoor Gathering\n" +
               $"Weather Forecast: {_weather}";
    }

    public override string GetShortDescription()
    {
        return "Event Type: Outdoor Gathering\n" +
               base.GetShortDescription();
    }
}


class Program
{
    static void Main(string[] args)
    {
        // Create addresses
        Address lectureAddress = new Address(
            "123 Main Street", "New York", "NY", "USA");

        Address receptionAddress = new Address(
            "456 Oak Avenue", "Los Angeles", "CA", "USA");

        Address outdoorAddress = new Address(
            "789 Park Road", "Chicago", "IL", "USA");

        // Create events
        Lecture lecture = new Lecture(
            "Technology Conference",
            "A discussion about the future of technology.",
            "December 20, 2026",
            "10:00 AM",
            lectureAddress,
            "John Smith",
            150);

        Reception reception = new Reception(
            "Company Holiday Party",
            "Join us for an evening of food and celebration.",
            "December 22, 2026",
            "6:00 PM",
            receptionAddress,
            "rsvp@company.com");

        OutdoorGathering outdoor = new OutdoorGathering(
            "Summer Festival",
            "An outdoor festival with games and live music.",
            "December 25, 2026",
            "2:00 PM",
            outdoorAddress,
            "Sunny with a high of 75 degrees.");

        // Store all events in an Event array
        Event[] events = { lecture, reception, outdoor };

        // Generate marketing messages for each event
        foreach (Event eventItem in events)
        {
            Console.WriteLine("\n==============================");
            Console.WriteLine("STANDARD DETAILS");
            Console.WriteLine("==============================");
            Console.WriteLine(eventItem.GetStandardDetails());

            Console.WriteLine("\n==============================");
            Console.WriteLine("FULL DETAILS");
            Console.WriteLine("==============================");
            Console.WriteLine(eventItem.GetFullDetails());

            Console.WriteLine("\n==============================");
            Console.WriteLine("SHORT DESCRIPTION");
            Console.WriteLine("==============================");
            Console.WriteLine(eventItem.GetShortDescription());
        }
    }
}
