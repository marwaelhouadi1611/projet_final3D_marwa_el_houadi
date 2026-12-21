using UnityEngine;

/// <summary>Transmet le passage du pilote à la mécanique choisie dans l’Inspecteur.</summary>
public sealed class ZoneParcours : MonoBehaviour
{
    public enum Fonction { Balise, Repere, Chute, Arrivee }

    [SerializeField, Tooltip("Action déclenchée lorsque le pilote entre dans le volume.")]
    private Fonction fonction;
    [SerializeField, Tooltip("Gestionnaire de manche de la scène.")]
    private CourseBalises course;
    [SerializeField, Tooltip("Profil utilisé uniquement par une zone Balise.")]
    private ProfilBalise profil;
    [SerializeField, Tooltip("Position de réapparition pour une zone Repere.")]
    private Transform pointRetour;
    [SerializeField, HideInInspector] private Vector3 retour;

    private void OnTriggerEnter(Collider contact)
    {
        if (course == null || !course.EnCours || !contact.TryGetComponent<CommandeParcours>(out _)) return;
        switch (fonction)
        {
            case Fonction.Balise:
                gameObject.SetActive(false);
                course.Ramasser(profil.Valeur);
                break;
            case Fonction.Repere:
                course.ActiverRepere(pointRetour != null ? pointRetour.position : retour);
                break;
            case Fonction.Chute:
                course.Revenir();
                break;
            case Fonction.Arrivee:
                course.Franchir();
                break;
        }
    }
}
