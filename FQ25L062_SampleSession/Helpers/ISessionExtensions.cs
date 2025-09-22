using System.Text.Json;

namespace FQ25L062_SampleSession.Helpers
{
    public static class ISessionExtensions
    {
        public static void SetGuid(this ISession session, string key, Guid guid)
        {
            session.SetString(key, guid.ToString());
        }

        public static Guid? GetGuid(this ISession session, string key)
        {
            if (!session.Keys.Contains(key))
                return null;

            string? value = session.GetString(key);

            if(value is null)
                return null;

            return new Guid(value);
        }

        public static void Set<T>(this ISession session, string key, T value)
            where T : class
        {
            ArgumentNullException.ThrowIfNull(value);
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T? Get<T>(this ISession session, string key)
            where T : class
        {
            if(!session.Keys.Contains(key))
                return null;

            string? value = session.GetString(key);

            if(value is null)
                return null;

            return JsonSerializer.Deserialize<T>(value, 
                new JsonSerializerOptions() { 
                    PropertyNameCaseInsensitive = true });
        }
    }
}
