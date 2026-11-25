public class Address
{
    private string _streetAddress;
    private string _city;
    private string _province;
    private string _country;

    public Address(string streetAddress, string city, string province, string country)
    {
        _streetAddress = streetAddress;
        _city = city;
        _province = province;
        _country = country;
    }

    public bool IsInUsa()
    {
        return _country.ToUpper() == "USA";
    }
    
    public string GetFullAddress()
    {
        return $"{_streetAddress}\n{_city}, {_province}\n{_country}";
    }
}