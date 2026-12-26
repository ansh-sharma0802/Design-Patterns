namespace Structural
{
    interface IDatabaseService
    {
        string Query(string sql);
    }

    class RealDatabaseService : IDatabaseService
    {
        public string Query(string sql)
        {
            Console.WriteLine($"RealDatabase: Executing Query: {sql}");
            Thread.Sleep(10000);
            return $"Result for [{sql}]";
        }
    }

    class CachingDatabaseProxy : IDatabaseService
    {
        private readonly RealDatabaseService _realDatabaseService = new();
        private readonly Dictionary<string, string> cache = [];

        public string Query(string sql)
        {
            if(cache.TryGetValue(sql, out string? value))
            {
                Console.WriteLine($"CachingProxy: Cache HIT for {sql}");
                return value ;
            }

            Console.WriteLine($"CachingProxy: Cache MISS for {sql}");
            string result = _realDatabaseService.Query(sql);
            cache.Add(sql, result);
            return result ;
        }

        public void ClearCache()
        {
            Console.WriteLine("CachingProxy: Cache cleared.");
            cache.Clear();
        }
    }

    //class Proxy
    //{
    //    static void Main()
    //    {
    //        var db = new CachingDatabaseProxy();

    //        Console.WriteLine("--- First query (cache miss) ---");
    //        Console.WriteLine(db.Query("SELECT * FROM users"));

    //        Console.WriteLine("\n--- Same query again (cache hit) ---");
    //        Console.WriteLine(db.Query("SELECT * FROM users"));

    //        Console.WriteLine("\n--- Different query (cache miss) ---");
    //        Console.WriteLine(db.Query("SELECT * FROM orders WHERE status = 'pending'"));

    //        Console.WriteLine("\n--- Clear cache and retry ---");
    //        db.ClearCache();
    //        Console.WriteLine(db.Query("SELECT * FROM users"));
    //    }
    //}
}
