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
            var catFish = new Category {Title = "Fish"};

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
            var prod14 = new Product { OwnerGuid = p1Guid, Title = "Gul lök", PriceSek = 24.90m, Quantity = 120, InStock = true, Note = "1kg nät", Categories = [catVegetables], ProductType = ProductType.Stocked };
            var prod15 = new Product { OwnerGuid = p1Guid, Title = "Vitkål", PriceSek = 18.90m, Quantity = 35, InStock = true, Note = "Styck, ca 1.2kg", Categories = [catVegetables], ProductType = ProductType.WeightUnique };
            var prod16 = new Product { OwnerGuid = p1Guid, Title = "Surdegslimpa", PriceSek = 65.00m, Quantity = 12, InStock = true, Note = "Nygräddad varje morgon", Categories = [catBakery], ProductType = ProductType.FreshCritical };
            var prod17 = new Product { OwnerGuid = p1Guid, Title = "Kanelbullar", PriceSek = 45.00m, Quantity = 25, InStock = true, Note = "4-pack, bakade idag", Categories = [catBakery], ProductType = ProductType.FreshCritical };
            var prod18 = new Product { OwnerGuid = p1Guid, Title = "Spetskål", PriceSek = 39.90m, Quantity = 18, InStock = true, Note = "Ca 700g", Categories = [catVegetables], ProductType = ProductType.WeightUnique };
            var prod19 = new Product { OwnerGuid = p2Guid, Title = "Hallonsylt", PriceSek = 74.90m, Quantity = 14, InStock = true, Note = "300g burk, småskalig produktion", Categories = [catHoneyJam, catFruits], ProductType = ProductType.Stocked };
            var prod20 = new Product { OwnerGuid = p2Guid, Title = "Skogshonung", PriceSek = 109.90m, Quantity = 8, InStock = true, Note = "250g burk, mörk och fyllig", Categories = [catHoneyJam], ProductType = ProductType.VariableSupply };
            var prod21 = new Product { OwnerGuid = p2Guid, Title = "Björnbärsmarmelad", PriceSek = 79.90m, Quantity = 10, InStock = false, Note = "Tillfälligt slut efter liten skörd", Categories = [catHoneyJam, catFruits], ProductType = ProductType.VariableSupply };
            var prod22 = new Product { OwnerGuid = p2Guid, Title = "Äppelmust", PriceSek = 59.90m, Quantity = 40, InStock = true, Note = "75cl glasflaska", Categories = [catFruits], ProductType = ProductType.Stocked };
            var prod23 = new Product { OwnerGuid = p3Guid, Title = "Getost", PriceSek = 89.90m, Quantity = 16, InStock = true, Note = "180g, krämig och syrlig", Categories = [catDairy], ProductType = ProductType.ClimateSensitive };
            var prod24 = new Product { OwnerGuid = p3Guid, Title = "Yoghurt naturell", PriceSek = 32.90m, Quantity = 28, InStock = true, Note = "1 liter", Categories = [catDairy], ProductType = ProductType.ClimateSensitive };
            var prod25 = new Product { OwnerGuid = p3Guid, Title = "Vispgrädde", PriceSek = 27.90m, Quantity = 22, InStock = true, Note = "5dl", Categories = [catDairy], ProductType = ProductType.ClimateSensitive };
            var prod26 = new Product { OwnerGuid = p3Guid, Title = "Vaktelägg", PriceSek = 39.90m, Quantity = 15, InStock = true, Note = "12-pack", Categories = [catEggs], ProductType = ProductType.Stocked };
            var prod27 = new Product { OwnerGuid = p1Guid, Title = "Regnbågslax", PriceSek = 189.90m, Quantity = 6, InStock = true, Note = "Färsk filé, ca 500g", Categories = [catFish], ProductType = ProductType.VariableSupply };
            var prod28 = new Product { OwnerGuid = p3Guid, Title = "Röding", PriceSek = 229.90m, Quantity = 4, InStock = true, Note = "Hel fisk, dagens fångst", Categories = [catFish], ProductType = ProductType.VariableSupply };
            var prod29 = new Product { OwnerGuid = p1Guid, Title = "Rökta räkor", PriceSek = 149.90m, Quantity = 9, InStock = true, Note = "250g", Categories = [catFish], ProductType = ProductType.FreshCritical };
            var prod30 = new Product { OwnerGuid = p3Guid, Title = "Frilandskyckling", PriceSek = 169.90m, Quantity = 7, InStock = true, Note = "Hel kyckling ca 1.5kg", Categories = [catMeat], ProductType = ProductType.ClimateSensitive };
            var prod31 = new Product { OwnerGuid = p1Guid, Title = "Lammkotletter", PriceSek = 249.90m, Quantity = 11, InStock = true, Note = "500g paket", Categories = [catMeat], ProductType = ProductType.ClimateSensitive };
            var prod32 = new Product { OwnerGuid = p2Guid, Title = "Hängmörad entrecôte", PriceSek = 399.90m, Quantity = 5, InStock = true, Note = "Ca 350g per bit", Categories = [catMeat], ProductType = ProductType.WeightUnique };
            var prod33 = new Product { OwnerGuid = p1Guid, Title = "Jordgubbar", PriceSek = 69.90m, Quantity = 20, InStock = true, Note = "500g ask, svenskodlade", Categories = [catFruits], ProductType = ProductType.FreshCritical };
            var prod34 = new Product { OwnerGuid = p1Guid, Title = "Blåbär", PriceSek = 89.90m, Quantity = 14, InStock = true, Note = "250g ask, handplockade", Categories = [catFruits], ProductType = ProductType.VariableSupply };
            var prod35 = new Product { OwnerGuid = p1Guid, Title = "Pumpa Hokkaido", PriceSek = 44.90m, Quantity = 13, InStock = true, Note = "Styck, varierande vikt", Categories = [catVegetables], ProductType = ProductType.WeightUnique };
            dbContext.Products.AddRange(prod14, prod15, prod16, prod17, prod18, prod19, prod20, prod21, prod22, prod23, prod24, prod25, prod26, prod27, prod28, prod29, prod30, prod31, prod32, prod33, prod34, prod35);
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
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u1Guid, ProducerGuid = p1Guid, ProductGuid = prod19.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(7) },
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u1Guid, ProducerGuid = p2Guid, ProductGuid = prod35.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(7) },
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u2Guid, ProducerGuid = p3Guid, ProductGuid = prod29.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(5) },
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u2Guid, ProducerGuid = p3Guid, ProductGuid = prod20.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(5) },
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u3Guid, ProducerGuid = p1Guid, ProductGuid = prod22.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(7) },
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u3Guid, ProducerGuid = p2Guid, ProductGuid = prod23.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(7) },
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u4Guid, ProducerGuid = p3Guid, ProductGuid = prod25.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(14) },
                new OngoingOrder { OngoingOrderGuid = Guid.NewGuid().ToString(), UserGuid = u4Guid, ProducerGuid = p2Guid, ProductGuid = prod28.ProductGuid, CollectionDate = DateTime.UtcNow.AddDays(14) }
            );
            await dbContext.SaveChangesAsync();

            // =========================
            // CheckoutItems
            // =========================
            var checkouts = await dbContext.Checkouts.ToListAsync();
            string CheckoutOf(string userGuid) => checkouts.First(c => c.UserGuid == userGuid).CheckoutGuid;

            dbContext.CheckoutItems.AddRange(
                new CheckoutItem { CheckoutGuid = CheckoutOf(u1Guid), ProductGuid = prod19.ProductGuid, Quantity = 2 },
                new CheckoutItem { CheckoutGuid = CheckoutOf(u1Guid), ProductGuid = prod22.ProductGuid, Quantity = 1 },
                new CheckoutItem { CheckoutGuid = CheckoutOf(u2Guid), ProductGuid = prod23.ProductGuid, Quantity = 1 },
                new CheckoutItem { CheckoutGuid = CheckoutOf(u2Guid), ProductGuid = prod28.ProductGuid, Quantity = 2 },
                new CheckoutItem { CheckoutGuid = CheckoutOf(u3Guid), ProductGuid = prod34.ProductGuid, Quantity = 1 },
                new CheckoutItem { CheckoutGuid = CheckoutOf(u3Guid), ProductGuid = prod19.ProductGuid, Quantity = 1 },
                new CheckoutItem { CheckoutGuid = CheckoutOf(u4Guid), ProductGuid = prod25.ProductGuid, Quantity = 3 },
                new CheckoutItem { CheckoutGuid = CheckoutOf(u4Guid), ProductGuid = prod27.ProductGuid, Quantity = 1 }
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