using UnityEngine;

/// <summary>Définit la valeur commune aux balises d’une même variante.</summary>
public class ProfilBalise : ScriptableObject
{
    [SerializeField] private int valeur = 1;
    /// <summary>
    /// Indique le nombre de points attribués pour cette variante de balise.
    /// </summary>
    public int Valeur => valeur;
}
