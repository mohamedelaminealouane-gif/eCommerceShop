using System.ComponentModel.DataAnnotations;

namespace ECommerceShop.Models;

public enum FitnessGoal { LoseWeight, Maintain, GainMuscle }
public enum Sex { Male, Female }
public enum ActivityLevel { Sedentary, Light, Moderate, Active, VeryActive }

public class NutritionViewModel
{
    [Display(Name = "Objectif")]
    public FitnessGoal Goal { get; set; } = FitnessGoal.Maintain;

    [Display(Name = "Sexe")]
    public Sex Sex { get; set; } = Sex.Male;

    [Required(ErrorMessage = "Le poids est obligatoire")]
    [Range(30, 250, ErrorMessage = "Poids entre 30 et 250 kg")]
    [Display(Name = "Poids (kg)")]
    public double? Weight { get; set; }

    [Required(ErrorMessage = "La taille est obligatoire")]
    [Range(120, 230, ErrorMessage = "Taille entre 120 et 230 cm")]
    [Display(Name = "Taille (cm)")]
    public double? Height { get; set; }

    [Required(ErrorMessage = "L'âge est obligatoire")]
    [Range(15, 90, ErrorMessage = "Âge entre 15 et 90 ans")]
    [Display(Name = "Âge")]
    public int? Age { get; set; }

    [Display(Name = "Niveau d'activité")]
    public ActivityLevel Activity { get; set; } = ActivityLevel.Moderate;

    // Résultats (remplis après calcul)
    public NutritionResult? Result { get; set; }
    public List<ProductRecommendation> Recommendations { get; set; } = new();
}

public class NutritionResult
{
    public int Bmr { get; set; }              // métabolisme de base
    public int Maintenance { get; set; }      // dépense journalière
    public int Calories { get; set; }         // objectif calorique
    public int Protein { get; set; }          // g / jour
    public int Carbs { get; set; }
    public int Fat { get; set; }
    public double Water { get; set; }         // litres / jour
    public double Bmi { get; set; }
    public double WeeklyChangeKg { get; set; } // estimation (+ prise / - perte)
}

public class ProductRecommendation
{
    public Product Product { get; set; } = null!;
    public string Reason { get; set; } = "";
}

public static class NutritionLabels
{
    public static string Label(this FitnessGoal g) => g switch
    {
        FitnessGoal.LoseWeight => "Perdre du poids",
        FitnessGoal.GainMuscle => "Prendre du muscle",
        _ => "Maintenir mon poids"
    };

    public static string Label(this ActivityLevel a) => a switch
    {
        ActivityLevel.Sedentary => "Sédentaire (peu ou pas de sport)",
        ActivityLevel.Light => "Léger (1 à 3 séances / semaine)",
        ActivityLevel.Moderate => "Modéré (3 à 5 séances / semaine)",
        ActivityLevel.Active => "Actif (6 à 7 séances / semaine)",
        _ => "Très actif (2 séances / jour ou travail physique)"
    };
}
