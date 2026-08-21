using System;
using System.Globalization;
using ThreeDEducation.Models;
using UnityEngine;

namespace ThreeDEducation.Services
{
    /// <summary>Хранение JWT access/refresh токенов между запусками (PlayerPrefs — без шифрования, достаточно для MVP).</summary>
    public static class TokenStore
    {
        private const string AccessTokenKey = "auth.accessToken";
        private const string RefreshTokenKey = "auth.refreshToken";
        private const string ExpiresAtKey = "auth.expiresAt";

        public static void Save(AuthResultDto result)
        {
            PlayerPrefs.SetString(AccessTokenKey, result.AccessToken);
            PlayerPrefs.SetString(RefreshTokenKey, result.RefreshToken);
            PlayerPrefs.SetString(ExpiresAtKey, result.ExpiresAt.ToString("O", CultureInfo.InvariantCulture));
            PlayerPrefs.Save();
        }

        public static string GetAccessToken() => PlayerPrefs.GetString(AccessTokenKey, null);

        public static string GetRefreshToken() => PlayerPrefs.GetString(RefreshTokenKey, null);

        public static DateTime? GetExpiresAt()
        {
            var raw = PlayerPrefs.GetString(ExpiresAtKey, null);
            if (string.IsNullOrEmpty(raw))
            {
                return null;
            }

            return DateTime.Parse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        }

        public static bool HasTokens() => !string.IsNullOrEmpty(GetAccessToken()) && !string.IsNullOrEmpty(GetRefreshToken());

        public static void Clear()
        {
            PlayerPrefs.DeleteKey(AccessTokenKey);
            PlayerPrefs.DeleteKey(RefreshTokenKey);
            PlayerPrefs.DeleteKey(ExpiresAtKey);
            PlayerPrefs.Save();
        }
    }
}
