using System;
using UnityEngine;

/// <summary>Applique les règles de la manche et conserve la progression du pilote.</summary>
public class CourseBalises : MonoBehaviour
{
    public const int DureeManche = 120;
    public const int NombreBalises = 6;

    [SerializeField, Tooltip("Objet contrôlé par la personne qui joue.")]
    private CommandeParcours pilote;
    [SerializeField, Tooltip("Animator qui commande le voyant et le panneau du portail.")]
    private Animator sortie;
    [SerializeField, Tooltip("Distance à laquelle le portail se lève une fois les balises réunies.")]
    private float distanceOuverture = 6.5f;
    [SerializeField] private SuiviPilote cameraDuParcours;
    [SerializeField] private GameObject[] balises;
    [SerializeField] private ObstacleOscillant[] barrages;

    private Vector3 positionDepart;
    private Vector3 repere;
    private int collecte;
    private int points;
    private bool mancheCommencee;
    private bool mancheTerminee;
    private bool ouvertureDeclenchee;

    /// <summary>Prévient l’interface et l’audio que la manche a commencé.</summary>
    public event Action MancheCommencee;

    /// <summary>Prévient l’interface et l’audio que le parcours revient à l’accueil.</summary>
    public event Action MancheReinitialisee;

    /// <summary>Communique à l’interface et au son le total de balises et de points.</summary>
    public event Action<int, int> BaliseCollectee;

    /// <summary>Communique la réussite ou l’expiration de la manche.</summary>
    public event Action<bool> MancheTerminee;
    /// <summary>
    /// Indique si le pilote est dans une manche active.
    /// </summary>
    public bool EnCours => mancheCommencee && !mancheTerminee;
    /// <summary>
    /// Indique le nombre de secondes restantes dans la manche.
    /// </summary>
    public float TempsRestant { get; private set; }

    /// <summary>
    /// Mémorise le départ et attend le clic sur Jouer avant d’activer le pilote.
    /// </summary>
    private void Awake()
    {
        positionDepart = pilote.transform.position;
        repere = positionDepart;
        TempsRestant = DureeManche;
        pilote.enabled = false;
    }

    /// <summary>Rétablit le parcours et revient à l’écran d’accueil.</summary>
    public void Rejouer()
    {
        if (!mancheCommencee) return;

        mancheCommencee = false;
        mancheTerminee = false;
        ouvertureDeclenchee = false;
        collecte = 0;
        points = 0;
        TempsRestant = DureeManche;
        repere = positionDepart;
        pilote.enabled = false;
        pilote.Replacer(positionDepart);
        cameraDuParcours.ReplacerAuDepart(positionDepart);

        foreach (GameObject balise in balises)
        {
            balise.SetActive(true);
        }
        foreach (ObstacleOscillant barrage in barrages)
        {
            barrage.ReplacerAuDepart();
        }
        sortie.SetBool("Ouverte", false);
        MancheReinitialisee?.Invoke();
    }

    /// <summary>Démarre le chrono et rend le pilote contrôlable à la première activation.</summary>
    public void Commencer()
    {
        if (mancheCommencee) return;

        mancheCommencee = true;
        pilote.enabled = true;
        MancheCommencee?.Invoke();
    }

    /// <summary>
    /// Décompte le temps et ouvre la sortie si le pilote s’en approche avec les six balises.
    /// </summary>
    private void Update()
    {
        if (!EnCours) return;
        TempsRestant = Mathf.Max(0, TempsRestant - Time.deltaTime);
        if (TempsRestant <= 0)
        {
            Terminer(false);
            return;
        }

        if (ouvertureDeclenchee || collecte < NombreBalises) return;

        // Le portail se lève lorsque le pilote est assez proche pour voir le panneau bouger.
        Vector3 ecart = sortie.transform.position - pilote.transform.position;
        ecart.y = 0f;
        if (ecart.sqrMagnitude > distanceOuverture * distanceOuverture) return;

        ouvertureDeclenchee = true;
        sortie.SetBool("Ouverte", true);
    }

    /// <summary>Ajoute les points de la balise et rend l’ouverture possible après la sixième collecte.</summary>
    /// <param name="valeur">Le nombre de points rapportés par la balise.</param>
    public void Ramasser(int valeur)
    {
        if (!EnCours || collecte >= NombreBalises) return;
        collecte++;
        points += valeur;

        BaliseCollectee?.Invoke(collecte, points);
    }

    /// <summary>Enregistre un repère en avant du précédent lorsque son sol est détecté.</summary>
    /// <param name="point">La position proposée pour le prochain repère.</param>
    public void ActiverRepere(Vector3 point)
    {
        // L’axe Z mesure la progression dans les six secteurs.
        Vector3 positionSecurisee;
        if (point.z > repere.z && pilote.EssayerPositionDeRetour(point, out positionSecurisee))
        {
            repere = positionSecurisee;
        }
    }

    /// <summary>
    /// Replace le pilote au dernier repère enregistré.
    /// </summary>
    public void Revenir()
    {
        pilote.Replacer(repere);
    }

    /// <summary>
    /// Valide la victoire si le pilote franchit la sortie ouverte pendant la manche.
    /// </summary>
    public void Franchir()
    {
        if (ouvertureDeclenchee && EnCours) Terminer(true);
    }

    /// <summary>
    /// Arrête le pilote et communique le résultat de la manche.
    /// </summary>
    /// <param name="reussite">Indique si le pilote a atteint la sortie à temps.</param>
    private void Terminer(bool reussite)
    {
        mancheTerminee = true;
        pilote.Replacer(pilote.transform.position);
        pilote.enabled = false;
        MancheTerminee?.Invoke(reussite);
    }
}
