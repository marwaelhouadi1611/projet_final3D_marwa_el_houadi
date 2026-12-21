using UnityEngine;

/// <summary>Suit la position du pilote après la mise à jour de ses déplacements.</summary>
public sealed class SuiviPilote : MonoBehaviour
{
    [SerializeField] private Transform cible;
    [SerializeField] private Vector3 decalage = new Vector3(0, 13, -11);
    [SerializeField, Min(0)] private float rapidite = 9f;

    private void LateUpdate()
    {
        Vector3 objectif = cible.position + decalage;
        transform.position = Vector3.Lerp(transform.position, objectif, 1f - Mathf.Exp(-rapidite * Time.deltaTime));
    }
}
