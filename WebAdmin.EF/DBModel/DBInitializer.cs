namespace WebAdmin.EF
{
    public static class DBInitializer
    {
        public static void Initialize(DatabaseContext context)
        {
            bool created = context.Database.EnsureCreated();
            //TODO: Seed data to database - write method 
            //SeederDataDB.Seed(context);
            //Console.WriteLine("Seeding done");
        }
    }
}
