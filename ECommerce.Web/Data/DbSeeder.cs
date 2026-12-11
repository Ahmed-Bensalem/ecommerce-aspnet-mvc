using ECommerce.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web.Data;

public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string CustomerRole = "Customer";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await db.Database.MigrateAsync();

        foreach (var role in new[] { AdminRole, CustomerRole })
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

        // .test is a reserved domain, so these addresses can never reach a real inbox.
        await EnsureUser(users, "admin@maboutique.test", "Admin123", "Admin", "MaBoutique", AdminRole);
        await EnsureUser(users, "client@maboutique.test", "Client123", "Client", "Démo", CustomerRole);

        if (!await db.Categories.AnyAsync())
            await SeedCatalog(db);
    }

    private static async Task EnsureUser(UserManager<ApplicationUser> users, string email, string password,
        string first, string last, string role)
    {
        if (await users.FindByEmailAsync(email) != null) return;

        var user = new ApplicationUser
        {
            UserName = email, Email = email, EmailConfirmed = true,
            FirstName = first, LastName = last
        };
        await users.CreateAsync(user, password);
        await users.AddToRoleAsync(user, role);
    }

    private static async Task SeedCatalog(AppDbContext db)
    {
        var data = new (string Category, string Slug, string Description, (string Name, decimal Price, int Stock, int Sold, string Desc)[] Products)[]
        {
            ("Informatique", "informatique", "Ordinateurs et accessoires", [
                ("Laptop Lenovo IdeaPad 5", 2199m, 12, 34, "14 pouces, Ryzen 7, 16 Go RAM, SSD 512 Go. Léger et rapide pour les cours et le travail."),
                ("Souris sans fil Logitech M185", 39.9m, 80, 120, "Souris compacte, autonomie d'un an, récepteur USB nano."),
                ("Clavier mécanique Redragon", 149m, 25, 41, "Switchs rouges, rétroéclairage RGB, format compact."),
                ("Écran Samsung 24\" Full HD", 459m, 15, 22, "Dalle IPS, 75 Hz, bords fins. Idéal en second écran."),
                ("Disque SSD externe 1 To", 289m, 30, 18, "USB-C, jusqu'à 1050 Mo/s. Tient dans la poche."),
            ]),
            ("Téléphonie", "telephonie", "Smartphones et accessoires", [
                ("Samsung Galaxy A55", 1499m, 20, 56, "Écran 6,6\" AMOLED, 128 Go, triple caméra 50 Mpx."),
                ("Xiaomi Redmi Note 13", 899m, 35, 73, "Écran 120 Hz, batterie 5000 mAh, charge rapide 33 W."),
                ("Écouteurs Bluetooth JBL Wave", 129m, 50, 88, "Son JBL Deep Bass, 20 h d'autonomie avec le boîtier."),
                ("Chargeur rapide 25 W USB-C", 49m, 100, 64, "Compatible Samsung et iPhone. Câble non inclus."),
                ("Power bank 20000 mAh", 79m, 45, 37, "Deux sorties USB, recharge deux appareils à la fois."),
            ]),
            ("Électroménager", "electromenager", "Pour la maison et la cuisine", [
                ("Machine à café Delonghi", 549m, 10, 15, "Expresso et cappuccino, buse vapeur, réservoir 1,1 L."),
                ("Mixeur plongeant Moulinex", 119m, 25, 29, "800 W, pied inox, accessoire fouet inclus."),
                ("Aspirateur sans sac Rowenta", 399m, 8, 11, "Filtration cyclonique, 2,5 L, très silencieux."),
                ("Bouilloire électrique 1,7 L", 69m, 40, 47, "Arrêt automatique, base 360°."),
                ("Fer à repasser vapeur Philips", 159m, 18, 20, "2400 W, semelle céramique, anti-calcaire."),
            ]),
            ("Mode", "mode", "Vêtements homme et femme", [
                ("T-shirt coton bio", 35m, 120, 140, "100 % coton bio, coupe droite, plusieurs couleurs."),
                ("Jean slim homme", 89m, 60, 52, "Denim stretch, coupe ajustée, bleu brut."),
                ("Veste en jean femme", 129m, 30, 26, "Coupe oversize, lavage clair."),
                ("Sweat à capuche unisexe", 79m, 50, 61, "Molleton doux, poche kangourou."),
                ("Casquette brodée", 29m, 70, 33, "Réglable, coton épais."),
            ]),
            ("Sport", "sport", "Équipement et accessoires", [
                ("Baskets running Kalenji", 149m, 40, 44, "Amorti confortable, semelle légère. Pour courir jusqu'à 10 km."),
                ("Tapis de yoga 6 mm", 59m, 35, 38, "Antidérapant, avec sangle de transport."),
                ("Haltères réglables 2 x 10 kg", 189m, 12, 14, "Disques en fonte, barres chromées."),
                ("Ballon de football taille 5", 45m, 60, 57, "Cousu machine, pour terrain synthétique."),
                ("Gourde inox 750 ml", 39m, 90, 72, "Garde au frais 24 h, sans BPA."),
            ]),
            ("Maison", "maison", "Déco et rangement", [
                ("Lampe de bureau LED", 69m, 30, 31, "3 températures de couleur, port USB intégré."),
                ("Set de 4 coussins", 89m, 20, 12, "Housses en lin lavables, 45 x 45 cm."),
                ("Horloge murale scandinave", 55m, 25, 9, "Mouvement silencieux, cadre en bois."),
                ("Plaid polaire 130 x 160", 49m, 40, 27, "Très doux, lavable en machine."),
                ("Boîtes de rangement x3", 45m, 3, 19, "Tissu pliable avec poignées."),
            ]),
        };

        var day = 0;
        foreach (var (catName, slug, catDesc, products) in data)
        {
            var category = new Category { Name = catName, Description = catDesc };
            var n = 1;
            foreach (var (name, price, stock, sold, desc) in products)
            {
                // Spread creation dates so the "nouveautés" sort shows something.
                var product = new Product
                {
                    Name = name, Price = price, Stock = stock, SoldCount = sold, Description = desc,
                    CreatedAt = DateTime.UtcNow.AddDays(-(day++ * 3)),
                    Category = category
                };
                for (var v = 1; v <= 3; v++)
                    product.Images.Add(new ProductImage { Url = $"/images/products/{slug}-{n}-{v}.svg", IsMain = v == 1 });

                category.Products.Add(product);
                n++;
            }
            db.Categories.Add(category);
        }

        await db.SaveChangesAsync();
    }
}
