using ECommerceShop.Models;

namespace ECommerceShop.Services;

/// <summary>
/// Calcul des besoins journaliers :
/// métabolisme de base selon Mifflin-St Jeor, multiplié par le facteur d'activité,
/// puis ajusté selon l'objectif. Protéines en g/kg, lipides 25 % des calories, glucides = le reste.
/// </summary>
public static class NutritionCalculator
{
    private const double KcalPerKgFat = 7700;

    public static NutritionResult Compute(NutritionViewModel m)
    {
        double w = m.Weight!.Value, h = m.Height!.Value;
        int age = m.Age!.Value;

        double bmr = 10 * w + 6.25 * h - 5 * age + (m.Sex == Sex.Male ? 5 : -161);

        double factor = m.Activity switch
        {
            ActivityLevel.Sedentary => 1.2,
            ActivityLevel.Light => 1.375,
            ActivityLevel.Moderate => 1.55,
            ActivityLevel.Active => 1.725,
            _ => 1.9
        };
        double maintenance = bmr * factor;

        double calories = m.Goal switch
        {
            FitnessGoal.LoseWeight => maintenance * 0.80,   // déficit de 20 %
            FitnessGoal.GainMuscle => maintenance * 1.10,   // surplus de 10 % (prise de masse propre)
            _ => maintenance
        };
        // Plancher de sécurité
        calories = Math.Max(calories, m.Sex == Sex.Male ? 1500 : 1200);

        double proteinPerKg = m.Goal switch
        {
            FitnessGoal.LoseWeight => 2.2,   // préserver la masse musculaire en déficit
            FitnessGoal.GainMuscle => 2.0,
            _ => 1.6
        };
        double protein = proteinPerKg * w;
        double fat = calories * 0.25 / 9;
        double carbs = Math.Max(0, (calories - protein * 4 - fat * 9) / 4);

        return new NutritionResult
        {
            Bmr = (int)Math.Round(bmr),
            Maintenance = (int)Math.Round(maintenance),
            Calories = (int)Math.Round(calories / 10) * 10,
            Protein = (int)Math.Round(protein),
            Fat = (int)Math.Round(fat),
            Carbs = (int)Math.Round(carbs),
            Water = Math.Round(w * 0.035, 1),
            Bmi = Math.Round(w / Math.Pow(h / 100, 2), 1),
            WeeklyChangeKg = Math.Round((calories - maintenance) * 7 / KcalPerKgFat, 2)
        };
    }

    /// <summary>Mots-clés recherchés dans le nom des produits du catalogue, par objectif, avec la raison affichée.</summary>
    public static readonly Dictionary<FitnessGoal, (string Keyword, string Reason)[]> Picks = new()
    {
        [FitnessGoal.LoseWeight] = new[]
        {
            ("Whey", "Atteindre vos protéines sans excès de calories et préserver le muscle en déficit."),
            ("BCAA", "Soutient la récupération pendant une sèche."),
            ("Corde à sauter", "Cardio intense et peu coûteux pour augmenter la dépense."),
            ("Tapis de course", "Cardio quotidien à la maison pour creuser le déficit."),
            ("Vélo", "Cardio à faible impact, idéal pour les articulations."),
        },
        [FitnessGoal.Maintain] = new[]
        {
            ("Whey", "Une dose après la séance pour compléter vos protéines."),
            ("Créatine", "Améliore la force et la performance à l'entraînement."),
            ("Kettlebell 12", "Entraînement complet et fonctionnel à la maison."),
            ("Tapis de sol", "Pour le gainage, les étirements et la mobilité."),
        },
        [FitnessGoal.GainMuscle] = new[]
        {
            ("Mass Gainer", "Aide à atteindre un surplus calorique élevé facilement."),
            ("Whey", "Protéines rapides pour la construction musculaire."),
            ("Créatine", "Le complément le plus étudié pour gagner force et masse."),
            ("Haltères réglables", "Progression de charge pour stimuler l'hypertrophie."),
            ("Banc", "Indispensable pour les mouvements de poussée (développé couché...)."),
        },
    };
}
