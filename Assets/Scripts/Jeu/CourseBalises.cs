using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Applique les règles de la manche et conserve la progression du pilote.</summary>
public sealed class CourseBalises : MonoBehaviour
{
    public const int DureeManche = 120;
    public const int NombreBalises = 6;

    [SerializeField, Tooltip("Objet contrôlé par la personne qui joue.")]
    private CommandeParcours pilote;
    [SerializeField, Tooltip("Animator qui commande le voyant et le panneau du portail.")]
    private Animator sortie;
    [SerializeField, Tooltip("Collider qui bloque le portail avant la sixième balise.")]
    private Collider obstacleSortie;

    private Vector3 repere;
    private int collecte;
    private int points;
    private bool ouverte;
    private bool finie;

    public event Action<int, int> BaliseCollectee;
    public event Action<bool> MancheTerminee;
    public bool EnCours => !finie;
    public float TempsRestant { get; private set; }

    private void Awake()
    {
        repere = pilote.transform.position;
        TempsRestant = DureeManche;
    }

    private void Update()
    {
        if (finie) return;
        TempsRestant = Mathf.Max(0, TempsRestant - Time.deltaTime);
        if (TempsRestant <= 0)
            Terminer(false);
    }

    public void Ramasser(int valeur)
    {
        collecte++;
        points += valeur;
        if (collecte == NombreBalises)
        {
            ouverte = true;
            sortie.SetBool("Ouverte", true);
            obstacleSortie.enabled = false;
        }
        BaliseCollectee?.Invoke(collecte, points);
    }

    public void ActiverRepere(Vector3 point)
    {
        // Revenir en arrière pour une balise laisse le point de contrôle le plus avancé disponible.
        if (point.z > repere.z) repere = point;
    }

    public void Revenir() => pilote.Replacer(repere);

    public void Franchir()
    {
        if (ouverte && !finie) Terminer(true);
    }

    private void Terminer(bool reussite)
    {
        finie = true;
        pilote.Replacer(pilote.transform.position);
        pilote.enabled = false;
        MancheTerminee?.Invoke(reussite);
    }

    public void Rejouer() => SceneManager.LoadScene(gameObject.scene.name);
}
