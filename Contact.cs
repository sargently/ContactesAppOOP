//Gabriela A. Ramirez, 2025-0993

namespace ContactesApp
{
    public class Contact
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public bool IsBestFriend { get; set; }

        public Contact(int id, string name, string lastName, string phone, string address, string email, int age, bool isBestFriend)
        {
            Id = id;
            Name = name;
            LastName = lastName;
            Phone = phone;
            Address = address;
            Email = email;
            Age = age;
            IsBestFriend = isBestFriend;
        }
    }
}