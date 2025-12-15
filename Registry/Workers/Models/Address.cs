namespace Registry.Workers.Models;

public class Address
{
    public string StreetName { get; }
    public int StreetNumber { get; }
    public int HouseNumber { get; }
    public string City { get; }

	public Address(string streetName = "Default street", int streetNumber = 1, int houseNumber = 1, string city = "Default city")
	{
		StreetName = streetName;
		StreetNumber = streetNumber;
		HouseNumber = houseNumber;
		City = city;
	}
}