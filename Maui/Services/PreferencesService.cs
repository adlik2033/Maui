namespace Maui.Services
{
    public static class PreferencesService
    {
        private const string AccessTokenKey = "access_token";
        private const string RefreshTokenKey = "refresh_token";
        private const string UserIdKey = "user_id";
        private const string UserLoginKey = "user_login";
        private const string UserRoleKey = "user_role";
        private const string ApiBaseUrlKey = "api_base_url";

        public static string ApiBaseUrl
        {
            get => Preferences.Get(ApiBaseUrlKey, "https://localhost:7243/api");
            set => Preferences.Set(ApiBaseUrlKey, value);
        }

        public static string AccessToken
        {
            get => Preferences.Get(AccessTokenKey, string.Empty);
            set => Preferences.Set(AccessTokenKey, value);
        }

        public static string RefreshToken
        {
            get => Preferences.Get(RefreshTokenKey, string.Empty);
            set => Preferences.Set(RefreshTokenKey, value);
        }

        public static int UserId
        {
            get => Preferences.Get(UserIdKey, 0);
            set => Preferences.Set(UserIdKey, value);
        }

        public static string UserLogin
        {
            get => Preferences.Get(UserLoginKey, string.Empty);
            set => Preferences.Set(UserLoginKey, value);
        }

        public static string UserRole
        {
            get => Preferences.Get(UserRoleKey, string.Empty);
            set => Preferences.Set(UserRoleKey, value);
        }

        public static bool IsLoggedIn => !string.IsNullOrEmpty(AccessToken);

        public static bool IsAdmin => UserRole == "Admin";
        public static bool IsManager => UserRole == "Manager" || IsAdmin;
        public static bool IsUser => UserRole == "User" || IsManager;

        public static void ClearUserData()
        {
            Preferences.Remove(AccessTokenKey);
            Preferences.Remove(RefreshTokenKey);
            Preferences.Remove(UserIdKey);
            Preferences.Remove(UserLoginKey);
            Preferences.Remove(UserRoleKey);
        }
    }
}