public class Farmer
{
    public string Name { get; }
    public string ContactInfo { get; }

    public Farmer(string name, string contactInfo)
    {
        Name = name;
        ContactInfo = contactInfo;
    }

    public override string ToString()
    {
        return $"{Name} ({ContactInfo})";
    }
}