using TMPro;
using UnityEngine;

/// <summary>Affiche le chrono, les balises et les messages de la manche.</summary>
public sealed class InterfaceParcours : MonoBehaviour
{
    [SerializeField] private CourseBalises course;
    [SerializeField] private TMP_Text chrono;
    [SerializeField] private TMP_Text compteur;
    [SerializeField] private TMP_Text message;
    private int secondesAffichees = -1;

    private void OnEnable()
    {
        course.BaliseCollectee += AfficherCollecte;
        course.MancheTerminee += AfficherResultat;
    }

    private void OnDisable()
    {
        course.BaliseCollectee -= AfficherCollecte;
        course.MancheTerminee -= AfficherResultat;
    }

    private void Start() => AfficherCollecte(0, 0);

    private void LateUpdate()
    {
        int secondes = Mathf.CeilToInt(course.TempsRestant);
        if (secondes == secondesAffichees) return;
        secondesAffichees = secondes;
        chrono.text = $"{secondes:000} s";
    }

    private void AfficherCollecte(int nombre, int total)
    {
        compteur.text = $"BALISES   {nombre} / {CourseBalises.NombreBalises}      POINTS   {total}";
        if (nombre == CourseBalises.NombreBalises)
            message.text = "Sortie ouverte. Franchis le portail !";
    }

    private void AfficherResultat(bool reussite)
    {
        int duree = Mathf.CeilToInt(CourseBalises.DureeManche - course.TempsRestant);
        message.text = reussite
            ? $"Mission réussie en {duree} s !"
            : "Temps écoulé. Réessaie le parcours !";
    }
}
