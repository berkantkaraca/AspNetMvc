using Newtonsoft.Json;

namespace MVC_Identity.SessionHelpers
{
    public static class SessionHelper
    {
        //Set - SerializeJson
        public static void SetJsonProduct(this ISession _session, string _key, object _value)
        {
            //object tip öncelikle json formatına dönüştürülür. SerializeJson
            var jsonFormat = JsonConvert.SerializeObject(_value);
            _session.SetString(_key, jsonFormat);
        }

        //Get - DeSerializeJson
        public static T GetProductFromJson<T>(this ISession _session, string _key)
        {
            var result = _session.GetString(_key);

            if (result == null)
                return default(T);
            else
            {
                var deserialize = JsonConvert.DeserializeObject<T>(result);
                return deserialize;
            }
        }
    }
}
