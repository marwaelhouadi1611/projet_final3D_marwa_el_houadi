using UnityEngine;

/// <summary>Regroupe l’amplitude et les durées d’un cycle de balayage.</summary>
[CreateAssetMenu(menuName = "Parcours/Profil d’obstacle")]
public sealed class ProfilObstacle : ScriptableObject
{
    [SerializeField] private float amplitude = 3f;
    [SerializeField] private float periode = 2f;
    [SerializeField] private float pause = 1f;
    public float Amplitude => amplitude;
    public float Periode => periode;
    public float Pause => pause;
}
