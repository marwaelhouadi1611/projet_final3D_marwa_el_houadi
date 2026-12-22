using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

/// <summary>Réagit aux événements de la manche et applique le réglage du volume.</summary>
public class SonParcours : MonoBehaviour
{
    private const float minVolumeDecibel = -80f;
    private const float maxVolumeDecibel = 0f;
    public const string ParametreVolume = "VolumeGeneral";

    [SerializeField] private CourseBalises course;
    [SerializeField] private AudioSource effets;
    [SerializeField] private AudioSource musique;
    [SerializeField] private AudioMixer mixeur;
    [SerializeField] private Slider volume;

    /// <summary>
    /// Applique le volume initial choisi dans l’Inspecteur du curseur.
    /// </summary>
    private void Start()
    {
        ReglerVolume(volume.value);
    }

    /// <summary>
    /// Abonne les sources audio aux événements de la manche.
    /// </summary>
    private void OnEnable()
    {
        course.MancheCommencee += DemarrerMusique;
        course.MancheReinitialisee += ArreterSons;
        course.BaliseCollectee += JouerCollecte;
        course.MancheTerminee += ArreterMusique;
    }

    /// <summary>
    /// Désabonne les sources audio des événements de la manche.
    /// </summary>
    private void OnDisable()
    {
        course.MancheCommencee -= DemarrerMusique;
        course.MancheReinitialisee -= ArreterSons;
        course.BaliseCollectee -= JouerCollecte;
        course.MancheTerminee -= ArreterMusique;
    }

    /// <summary>
    /// Lance la musique au début de la manche.
    /// </summary>
    private void DemarrerMusique()
    {
        musique.Play();
    }

    /// <summary>
    /// Joue l’effet sonore quand une balise est ramassée.
    /// </summary>
    /// <param name="nombre">Le nombre de balises transmis par l’événement.</param>
    /// <param name="total">Le total des points transmis par l’événement.</param>
    private void JouerCollecte(int nombre, int total)
    {
        effets.Play();
    }

    /// <summary>
    /// Arrête la musique à la fin de la manche quel que soit son résultat.
    /// </summary>
    /// <param name="reussite">Indique si la manche se termine par une victoire.</param>
    private void ArreterMusique(bool reussite)
    {
        musique.Stop();
    }

    /// <summary>
    /// Arrête la musique et l’effet de collecte au retour à l’accueil.
    /// </summary>
    private void ArreterSons()
    {
        musique.Stop();
        effets.Stop();
    }

    /// <summary>
    /// Applique au mixeur la valeur choisie sur le curseur.
    /// </summary>
    /// <param name="niveau">La valeur du curseur entre zéro et un.</param>
    public void ReglerVolume(float niveau)
    {
        float decibels = ConvertirLineaireVersExponentiel(niveau);
        mixeur.SetFloat(ParametreVolume, decibels);
    }

    /// <summary>
    /// Convertit le pourcentage linéaire du bouton vers le bon niveau de
    /// décibels afin que l’effet du contrôle corresponde au volume entendu.
    /// {==/// <remarks>==}
    /// Code emprunté de:https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/sons/?h=mus#gerer-lintensite-sonore
    /// {==</remarks>==}
    ///</summary>
    /// <param name="volumeLineaire">Le pourcentage de puissance sonore à affecter.</param>
    /// <returns>Le nombre de décibels qui correspond à cet effet.</returns>
    private float ConvertirLineaireVersExponentiel(float volumeLineaire)
    {
        float minDb = minVolumeDecibel / 10.0f - 12.0f;
        float maxDb = maxVolumeDecibel / 10.0f - 12.0f;
        float etenduDb = maxDb - minDb;
        float echelleExponentielle = Mathf.Lerp(1.0f, Mathf.Pow(3.321928f, etenduDb), volumeLineaire);
        float pourcentageLog = Mathf.Log(echelleExponentielle, 3.321928f) / etenduDb;
        float volumeDB = Mathf.Lerp(minVolumeDecibel, maxVolumeDecibel, pourcentageLog);
        return volumeDB;
    }
}
