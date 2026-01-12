namespace MVC_Identity.Models.Data
{
    public class ConnectionStringData
    {
        public static Dictionary<string, string> ConnectionStrings = new Dictionary<string, string>
        {
            {
                "(localdb)\\MSSQLLocalDB",
                "server=(localdb)\\MSSQLLocalDB;database=IdentityDB;integrated security=true;TrustServerCertificate=true"
            },
            {
                "BKARACA",
                "server=BKARACA\\SQLEXPRESS;database=IdentityDb2;integrated security=true;TrustServerCertificate=true;"
            }
        };

        /// <summary>
        /// Girilen parametreye göre connection string döner.
        /// </summary>
        /// <param name="name">Bilgisayar adı</param>
        /// <returns>Girilen bilgisayar adına göre connection string döner.</returns>
        /// <exception cref="InvalidOperationException">Eğer ConnectionStrings listesinde ilgili bilgisayarın adı girilmediyse bir hata fırlatır.</exception>
        public static string GetConnectionString(string name)
        {
            return ConnectionStrings.TryGetValue(name, out var connectionString)
                ? connectionString
                : throw new InvalidOperationException(
                    $"{name} adındaki cihaz ConnectionStrings listesinde bulunamadı. Data/ConnectionStringData'daki listeye eklemelisiniz."
                  );
        }
    }
}
