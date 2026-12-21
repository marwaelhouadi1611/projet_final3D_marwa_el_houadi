using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Lit les intentions du pilote et les applique à son corps physique.</summary>
[RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
public class CommandeParcours : MonoBehaviour
{
    private const float ToleranceHauteurRepere = 0.65f;
    private const float MargeAuSol = 0.02f;

    [Tooltip("Couches de collision utilisées pour le saut et les repères de retour.")]
    [SerializeField] private LayerMask sol;
    [SerializeField] private float vitesseDeplacement = 7f;
    [SerializeField] private float vitesseSaut = 7.4f;
    [SerializeField, Tooltip("Distance entre le centre du pilote et ses pieds.")]
    private float hauteurDesPieds = 1f;
    [SerializeField, Tooltip("Temps pendant lequel un appui sur Espace attend un atterrissage.")]
    private float delaiAvantAtterrissage = 0.16f;
    [SerializeField, Tooltip("Temps pendant lequel le pilote peut encore sauter après le bord.")]
    private float delaiApresLeBord = 0.12f;
    private Rigidbody corps;
    private PlayerInput commandes;
    private InputAction actionDeplacement;
    private InputAction actionSaut;
    private Vector2 directionDemandee;
    private float tempsPourSauter;
    private float tempsAppuiRestant;

    /// <summary>
    /// Récupère le Rigidbody du pilote et le composant PlayerInput.
    /// </summary>
    private void Awake()
    {
        corps = GetComponent<Rigidbody>();
        commandes = GetComponent<PlayerInput>();
    }

    /// <summary>
    /// Abonne le pilote aux actions de déplacement et de saut.
    /// </summary>
    private void OnEnable()
    {
        actionDeplacement = commandes.actions.FindAction("Player/Move");
        actionSaut = commandes.actions.FindAction("Player/Jump");
        actionDeplacement.performed += LireDeplacement;
        actionDeplacement.canceled += ArreterDeplacement;
        actionSaut.performed += DemanderSaut;
    }

    /// <summary>
    /// Désabonne les actions et efface les commandes encore en attente.
    /// </summary>
    private void OnDisable()
    {
        actionDeplacement.performed -= LireDeplacement;
        actionDeplacement.canceled -= ArreterDeplacement;
        actionSaut.performed -= DemanderSaut;
        directionDemandee = Vector2.zero;
        EffacerSaut();
    }

    /// <summary>
    /// Mémorise la direction demandée au clavier.
    /// </summary>
    /// <param name="contexte">Le contexte de l’action contenant la direction saisie.</param>
    private void LireDeplacement(InputAction.CallbackContext contexte)
    {
        directionDemandee = contexte.ReadValue<Vector2>();
    }

    /// <summary>
    /// Efface la direction quand la commande est relâchée.
    /// </summary>
    /// <param name="contexte">Le contexte de l’annulation de l’action de déplacement.</param>
    private void ArreterDeplacement(InputAction.CallbackContext contexte)
    {
        directionDemandee = Vector2.zero;
    }

    /// <summary>
    /// Mémorise brièvement la demande pour autoriser le saut dès qu’un appui est disponible.
    /// </summary>
    /// <param name="contexte">Le contexte de l’action de saut déclenchée au clavier.</param>
    private void DemanderSaut(InputAction.CallbackContext contexte)
    {
        tempsPourSauter = delaiAvantAtterrissage + Time.fixedDeltaTime;
    }

    /// <summary>
    /// Vérifie l’appui du pilote et applique son déplacement et son saut au Rigidbody.
    /// // Documentation Unity 6000.5 — Rigidbody.linearVelocity
    /// https://docs.unity.com/en-us/engine/6000.5/script-reference/unityengine/rigidbody/linearvelocity
    /// </summary>
    private void FixedUpdate()
    {
        Vector2 direction = directionDemandee;
        if (direction.sqrMagnitude > 1f)
        {
            direction = direction.normalized;
        }
        Vector3 vitesseActuelle = corps.linearVelocity;
        Vector3 vitesse = new Vector3(direction.x * vitesseDeplacement, vitesseActuelle.y, direction.y * vitesseDeplacement);

        // L’appui doit se trouver sous le pilote, sur une couche de sol.
        Ray rayon = new Ray(corps.position, Vector3.down);
        RaycastHit appui;
        if (vitesseActuelle.y <= 0.1f && Physics.Raycast(rayon, out appui, hauteurDesPieds + 0.10f, sol))
        {
            tempsAppuiRestant = delaiApresLeBord + Time.fixedDeltaTime;
        }

        if (tempsPourSauter > 0f && tempsAppuiRestant > 0f)
        {
            vitesse.y = vitesseSaut;
            EffacerSaut();
        }

        corps.AddForce(vitesse - vitesseActuelle, ForceMode.VelocityChange);
        tempsPourSauter = Mathf.Max(0f, tempsPourSauter - Time.fixedDeltaTime);
        tempsAppuiRestant = Mathf.Max(0f, tempsAppuiRestant - Time.fixedDeltaTime);
    }

    /// <summary>Calcule un retour juste au-dessus de la surface solide sous le repère.</summary>
    /// <param name="repere">La position du repère à vérifier.</param>
    /// <param name="position">La position de réapparition calculée au-dessus du sol.</param>
    /// <returns>Vrai si un rayon détecte une surface solide sous le repère.</returns>
    public bool EssayerPositionDeRetour(Vector3 repere, out Vector3 position)
    {
        Vector3 origine = repere + Vector3.up * (ToleranceHauteurRepere - hauteurDesPieds);
        position = Vector3.zero;

        Ray rayon = new Ray(origine, Vector3.down);
        RaycastHit appui;
        if (!Physics.Raycast(rayon, out appui, 2f * ToleranceHauteurRepere, sol))
            return false;

        position = appui.point + Vector3.up * (hauteurDesPieds + MargeAuSol);
        return true;
    }

    /// <summary>Replace le pilote et efface son élan ainsi que la demande de saut en attente.</summary>
    /// <param name="point">La position à laquelle replacer le pilote.</param>
    public void Replacer(Vector3 point)
    {
        corps.position = point;
        corps.linearVelocity = Vector3.zero;
        EffacerSaut();
    }

    /// <summary>
    /// Annule la demande de saut et le délai accordé après un appui.
    /// </summary>
    private void EffacerSaut()
    {
        tempsPourSauter = 0f;
        tempsAppuiRestant = 0f;
    }
}
