namespace HotelBookingSystem.Common;
public class Guest : IEntity
{
    //properties
    public Guid Id { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }

    // constructor
    public Guest(string fullName, string phoneNumber, string email)
    {
        Id = Guid.NewGuid();
        FullName = fullName;
        PhoneNumber = phoneNumber;
        Email = email;
    }

    // methods
    public string GetGuestInfo()
    {
        return $"{FullName}, phone: {PhoneNumber}, email: {Email}";
    }

    public override string ToString()
    {
        return $"Guest: {FullName}, phone: {PhoneNumber}, email: {Email}";
    }
}