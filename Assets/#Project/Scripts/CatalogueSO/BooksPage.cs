using TMPro;
using UnityEngine;

public class BooksPage : MonoBehaviour
{
   [SerializeField] private TMP_Text categoryTitle;
   [SerializeField] private Transform container; // L'objet avec le grid

   [SerializeField] private BookButtonUI buttonprefab; 

   private CatalogueManager manager;

   public void Init(CatalogueManager manager)
    {
        this.manager = manager;
    }

    public void Show(CategoryDataSO category)
    {
        categoryTitle.text = category.categoryName;

        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }

        foreach (var book in category.books)
        {
            var button = Instantiate(buttonprefab, container);
            button.Setup(book, manager.ShowBook);
        }
    }
}
