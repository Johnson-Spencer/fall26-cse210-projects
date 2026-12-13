
public class OutdoorGathering : Event
{

private string _weatherStatement;

public OutdoorGathering(string title, string description, string date, string time,
                        Address address, string weatherStatement)
    : base(title, description, date, time, address)
{
    _weatherStatement = weatherStatement;
}

public override string GetFullDetails()
{
    return GetStandardDetails() + "\n" +
           $"Event Type: Outdoor Gathering\n" +
           $"Weather: {_weatherStatement}";
}

public override string GetShortDescription()
{
    return $"Event Type: Outdoor Gathering\n" +
           base.GetShortDescription();
}



}
