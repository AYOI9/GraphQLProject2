using Faker;
using GraphQLProject.DataAccess.Entity;

namespace GraphQLProject.DataAccess.Data
{
    public static class DataSeeder
    {
        public static void SeedData(SampleAppDbContext db)
        {
            var rnd = new Random();

            if (!db.Product.Any())
            {
                for (int i = 0; i < 12; i++)
                {
                    var price = Math.Round((decimal)(rnd.NextDouble() * 1900.0 + 100.0), 2);
                    var prod = new Product
                    {
                        Name = $"{Lorem.Sentence().Replace(".", "").Trim()}",
                        UnitPrice = price,
                        MinStock = rnd.Next(20, 80)
                    };
                    db.Product.Add(prod);
                }
                db.SaveChanges();
            }

            if (!db.Movement.Any())
            {
                var products = db.Product.ToList();

                var suppliers = new List<string> { "ООО Альфа", "ООО Бета", "ИП Снаб", "СкладСервис", "Поставщик-Групп" };
                var storekeepers = new List<string> { Name.FullName(), Name.FullName(), Name.FullName() };

                foreach (var p in products)
                {
                    int onHand = 0;

                    // Поступления
                    for (int k = 0; k < 3; k++)
                    {
                        int qty = rnd.Next(30, 150);
                        var movIn = new Movement
                        {
                            MovementDate = DateTime.Today.AddDays(-rnd.Next(60, 180)),
                            Type = "IN",
                            Quantity = qty,
                            UnitPrice = p.UnitPrice,
                            ProductId = p.ProductId,
                            SupplierName = suppliers[rnd.Next(suppliers.Count)],
                            StorekeeperName = storekeepers[rnd.Next(storekeepers.Count)]
                        };
                        db.Movement.Add(movIn);
                        onHand += qty;
                    }

                    // Выдачи (не уходим в минус)
                    int outCount = rnd.Next(1, 4);
                    for (int k = 0; k < outCount; k++)
                    {
                        if (onHand <= 0) break;

                        int maxQty = Math.Max(1, onHand / 2);
                        int qty = rnd.Next(1, maxQty + 1);
                        qty = Math.Min(qty, onHand);

                        var movOut = new Movement
                        {
                            MovementDate = DateTime.Today.AddDays(-rnd.Next(1, 90)),
                            Type = "OUT",
                            Quantity = qty,
                            UnitPrice = p.UnitPrice,
                            ProductId = p.ProductId,
                            RecipientName = Name.FullName(),
                            RecipientPassport = $"{(char)rnd.Next('A', 'Z')}{(char)rnd.Next('A', 'Z')}{rnd.Next(100000, 999999)}",
                            RecipientAddress = Faker.Address.StreetAddress(),
                            RecipientPhone = $"+7{rnd.Next(900000000, 999999999)}",
                            RecipientEmail = Faker.Internet.Email(),
                            StorekeeperName = storekeepers[rnd.Next(storekeepers.Count)]
                        };
                        db.Movement.Add(movOut);
                        onHand -= qty;
                    }
                }

                db.SaveChanges();
            }
        }
    }
}