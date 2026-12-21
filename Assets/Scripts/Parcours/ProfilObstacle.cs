using UnityEngine;

/// <summary>
/// Regroupe les réglages de déplacement partagés par des barrages.
/// </summary>
public class ProfilObstacle : ScriptableObject
{
    private const float DureeMinimale = 0.02f;

    [SerializeField] private float amplitude = 3f;
    [SerializeField, Tooltip("Durée d’un trajet à l’aller ou au retour.")]
    private float periode = 2f;
    [SerializeField] private float pause = 1f;

    /// <summary>
    /// Indique la distance parcourue entre les deux extrémités.
    /// </summary>
    public float Amplitude => amplitude;
    /// <summary>
    /// Indique la durée d’un déplacement entre les deux extrémités, en secondes.
    /// </summary>
    public float Periode => Mathf.Max(DureeMinimale, periode);
    /// <summary>
    /// Indique le temps d’arrêt du barrage à l’extrémité, en secondes.
    /// </summary>
    public float Pause => Mathf.Max(DureeMinimale, pause);
}
