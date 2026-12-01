using Unity.VisualScripting;
using UnityEngine;

public class CategoriesPage : MonoBehaviour
{
    [SerializeField] private RectTransform container; // L'objet empty sur lequel j'ai mis le grid layout

    [SerializeField] private CategoryButtonUI buttonPrefab;

    private CatalogueManager manager;

    public void Init(CatalogueManager manager)
    {
        this.manager = manager;
    }

    public void Populate(CategoryDataSO[] categories)
    {
        //D'abord vider l'ancien contenue s'il y a 
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }

        foreach (var category in categories)
        {
            var  button =  Instantiate(buttonPrefab, container);
            button.Setup(category, manager.ShowCategory);
        }
    }


}
