using System;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class UserDto
    {
        public int Id;
        public string FirstName;
        public string LastName;
        public string Email;
        public string Role;
        public DateTime CreatedAt;
    }
}
