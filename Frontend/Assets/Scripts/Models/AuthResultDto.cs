using System;

namespace ThreeDEducation.Models
{
    [Serializable]
    public class AuthResultDto
    {
        public string AccessToken;
        public string RefreshToken;
        public DateTime ExpiresAt;
    }
}
