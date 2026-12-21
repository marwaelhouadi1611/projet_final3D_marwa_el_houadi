using UnityEngine;

/// <summary>
/// Traite les zones de collecte, de retour, de chute et d’arrivée.
/// </summary>
public class ZoneParcours : MonoBehaviour
{
    [SerializeField, Tooltip("Zone sous les plateformes qui fait revenir le pilote.")]
    private bool detecterChute;
    [SerializeField, Tooltip("Zone de la ligne d’arrivée.")]
    private bool detecterArrivee;
    [SerializeField, Tooltip("Gestionnaire de manche de la scène.")]
    private CourseBalises course;
    [SerializeField, Tooltip("Profil utilisé uniquement par une zone Balise.")]
    private ProfilBalise profil;
    [SerializeField, Tooltip("Position de réapparition pour une zone Repere.")]
    private Transform pointRetour;

    /// <summary>
    /// Applique l’effet de la zone quand le pilote y entre pendant la manche.
    /// </summary>
    /// <param name="contact">Le Collider qui vient d’entrer dans la zone.</param>
    private void OnTriggerEnter(Collider contact)
    {
        if (course == null || !course.EnCours || contact.GetComponent<CommandeParcours>() == null)
        {
            return;
        }
        if (detecterChute)
        {
            course.Revenir();
        }
        else if (detecterArrivee)
        {
            course.Franchir();
        }
        else if (profil != null)
        {
            gameObject.SetActive(false);
            course.Ramasser(profil.Valeur);
        }
        else if (pointRetour != null)
        {
            course.ActiverRepere(pointRetour.position);
        }
    }
}
