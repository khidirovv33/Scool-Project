using System;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class RegisterRequest
    {
        public string FirstName;
        public string LastName;
        public string Email;
        public string Password;
    }

    [Serializable]
    public class LoginRequest
    {
        public string Email;
        public string Password;
    }

    [Serializable]
    public class RefreshRequest
    {
        public string RefreshToken;
    }
}
