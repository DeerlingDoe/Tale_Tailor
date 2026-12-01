using UnityEngine;

//Permet de créer les différents livres directement dans la hierarchie.
[CreateAssetMenu(fileName = "NewBook", menuName = "Catalogue/Book")]

public class BookDataSO : ScriptableObject
{
    public string title;
    public Sprite cover;
    [TextArea(4, 12)] public string summary;
}
