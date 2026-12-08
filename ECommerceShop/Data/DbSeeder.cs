using ECommerceShop.Models;

namespace ECommerceShop.Data;

public static class DbSeeder
{
    private static readonly Dictionary<string, string> Images = new()
    {
        ["Disque fonte 5 kg"] = "disque-fonte-5kg.jpg",
        ["Disque fonte 10 kg"] = "disque-fonte-10kg.jpg",
        ["Disque bumper 20 kg"] = "disque-bumper-20kg.jpg",
        ["Barre olympique 20 kg"] = "barre-olympique.jpg",
        ["Paire d'haltères hexagonaux 10 kg"] = "halteres-hexagonaux.jpg",
        ["Haltères réglables 2 x 20 kg"] = "halteres-reglables.jpg",
        ["Kettlebell 12 kg"] = "kettlebell-12kg.jpg",
        ["Kettlebell 20 kg"] = "kettlebell-20kg.jpg",
        ["Banc de musculation réglable"] = "banc-reglable.jpg",
        ["Rack à squat"] = "rack-squat.jpg",
        ["Presse à cuisses"] = "presse-cuisses.jpg",
        ["Station de musculation multifonction"] = "station-musculation.jpg",
        ["Tapis de course pliable"] = "tapis-course.jpg",
        ["Vélo d'appartement"] = "velo-appartement.jpg",
        ["Tapis de sol 10 mm"] = "tapis-sol.jpg",
        ["Corde à sauter speed"] = "corde-sauter.jpg",
        ["Whey Protein 2 kg chocolat"] = "whey-protein.jpg",
        ["Créatine monohydrate 500 g"] = "creatine.jpg",
        ["BCAA 2:1:1 300 g"] = "bcaa.jpg",
        ["Mass Gainer 3 kg vanille"] = "mass-gainer.jpg",
    };

    public static void Seed(ApplicationDbContext context)
    {
        // Base déjà remplie : on met seulement à jour les chemins d'images
        if (context.Products.Any())
        {
            foreach (var p in context.Products.ToList())
            {
                if (Images.TryGetValue(p.Name, out var file))
                    p.ImageUrl = $"/images/products/{file}";
            }
            context.SaveChanges();
            return;
        }

        var disques = new Category { Name = "Disques et barres" };
        var halteres = new Category { Name = "Haltères" };
        var machines = new Category { Name = "Machines" };
        var cardio = new Category { Name = "Cardio et tapis" };
        var supps = new Category { Name = "Compléments alimentaires" };
        context.Categories.AddRange(disques, halteres, machines, cardio, supps);

        Product P(string name, string brand, string desc, decimal price, Category cat) => new()
        {
            Name = name,
            Brand = brand,
            Description = desc,
            Price = price,
            ImageUrl = $"/images/products/{Images[name]}",
            Popularity = Random.Shared.Next(1, 500),
            Stock = Random.Shared.Next(5, 60),
            Category = cat
        };

        context.Products.AddRange(new List<Product>
        {
            P("Disque fonte 5 kg", "IronFit", "Disque en fonte, alésage 50 mm.", 45m, disques),
            P("Disque fonte 10 kg", "IronFit", "Disque en fonte, alésage 50 mm.", 85m, disques),
            P("Disque bumper 20 kg", "PowerMax", "Disque caoutchouc haute résistance pour barre olympique.", 190m, disques),
            P("Barre olympique 20 kg", "PowerMax", "Barre 2,20 m avec bagues, charge max 400 kg.", 420m, disques),

            P("Paire d'haltères hexagonaux 10 kg", "IronFit", "Haltères hexagonaux revêtus de caoutchouc.", 160m, halteres),
            P("Haltères réglables 2 x 20 kg", "FlexBell", "Haltères réglables avec verrouillage rapide.", 380m, halteres),
            P("Kettlebell 12 kg", "IronFit", "Kettlebell en fonte avec poignée large.", 75m, halteres),
            P("Kettlebell 20 kg", "IronFit", "Kettlebell en fonte avec poignée large.", 120m, halteres),

            P("Banc de musculation réglable", "PowerMax", "Banc inclinable multi-positions, charge max 300 kg.", 450m, machines),
            P("Rack à squat", "PowerMax", "Rack de squat avec barre de traction et sécurités.", 1200m, machines),
            P("Presse à cuisses", "TitanGym", "Presse à cuisses à 45 degrés.", 2800m, machines),
            P("Station de musculation multifonction", "TitanGym", "Poulie haute et basse, pec-deck et leg extension.", 3500m, machines),

            P("Tapis de course pliable", "RunPro", "Moteur 3 CV, jusqu'à 16 km/h, écran LCD.", 1500m, cardio),
            P("Vélo d'appartement", "RunPro", "Résistance magnétique, 8 niveaux.", 650m, cardio),
            P("Tapis de sol 10 mm", "FlexMat", "Tapis antidérapant pour yoga et fitness.", 35m, cardio),
            P("Corde à sauter speed", "FlexMat", "Corde à roulements, câble réglable.", 20m, cardio),

            P("Whey Protein 2 kg chocolat", "NutriMuscle", "Protéine de lactosérum, 24 g par dose.", 140m, supps),
            P("Créatine monohydrate 500 g", "NutriMuscle", "Créatine pure pour la force et la performance.", 65m, supps),
            P("BCAA 2:1:1 300 g", "NutriMuscle", "Acides aminés pour la récupération.", 55m, supps),
            P("Mass Gainer 3 kg vanille", "NutriMuscle", "Riche en glucides et protéines pour la prise de masse.", 120m, supps),
        });
        context.SaveChanges();
    }
}