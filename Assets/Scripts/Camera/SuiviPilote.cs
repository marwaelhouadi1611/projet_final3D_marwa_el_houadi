using UnityEngine;

/// <summary>Suit la position du pilote après la mise à jour de ses déplacements.</summary>

public class SuiviPilote : MonoBehaviour
{
    [SerializeField] private Transform cible;
    [SerializeField] private Vector3 decalage = new Vector3(0, 13, -11);
    [SerializeField] private float rapidite = 9f;

    /// <summary>
    /// Replace immédiatement la caméra à son point de vue de départ.
    /// </summary>
    /// <param name="positionDepart">La position de départ du pilote.</param>
    public void ReplacerAuDepart(Vector3 positionDepart)
    {
        transform.position = positionDepart + decalage;
    }

    /// <summary>
    /// Actualise la position de la caméra après le déplacement du pilote.
    /// </summary>
    private void LateUpdate()
    {
        Vector3 objectif = cible.position + decalage;
        float fraction = Mathf.Clamp01(rapidite * Time.deltaTime);
        transform.position = transform.position * (1f - fraction) + objectif * fraction;
    }
}
