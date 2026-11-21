using NUnit.Framework.Constraints;
using System.Text.RegularExpressions;
using UnityEngine;

public class Card : MonoBehaviour
{
    [SerializeField] private MeshRenderer cardMeshRenderer;
    [SerializeField] private Material mysteryMaterial;
    public CardColor color { get; private set; }
    public bool OnBelt = true;

    public bool IsMystery { get; private set;}
    public bool IsRevealed { get; private set;}
    private Material actualMaterial;
    public void Intialize(CardColor col,Material mat,bool mystery = false)
    {
        color = col;
        actualMaterial = mat;
        IsMystery = mystery;
        IsRevealed = !mystery;
        OnBelt = false;
        //cardMeshRenderer.material = mat;
        ApplyVisual();
    }
    void ApplyVisual()
    {
        if (cardMeshRenderer == null) return;
        cardMeshRenderer.sharedMaterial = IsMystery && !IsRevealed && mysteryMaterial != null ? mysteryMaterial : actualMaterial;
    }
    private void OnMouseDown()
    {
        if (IsMystery && !IsRevealed && !OnBelt)
            Reveal();
    }
    void Reveal()
    {
        if (!IsMystery || IsRevealed)
            return;

        IsRevealed = true;
        ApplyVisual();
    }

}
