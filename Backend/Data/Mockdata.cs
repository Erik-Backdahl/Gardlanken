using Backend.Models;
using Maaker.Data;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
public class Mockdata
{
    public MaakerDbContext dbContext;
    public Mockdata(MaakerDbContext DbContext)
    {
        dbContext = DbContext;
    }
    public async Task ClearDatabase()
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            // Order matters — dependents before principals to respect FK constraints
            dbContext.CheckoutItems.RemoveRange(dbContext.CheckoutItems);
            await dbContext.SaveChangesAsync();

            dbContext.Checkouts.RemoveRange(dbContext.Checkouts);
            await dbContext.SaveChangesAsync();

            dbContext.OngoingOrders.RemoveRange(dbContext.OngoingOrders);
            await dbContext.SaveChangesAsync();

            dbContext.FollowPlaceOfBusinesses.RemoveRange(dbContext.FollowPlaceOfBusinesses);
            await dbContext.SaveChangesAsync();

            dbContext.FollowProducers.RemoveRange(dbContext.FollowProducers);
            await dbContext.SaveChangesAsync();

            dbContext.Reviews.RemoveRange(dbContext.Reviews);
            await dbContext.SaveChangesAsync();

            dbContext.MapElements.RemoveRange(dbContext.MapElements);
            await dbContext.SaveChangesAsync();

            dbContext.RekoRings.RemoveRange(dbContext.RekoRings);
            await dbContext.SaveChangesAsync();

            dbContext.Products.RemoveRange(dbContext.Products);
            await dbContext.SaveChangesAsync();

            dbContext.Categories.RemoveRange(dbContext.Categories);
            await dbContext.SaveChangesAsync();

            // Producers before DomainUsers (TPT — Producer rows reference User rows)
            dbContext.Producers.RemoveRange(dbContext.Producers);
            await dbContext.SaveChangesAsync();

            dbContext.DomainUsers.RemoveRange(dbContext.DomainUsers);
            await dbContext.SaveChangesAsync();

