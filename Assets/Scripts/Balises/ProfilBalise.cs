using UnityEngine;

/// <summary>Décrit la valeur et la couleur communes aux balises d’une même variante.</summary>
[CreateAssetMenu(menuName = "Parcours/Profil de balise")]
public sealed class ProfilBalise : ScriptableObject
{
    [SerializeField] private int valeur = 1;
    [SerializeField] private Color couleur = Color.cyan;
    public int Valeur => valeur;
    public Color Couleur => couleur;
}
