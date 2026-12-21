using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Lit les intentions du pilote et les applique à son corps physique.</summary>
[RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
public sealed class CommandeParcours : MonoBehaviour
{
    [SerializeField] private LayerMask sol;
    [SerializeField, Min(0)] private float vitesseDeplacement = 7f;
    [SerializeField, Min(0)] private float vitesseSaut = 7.4f;
    [SerializeField, Min(0), Tooltip("Temps pendant lequel un appui sur Espace attend un atterrissage.")]
    private float delaiAvantAtterrissage = 0.16f;
    [SerializeField, Min(0), Tooltip("Temps pendant lequel le pilote peut encore sauter après le bord.")]
    private float delaiApresLeBord = 0.12f;
    private Rigidbody corps;
    private PlayerInput commandes;
    private Vector2 directionDemandee;
    private float demandeValideJusqua = float.NegativeInfinity;
    private float appuiValideJusqua = float.NegativeInfinity;

    private void Awake()
    {
        corps = GetComponent<Rigidbody>();
        commandes = GetComponent<PlayerInput>();
    }

    private void OnEnable() => commandes.onActionTriggered += LireCommande;

    private void OnDisable()
    {
        commandes.onActionTriggered -= LireCommande;
        directionDemandee = Vector2.zero;
        EffacerSaut();
    }

    private void LireCommande(InputAction.CallbackContext contexte)
    {
        if (contexte.action.actionMap.name != "Player") return;

        if (contexte.action.name == "Move")
            directionDemandee = contexte.ReadValue<Vector2>();
        else if (contexte.action.name == "Jump" && contexte.performed)
            demandeValideJusqua = Time.time + delaiAvantAtterrissage;
    }

    private void FixedUpdate()
    {
        Vector2 direction = Vector2.ClampMagnitude(directionDemandee, 1f);
        Vector3 vitesse = new Vector3(direction.x * vitesseDeplacement, corps.linearVelocity.y, direction.y * vitesseDeplacement);
        float maintenant = Time.time;

        // Un appui récent et une demande récente suffisent, quel que soit leur ordre.
        if (vitesse.y <= 0.1f && Physics.CheckSphere(corps.position + Vector3.down * 0.9f, 0.18f, sol,
            QueryTriggerInteraction.Ignore))
            appuiValideJusqua = maintenant + delaiApresLeBord;

        if (maintenant <= demandeValideJusqua && maintenant <= appuiValideJusqua)
        {
            vitesse.y = vitesseSaut;
            EffacerSaut();
        }
        corps.linearVelocity = vitesse;
    }

    public void Replacer(Vector3 point)
    {
        corps.position = point;
        corps.linearVelocity = Vector3.zero;
        EffacerSaut();
    }

    private void EffacerSaut()
    {
        demandeValideJusqua = float.NegativeInfinity;
        appuiValideJusqua = float.NegativeInfinity;
    }
}
