using System.Collections;
using UnityEngine;

/// <summary>Déplace un barrage cinématique selon les trois états de son cycle.</summary>
[RequireComponent(typeof(Rigidbody))]
public sealed class ObstacleOscillant : MonoBehaviour
{
    private enum Etat { Aller, Pause, Retour }
    [SerializeField] private ProfilObstacle profil;
    private Rigidbody corps;

    private void Awake() => corps = GetComponent<Rigidbody>();
    private void Start() => StartCoroutine(Balayer());

    // La coroutine exécute un cycle complet et déplace le corps au rythme de la physique.
    private IEnumerator Balayer()
    {
        Vector3 origine = corps.position;
        Vector3 axe = transform.right;
        Etat etat = Etat.Aller;
        float progression = 0f;
        var physique = new WaitForFixedUpdate();
        while (true)
        {
            float duree = etat == Etat.Pause ? profil.Pause : profil.Periode;
            progression = Mathf.Min(duree, progression + Time.fixedDeltaTime);
            float fraction = Mathf.SmoothStep(0f, 1f, progression / duree);
            float decalage = etat switch
            {
                Etat.Aller => fraction,
                Etat.Pause => 1f,
                _ => 1f - fraction
            };
            corps.MovePosition(origine + axe * profil.Amplitude * decalage);
            if (progression >= duree)
            {
                etat = etat switch { Etat.Aller => Etat.Pause, Etat.Pause => Etat.Retour, _ => Etat.Aller };
                progression = 0f;
            }
            yield return physique;
        }
    }
}
