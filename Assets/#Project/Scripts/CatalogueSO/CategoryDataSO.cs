using System.IO;
using UnityEngine;

//Permet de créer des catégories directement dans la hiérarchie
[CreateAssetMenu(fileName = "NewCategory", menuName = "Catalogue/Category")]

public class CategoryDataSO : ScriptableObject
{
   public string categoryName;
   public Sprite icon;
   public BookDataSO[] books;
   
}
