using UnityEngine;
using UnityEngine.UI;

/// <summary>Réagit aux événements de la manche et applique le réglage du volume.</summary>
public sealed class SonParcours : MonoBehaviour
{
    private const string PreferenceVolume = "ParcoursVolume";
    public const string ParametreVolume = "VolumeGeneral";

    [SerializeField] private CourseBalises course;
    [SerializeField] private AudioSource effets;
    [SerializeField] private AudioSource musique;
    [SerializeField] private AudioClip bip;
    [SerializeField] private Slider volume;

    private void Start()
    {
        float niveau = Mathf.Clamp01(PlayerPrefs.GetFloat(PreferenceVolume, 0.75f));
        volume.SetValueWithoutNotify(niveau);
        ReglerVolume(niveau);
    }

    // Les effets sonores écoutent la manche sans intervenir dans ses règles.
    private void OnEnable()
    {
        course.BaliseCollectee += JouerCollecte;
        course.MancheTerminee += ArreterMusique;
    }

    private void OnDisable()
    {
        course.BaliseCollectee -= JouerCollecte;
        course.MancheTerminee -= ArreterMusique;
    }

    private void JouerCollecte(int nombre, int total) => effets.PlayOneShot(bip);
    private void ArreterMusique(bool reussite) => musique.Stop();

    public void ReglerVolume(float niveau)
    {
        niveau = Mathf.Clamp01(niveau);
        PlayerPrefs.SetFloat(PreferenceVolume, niveau);
        // Le curseur est linéaire. Le mixeur attend une valeur en décibels.
        float decibels = 20f * Mathf.Log10(Mathf.Max(niveau, 0.0001f));
        musique.outputAudioMixerGroup.audioMixer.SetFloat(ParametreVolume, decibels);
    }
}
