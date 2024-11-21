using MongoDB.Driver;

namespace Password_Manager.Library
{
    public class Database
    {
        public static MongoClient Client { get; set; }
        private static readonly string connectionString =
            "mongodb+srv://danielwarpechowski:sDEDBIrmr41ZP7q5@invoiceapp-cluster.pbruo.mongodb.net/invoiceapp-db";

        public static IMongoDatabase Connect()
        {
            Client = new MongoClient(connectionString);
            var database = Client.GetDatabase("invoiceapp-db");

            return database;
        }
    }
}
