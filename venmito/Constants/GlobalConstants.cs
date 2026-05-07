namespace venmito.Constants;

public static class GlobalConstants
{
    public const string JSON_FILE_PATH = "Data\\Transformed\\VenmitoDatabase.json";
    public const string EMAIL_REGEX_PATTERN = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
}

public static class ConfigurationConstants
{
    public const string VENMITO_DEV_CONNECTION_STRING_KEY_NAME = "venmito-dev";
}

public static class AuthConstants
{
    public const string JWT_ISSUER = "venmito";
    public const string JWT_AUDIENCE = "venmito-api";
    public const string JWT_SECRET_CONFIG_KEY = "Jwt:Secret";
    public const string ALLOWED_EMAIL = "hmelendezyambo@hotmail.com";
    public const string ALLOWED_DOMAIN = "xtillion";
}

public static class SessionConstants
{
    public const string UserEmailKey = "UserEmail";
}