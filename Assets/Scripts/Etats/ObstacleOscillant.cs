using UnityEngine;

/// <summary>Déplace un barrage cinématique selon les trois états de son cycle.</summary>
[RequireComponent(typeof(Rigidbody))]
public class ObstacleOscillant : MonoBehaviour
{
    [SerializeField] private ProfilObstacle profil;
    private Rigidbody corps;
    private Vector3 origine;
    private Vector3 trajet;
    private EtatBalayage etat;
    private EtatBalayage premierEtat;

    /// <summary>
    /// Récupère le Rigidbody qui déplace le barrage.
    /// </summary>
    private void Awake()
    {
        corps = GetComponent<Rigidbody>();
    }

    /// <summary>
    /// Mémorise la position de départ et prépare le cycle aller, pause et retour.
    /// </summary>
    private void Start()
    {
        origine = corps.position;
        trajet = transform.right * profil.Amplitude;
        EtatAllerBalayage aller = new EtatAllerBalayage(profil.Periode);
        EtatPauseBalayage pause = new EtatPauseBalayage(profil.Pause);
        EtatRetourBalayage retour = new EtatRetourBalayage(profil.Periode);
        aller.Suivant = pause;
        pause.Suivant = retour;
        retour.Suivant = aller;

        premierEtat = aller;
        etat = premierEtat;
    }

    /// <summary>
    /// Replace le barrage à sa position initiale et redémarre son premier état.
    /// </summary>
    public void ReplacerAuDepart()
    {
        corps.position = origine;
        etat = premierEtat;
        etat.Entrer();
    }

    /// <summary>
    /// Déplace le barrage à chaque pas de physique et passe à l’état suivant au besoin.
    /// </summary>
    private void FixedUpdate()
    {
        float positionSurTrajet = etat.Avancer(Time.fixedDeltaTime);
        corps.MovePosition(origine + trajet * positionSurTrajet);

        if (etat.EstTermine)
        {
            etat = etat.Suivant;
            etat.Entrer();
        }
    }
}

/// <summary>Définit le déroulement commun des trois états du barrage.</summary>
abstract class EtatBalayage
{
    private float duree;
    private float temps;

    /// <summary>
    /// Crée un état de balayage de durée déterminée.
    /// </summary>
    /// <param name="duree">La durée de l’état en secondes.</param>
    protected EtatBalayage(float duree)
    {
        this.duree = duree;
    }

    /// <summary>
    /// Désigne l’état à exécuter une fois l’état courant terminé.
    /// </summary>
    public EtatBalayage Suivant { get; set; }
    /// <summary>
    /// Indique si la durée de l’état est écoulée.
    /// </summary>
    public bool EstTermine => temps >= duree;

    /// <summary>
    /// Remet à zéro le temps passé dans cet état.
    /// </summary>
    public void Entrer()
    {
        temps = 0f;
    }

    /// <summary>
    /// Fait progresser l’état d’un pas de simulation.
    /// </summary>
    /// <param name="pas">Le temps écoulé depuis le dernier pas, en secondes.</param>
    /// <returns>La position normalisée du barrage sur son trajet.</returns>
    public float Avancer(float pas)
    {
        temps = Mathf.Min(temps + pas, duree);
        return CalculerPosition(temps / duree);
    }

    /// <summary>
    /// Détermine la position du barrage selon la progression de l’état.
    /// </summary>
    /// <param name="fraction">La progression de l’état entre zéro et un.</param>
    /// <returns>La position normalisée du barrage sur son trajet.</returns>
    protected abstract float CalculerPosition(float fraction);
}

/// <summary>
/// Déplace le barrage du départ à l’extrémité de son trajet.
/// </summary>
class EtatAllerBalayage : EtatBalayage
{
    /// <summary>
    /// Crée l’état de déplacement à l’aller.
    /// </summary>
    /// <param name="duree">La durée de l’aller en secondes.</param>
    public EtatAllerBalayage(float duree) : base(duree) { }
    /// <summary>
    /// Applique la progression propre à cet état du barrage.
    /// </summary>
    /// <param name="fraction">La progression de l’état entre zéro et un.</param>
    /// <returns>La position normalisée du barrage sur son trajet.</returns>
    protected override float CalculerPosition(float fraction)
    {
        return Mathf.Lerp(0f, 1f, fraction);
    }
}

/// <summary>
/// Maintient le barrage à l’extrémité de son trajet pendant la pause.
/// </summary>
class EtatPauseBalayage : EtatBalayage
{
    /// <summary>
    /// Crée l’état d’arrêt à l’extrémité du trajet.
    /// </summary>
    /// <param name="duree">La durée de la pause en secondes.</param>
    public EtatPauseBalayage(float duree) : base(duree) { }
    /// <summary>
    /// Applique la progression propre à cet état du barrage.
    /// </summary>
    /// <param name="fraction">La progression de l’état entre zéro et un.</param>
    /// <returns>La position normalisée du barrage sur son trajet.</returns>
    protected override float CalculerPosition(float fraction)
    {
        return 1f;
    }
}

/// <summary>
/// Ramène le barrage à sa position de départ.
/// </summary>
class EtatRetourBalayage : EtatBalayage
{
    /// <summary>
    /// Crée l’état de déplacement au retour.
    /// </summary>
    /// <param name="duree">La durée du retour en secondes.</param>
    public EtatRetourBalayage(float duree) : base(duree) { }
    /// <summary>
    /// Applique la progression propre à cet état du barrage.
    /// </summary>
    /// <param name="fraction">La progression de l’état entre zéro et un.</param>
    /// <returns>La position normalisée du barrage sur son trajet.</returns>
    protected override float CalculerPosition(float fraction)
    {
        return Mathf.Lerp(1f, 0f, fraction);
    }
}
