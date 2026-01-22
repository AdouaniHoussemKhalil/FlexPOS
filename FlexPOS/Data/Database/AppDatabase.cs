using FlexPOS.Core.Entites;
using SQLite;

namespace FlexPOS.Data.Database
{
    public class AppDatabase
    {
        public SQLiteConnection Connection { get; }

        public AppDatabase(string dbPath)
        {
            Connection = new SQLiteConnection(dbPath);

            Connection.CreateTable<Tenant>();
            Connection.CreateTable<Product>();
            Connection.CreateTable<POS>();
            Connection.CreateTable<POSSession>();
            Connection.CreateTable<PromotionCode>();
            Connection.CreateTable<ProductOption>();
            Connection.CreateTable<TaxRule>();
            Connection.CreateTable<Server>();
            Connection.CreateTable<Order>();
            Connection.CreateTable<OrderItem>();
        }
    }
}