            dbContext.ApplicationUsers.RemoveRange(dbContext.ApplicationUsers);
            await dbContext.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw new Exception("Clear failed — all changes rolled back.", ex);
        }
    }
    public async Task CreateMockData()
    {
        if (dbContext.ApplicationUsers.Any(u => u.Email == "erik.lindgren@mail.com")) throw new Exception("Database already seeded");

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            // =========================
            // Categories
            // =========================
            var catVegetables = new Category { Title = "Vegetables" };
            var catFruits = new Category { Title = "Fruits" };
            var catDairy = new Category { Title = "Dairy" };
            var catMeat = new Category { Title = "Meat" };
            var catBakery = new Category { Title = "Bakery" };
            var catHoneyJam = new Category { Title = "Honey & Jam" };
            var catEggs = new Category { Title = "Eggs" };

            dbContext.Categories.AddRange(catVegetables, catFruits, catDairy, catMeat, catBakery, catHoneyJam, catEggs);
            await dbContext.SaveChangesAsync();

            // =========================
            // Producers
            // =========================
            var p1Guid = Guid.NewGuid().ToString();
            var p2Guid = Guid.NewGuid().ToString();
            var p3Guid = Guid.NewGuid().ToString();

            var producer1 = new Producer
            {
                UserGuid = p1Guid,
                DisplayName = "Lindgrens Gård",
                FirstName = "Erik",
                LastName = "Lindgren",
                IntroText = "Vi odlar ekologiska grönsaker på vår familjeägda gård sedan 1987.",
                OptionalUserParameters = new OptionalUserParameters
                {
                    ContactEmail = ["erik@lindgrensgard.se"],
                    PhoneNumber = ["070-123 45 67"],
                    Address = ["Gårdsvägen 12, Dalarna"]
                },
                Checkout = new Checkout { UserGuid = p1Guid }
            };

            var producer2 = new Producer
            {
                UserGuid = p2Guid,
                DisplayName = "Hanssons Biodling",
                FirstName = "Anna",
                LastName = "Hansson",
                IntroText = "Lokalt honung och biodlingsprodukter från Skåne.",
                OptionalUserParameters = new OptionalUserParameters
                {
                    ContactEmail = ["anna@hanssonsbiodling.se"],
                    PhoneNumber = ["073-987 65 43"]
                },
                Checkout = new Checkout { UserGuid = p2Guid }
            };

            var producer3 = new Producer
            {
                UserGuid = p3Guid,
                DisplayName = "Bergströms Mejeri",
                FirstName = "Lars",
                LastName = "Bergström",
                IntroText = "Hantverksmässiga mejeriprodukter från våra egna kor.",
                OptionalUserParameters = new OptionalUserParameters
                {
                    ContactEmail = ["lars@bergstromsmejeri.se"]
                },
                Checkout = new Checkout { UserGuid = p3Guid }
            };

            dbContext.Producers.AddRange(producer1, producer2, producer3);
            await dbContext.SaveChangesAsync();

            // =========================
            // Regular DomainUsers
            // =========================
            var u1Guid = Guid.NewGuid().ToString();
            var u2Guid = Guid.NewGuid().ToString();
            var u3Guid = Guid.NewGuid().ToString();
            var u4Guid = Guid.NewGuid().ToString();

            var user1 = new DomainUser
            {
                UserGuid = u1Guid,
                DisplayName = "Maria S",
                FirstName = "Maria",
                LastName = "Svensson",
                OptionalUserParameters = new OptionalUserParameters
                {
                    ContactEmail = ["maria.svensson@gmail.com"]
                },
                Checkout = new Checkout { UserGuid = u1Guid }
            };

            var user2 = new DomainUser
            {
                UserGuid = u2Guid,
                DisplayName = "Johan K",
                FirstName = "Johan",
                LastName = "Karlsson",
                OptionalUserParameters = new OptionalUserParameters
                {
                    ContactEmail = ["johan.karlsson@hotmail.com"],
                    PhoneNumber = ["076-555 12 34"]
                },
                Checkout = new Checkout { UserGuid = u2Guid }
            };

            var user3 = new DomainUser
            {
                UserGuid = u3Guid,
                DisplayName = "Sofia B",
                FirstName = "Sofia",
                LastName = "Björk",
                OptionalUserParameters = new OptionalUserParameters
                {
                    ContactEmail = ["sofia.bjork@outlook.com"]
                },
                Checkout = new Checkout { UserGuid = u3Guid }
            };

            var user4 = new DomainUser
            {
                UserGuid = u4Guid,
                DisplayName = "Anders N",
                FirstName = "Anders",
                LastName = "Nilsson",
                OptionalUserParameters = new OptionalUserParameters
                {
                    ContactEmail = ["anders.nilsson@gmail.com"],
                    PhoneNumber = ["072-444 88 99"]
                },
                Checkout = new Checkout { UserGuid = u4Guid }
            };

            dbContext.DomainUsers.AddRange(user1, user2, user3, user4);
            await dbContext.SaveChangesAsync();

            // =========================
            // ApplicationUsers
            // =========================
            dbContext.ApplicationUsers.AddRange(
                new ApplicationUser { UserName = "erik lindgren", Email = "erik.lindgren@mail.com", EmailConfirmed = true, DomainUserGuid = p1Guid },
                new ApplicationUser { UserName = "anna hansson ", Email = "anna.hansson@mail.com", EmailConfirmed = true, DomainUserGuid = p2Guid },
                new ApplicationUser { UserName = "lars bergstrom", Email = "lars.bergstrom@mail.com", EmailConfirmed = true, DomainUserGuid = p3Guid },
                new ApplicationUser { UserName = "maria svensson", Email = "maria.svensson@gmail.com", EmailConfirmed = true, DomainUserGuid = u1Guid },
                new ApplicationUser { UserName = "johan karlsson", Email = "johan.karlsson@hotmail.com", EmailConfirmed = true, DomainUserGuid = u2Guid },
                new ApplicationUser { UserName = "sofia bjork", Email = "sofia.bjork@outlook.com", EmailConfirmed = true, DomainUserGuid = u3Guid },
                new ApplicationUser { UserName = "anders nilsson", Email = "anders.nilsson@gmail.com", EmailConfirmed = true, DomainUserGuid = u4Guid }
            );
            await dbContext.SaveChangesAsync();

            // =========================
            // Products
            // =========================
            var prod1 = new Product { OwnerGuid = p1Guid, Title = "Ekologiska morötter", PriceSek = 29.90m, Quantity = 50, InStock = true, Note = "500g påse, färsk skörd", Categories = [catVegetables] };
            var prod2 = new Product { OwnerGuid = p1Guid, Title = "Mandelpotatis", PriceSek = 39.90m, Quantity = 80, InStock = true, Note = "1kg, delikatesspotatris", Categories = [catVegetables] };
            var prod3 = new Product { OwnerGuid = p1Guid, Title = "Grön squash", PriceSek = 19.90m, Quantity = 30, InStock = true, Note = "Styck, ca 400g", Categories = [catVegetables] };
            var prod4 = new Product { OwnerGuid = p1Guid, Title = "Äpplen Cox Orange", PriceSek = 49.90m, Quantity = 40, InStock = true, Note = "1kg, söta och syrliga", Categories = [catFruits] };
            var prod5 = new Product { OwnerGuid = p1Guid, Title = "Rödbetsblandning", PriceSek = 34.90m, Quantity = 25, InStock = false, Note = "500g, tre sorter", Categories = [catVegetables] };
            var prod6 = new Product { OwnerGuid = p2Guid, Title = "Blomsterhonung", PriceSek = 89.90m, Quantity = 20, InStock = true, Note = "250g burk, mild smak", Categories = [catHoneyJam] };
            var prod7 = new Product { OwnerGuid = p2Guid, Title = "Ljunghonung", PriceSek = 99.90m, Quantity = 15, InStock = true, Note = "250g burk, kraftig smak", Categories = [catHoneyJam] };
            var prod8 = new Product { OwnerGuid = p2Guid, Title = "Jordgubbssylt", PriceSek = 69.90m, Quantity = 18, InStock = true, Note = "300g burk, hemkokt recept", Categories = [catHoneyJam, catFruits] };
            var prod9 = new Product { OwnerGuid = p2Guid, Title = "Bipollenhonung", PriceSek = 119.90m, Quantity = 10, InStock = true, Note = "200g burk, rå och opastöriserad", Categories = [catHoneyJam] };
            var prod10 = new Product { OwnerGuid = p3Guid, Title = "Färsk mjölk", PriceSek = 22.00m, Quantity = 60, InStock = true, Note = "1 liter, opastöriserad", Categories = [catDairy] };
            var prod11 = new Product { OwnerGuid = p3Guid, Title = "Kärnsmör", PriceSek = 59.90m, Quantity = 30, InStock = true, Note = "250g", Categories = [catDairy] };
            var prod12 = new Product { OwnerGuid = p3Guid, Title = "Ägg från frigående höns", PriceSek = 49.90m, Quantity = 45, InStock = true, Note = "12-pack, mixed storlekar", Categories = [catEggs] };
            var prod13 = new Product { OwnerGuid = p3Guid, Title = "Lagrad ost", PriceSek = 79.90m, Quantity = 20, InStock = true, Note = "200g, 6 månader lagrad", Categories = [catDairy] };

            dbContext.Products.AddRange(prod1, prod2, prod3, prod4, prod5, prod6, prod7, prod8, prod9, prod10, prod11, prod12, prod13);
            await dbContext.SaveChangesAsync();

            // =========================
            // RekoRings
            // =========================
            var reko1 = new RekoRing
            {
                PlaceOfBusinessGuid = Guid.NewGuid().ToString(),
                NextPickup = DateTime.UtcNow.AddDays(7),
                Name = "RekoRing vid Stortorget!",
                Address = "Stortorget 1, Stockholm",
                Coordinates = new Point(18.0686, 59.3293) { SRID = 4326 },  // Point(lng, lat)
                Producers = [producer1, producer2, producer3],
                Admins = [user1, user2],
                PathToBackgroundPicture = "" //TODO FIX THIS SHIT
            };

            var reko2 = new RekoRing
            {
                PlaceOfBusinessGuid = Guid.NewGuid().ToString(),
                NextPickup = DateTime.UtcNow.AddDays(5),
                Name = "Avenyn RekoRing",
                Address = "Avenyn 22, Göteborg",
                Coordinates = new Point(11.9746, 57.7089) { SRID = 4326 },
                Producers = [producer1, producer3],
                Admins = [user3],
                PathToBackgroundPicture = "" //
            };

            var reko3 = new RekoRing
            {
                PlaceOfBusinessGuid = Guid.NewGuid().ToString(),
                NextPickup = DateTime.UtcNow.AddDays(14),
                Address = "Lilla Torg 5, Malmö",
                Name = "Lilla RekoRing malmö!",
                Coordinates = new Point(13.0038, 55.6050) { SRID = 4326 },
                Producers = [producer2],
                Admins = [user4],
                PathToBackgroundPicture = "" //
            };

            dbContext.RekoRings.AddRange(reko1, reko2, reko3);
            await dbContext.SaveChangesAsync();

            // =========================
            // MapElements
            // =========================
            dbContext.MapElements.AddRange(
                new MapElement { MapElementGuid = Guid.NewGuid().ToString(), PlaceOfBusinessGuid = reko1.PlaceOfBusinessGuid, Location = new Point(18.0686, 59.3293) { SRID = 4326 } },
                new MapElement { MapElementGuid = Guid.NewGuid().ToString(), PlaceOfBusinessGuid = reko2.PlaceOfBusinessGuid, Location = new Point(11.9746, 57.7089) { SRID = 4326 } },
                new MapElement { MapElementGuid = Guid.NewGuid().ToString(), PlaceOfBusinessGuid = reko3.PlaceOfBusinessGuid, Location = new Point(13.0038, 55.6050) { SRID = 4326 } }
            );
            await dbContext.SaveChangesAsync();

            // =========================
            // Reviews
            // =========================
            dbContext.Reviews.AddRange(
                new Review { ProducerGuid = p1Guid, OriginGuid = u1Guid, Rating = 5, Content = "Fantastiska grönsaker! Verkligen fräscha och ekologiska." },
                new Review { ProducerGuid = p1Guid, OriginGuid = u2Guid, Rating = 4, Content = "Bra kvalitet på morötterna, kommer köpa igen." },
                new Review { ProducerGuid = p1Guid, OriginGuid = u3Guid, Rating = 5, Content = "Potatisen var helt underbar, bästa jag köpt." },
                new Review { ProducerGuid = p2Guid, OriginGuid = u1Guid, Rating = 5, Content = "Bästa honungen jag smakat, rekommenderas varmt!" },
                new Review { ProducerGuid = p2Guid, OriginGuid = u4Guid, Rating = 4, Content = "Härlig blomsterhonung, perfekt till frukost." },
                new Review { ProducerGuid = p3Guid, OriginGuid = u2Guid, Rating = 5, Content = "Mjölken är helt underbar, verkligen skillnad mot butiksmjölk." },
                new Review { ProducerGuid = p3Guid, OriginGuid = u3Guid, Rating = 3, Content = "Bra smör men lite dyrt jämfört med affären." },
                new Review { ProducerGuid = p3Guid, OriginGuid = u4Guid, Rating = 4, Content = "Äggen var superfräscha, beställer varje vecka nu." }
            );
            await dbContext.SaveChangesAsync();

            // =========================
            // FollowProducer
            // =========================
            dbContext.FollowProducers.AddRange(
                new FollowProducer { FollowGuid = Guid.NewGuid().ToString(), OriginGuid = u1Guid, FollowedId = p1Guid },
                new FollowProducer { FollowGuid = Guid.NewGuid().ToString(), OriginGuid = u1Guid, FollowedId = p2Guid },
                new FollowProducer { FollowGuid = Guid.NewGuid().ToString(), OriginGuid = u2Guid, FollowedId = p1Guid },
                new FollowProducer { FollowGuid = Guid.NewGuid().ToString(), OriginGuid = u2Guid, FollowedId = p3Guid },
                new FollowProducer { FollowGuid = Guid.NewGuid().ToString(), OriginGuid = u3Guid, FollowedId = p3Guid },
                new FollowProducer { FollowGuid = Guid.NewGuid().ToString(), OriginGuid = u4Guid, FollowedId = p1Guid },
                new FollowProducer { FollowGuid = Guid.NewGuid().ToString(), OriginGuid = u4Guid, FollowedId = p2Guid },
                new FollowProducer { FollowGuid = Guid.NewGuid().ToString(), OriginGuid = u4Guid, FollowedId = p3Guid }
            );
            await dbContext.SaveChangesAsync();

            // =========================
            // FollowPlaceOfBusiness
            // =========================
            dbContext.FollowPlaceOfBusinesses.AddRange(
                new FollowPlaceOfBusiness { FollowGuid = Guid.NewGuid().ToString(), OriginGuid = u1Guid, FollowedId = reko1.PlaceOfBusinessGuid },
                new FollowPlaceOfBusiness { FollowGuid = Guid.NewGuid().ToString(), OriginGuid = u2Guid, FollowedId = reko1.PlaceOfBusinessGuid },
                new FollowPlaceOfBusiness { FollowGuid = Guid.NewGuid().ToString(), OriginGuid = u2Guid, FollowedId = reko2.PlaceOfBusinessGuid },
                new FollowPlaceOfBusiness { FollowGuid = Guid.NewGuid().ToString(), OriginGuid = u3Guid, FollowedId = reko2.PlaceOfBusinessGuid },
                new FollowPlaceOfBusiness { FollowGuid = Guid.NewGuid().ToString(), OriginGuid = u4Guid, FollowedId = reko3.PlaceOfBusinessGuid },
                new FollowPlaceOfBusiness { FollowGuid = Guid.NewGuid().ToString(), OriginGuid = u1Guid, FollowedId = reko3.PlaceOfBusinessGuid }
            );
            await dbContext.SaveChangesAsync();

            // =========================
            // OngoingOrders
            // =========================
            dbContext.OngoingOrders.AddRange(
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u1Guid, ProducerGuid = p1Guid, ProductGuid = prod1.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(7) },
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u1Guid, ProducerGuid = p2Guid, ProductGuid = prod6.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(7) },
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u2Guid, ProducerGuid = p3Guid, ProductGuid = prod10.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(5) },
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u2Guid, ProducerGuid = p3Guid, ProductGuid = prod12.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(5) },
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u3Guid, ProducerGuid = p1Guid, ProductGuid = prod2.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(7) },
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u3Guid, ProducerGuid = p2Guid, ProductGuid = prod8.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(7) },
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u4Guid, ProducerGuid = p3Guid, ProductGuid = prod11.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(14) },
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u4Guid, ProducerGuid = p2Guid, ProductGuid = prod7.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(14) }
            );
            await dbContext.SaveChangesAsync();

            // =========================
            // CheckoutItems
            // =========================
            var checkouts = await dbContext.Checkouts.ToListAsync();
            string CheckoutOf(string userGuid) => checkouts.First(c => c.UserGuid == userGuid).CheckoutGuid;

            dbContext.CheckoutItems.AddRange(
                new CheckoutItem { CheckoutGuid = CheckoutOf(u1Guid), ProductGuid = prod3.ProductGuid, Quantity = 2 },
                new CheckoutItem { CheckoutGuid = CheckoutOf(u1Guid), ProductGuid = prod8.ProductGuid, Quantity = 1 },
                new CheckoutItem { CheckoutGuid = CheckoutOf(u2Guid), ProductGuid = prod11.ProductGuid, Quantity = 1 },
                new CheckoutItem { CheckoutGuid = CheckoutOf(u2Guid), ProductGuid = prod4.ProductGuid, Quantity = 2 },
                new CheckoutItem { CheckoutGuid = CheckoutOf(u3Guid), ProductGuid = prod6.ProductGuid, Quantity = 1 },
                new CheckoutItem { CheckoutGuid = CheckoutOf(u3Guid), ProductGuid = prod9.ProductGuid, Quantity = 1 },
                new CheckoutItem { CheckoutGuid = CheckoutOf(u4Guid), ProductGuid = prod12.ProductGuid, Quantity = 3 },
                new CheckoutItem { CheckoutGuid = CheckoutOf(u4Guid), ProductGuid = prod13.ProductGuid, Quantity = 1 }
            );
            await dbContext.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw new Exception("Seeding failed — all changes rolled back.", ex);
        }
    }
}