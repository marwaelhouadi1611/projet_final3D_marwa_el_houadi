using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>Affiche le chrono, les balises et les messages de la manche.</summary>

public class InterfaceParcours : MonoBehaviour
{
    [SerializeField] private CourseBalises course;
    [SerializeField] private TextMeshProUGUI chrono;
    [SerializeField] private TextMeshProUGUI compteur;
    [SerializeField] private TextMeshProUGUI message;
    [SerializeField] private GameObject panneauAccueil;
    [SerializeField] private GameObject boutonRejouer;
    [SerializeField] private GameObject panneauVictoire;
    [SerializeField] private TextMeshProUGUI resultatVictoire;
    private int secondesAffichees = -1;
    private string messageAccueil;
    private Coroutine affichageVictoire;

    /// <summary>
    /// Abonne l’interface aux événements de la manche.
    /// </summary>
    private void OnEnable()
    {
        course.MancheCommencee += AfficherMancheEnCours;
        course.MancheReinitialisee += AfficherAccueil;
        course.BaliseCollectee += AfficherCollecte;
        course.MancheTerminee += AfficherResultat;
    }

    /// <summary>
    /// Désabonne l’interface des événements de la manche.
    /// </summary>
    private void OnDisable()
    {
        course.MancheCommencee -= AfficherMancheEnCours;
        course.MancheReinitialisee -= AfficherAccueil;
        course.BaliseCollectee -= AfficherCollecte;
        course.MancheTerminee -= AfficherResultat;
    }

    /// <summary>
    /// Mémorise le message d’accueil et prépare son affichage.
    /// </summary>
    private void Start()
    {
        messageAccueil = message.text;
        AfficherAccueil();
    }

    /// <summary>
    /// Rétablit l’accueil et remet à zéro les informations de la manche affichée.
    /// </summary>
    private void AfficherAccueil()
    {
        if (affichageVictoire != null)
        {
            StopCoroutine(affichageVictoire);
            affichageVictoire = null;
        }
        panneauVictoire.SetActive(false);
        chrono.gameObject.SetActive(false);
        boutonRejouer.SetActive(false);
        panneauAccueil.SetActive(true);
        message.text = messageAccueil;
        AfficherCollecte(0, 0);
    }

    /// <summary>
    /// Affiche le chrono et rend le bouton Rejouer accessible.
    /// </summary>
    private void AfficherMancheEnCours()
    {
        chrono.gameObject.SetActive(true);
        panneauAccueil.SetActive(false);
        boutonRejouer.SetActive(true);
    }

    /// <summary>
    /// Met à jour le texte du chrono quand la seconde affichée change.
    /// </summary>
    private void LateUpdate()
    {
        int secondes = ArrondirSecondes(course.TempsRestant);
        if (secondes == secondesAffichees) return;
        secondesAffichees = secondes;
        chrono.text = secondes + " s";
    }

    /// <summary>
    /// Actualise le compteur et indique quand la sortie est accessible.
    /// </summary>
    /// <param name="nombre">Le nombre de balises déjà collectées.</param>
    /// <param name="total">La somme des points de collecte.</param>
    private void AfficherCollecte(int nombre, int total)
    {
        compteur.text = $"BALISES   {nombre} / {CourseBalises.NombreBalises}      POINTS   {total}";
        if (nombre == CourseBalises.NombreBalises)
            message.text = "Six balises ! Approche du portail pour l’ouvrir.";
    }

    /// <summary>
    /// Affiche la victoire ou le message d’expiration du chrono.
    /// </summary>
    /// <param name="reussite">Indique si le pilote a terminé le parcours.</param>
    private void AfficherResultat(bool reussite)
    {
        if (!reussite)
        {
            message.text = "Temps écoulé. Réessaie le parcours !";
            return;
        }

        message.text = "";
        int duree = ArrondirSecondes(CourseBalises.DureeManche - course.TempsRestant);
        affichageVictoire = StartCoroutine(AfficherVictoire(duree));
    }

    /// <summary>Conserve la seconde entamée dans l’affichage.</summary>
    /// <param name="duree">La durée à afficher, exprimée en secondes.</param>
    /// <returns>Le nombre entier de secondes arrondi vers le haut.</returns>
    private int ArrondirSecondes(float duree)
    {
        int secondes = (int)duree;
        if (secondes < duree)
        {
            secondes++;
        }
        return secondes;
    }

    /// <summary>L’Animator ouvre le panneau. La coroutine ajoute le résultat après le titre.</summary>
    /// <param name="duree">Le temps de la manche à afficher, en secondes.</param>
    /// <returns>La séquence qui affiche le titre puis le résultat.</returns>
    private IEnumerator AfficherVictoire(int duree)
    {
        resultatVictoire.text = "Parcours terminé !";
        panneauVictoire.SetActive(true);
        yield return new WaitForSeconds(0.25f);
        resultatVictoire.text = "Parcours terminé !\n" + duree + " s   ·   " + CourseBalises.NombreBalises + " balises";
        affichageVictoire = null;
    }
}
