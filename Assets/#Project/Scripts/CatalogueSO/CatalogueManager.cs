using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CatalogueManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private CategoryDataSO[] categories;

    [Header("General UI")]
    [SerializeField] private GameObject catalogueRoot; //Panel de base qui contient tous les panels enfants

    [SerializeField] private Button openButton; // Bouton qui va ouvrir le catalogue

    [SerializeField] private Button backButton; // Bouton qui va fermer le catalogue (duh)

    [Header("Pages")]

    [SerializeField] private CategoriesPage categoriesPage;
    [SerializeField] private BooksPage booksPage;
    [SerializeField] private BookDetailPage bookDetailPage;

    //Event qui va gérer le livre choisi et la réaction du client

    public event Action<BookDataSO> BookChosen;

    //Stack qui gère l'historique des pages pour le bouton retour

    private readonly Stack<GameObject> history = new Stack<GameObject>();
    private GameObject currentPage;

    private void Awake()
    {
        if (openButton != null) {
            openButton.onClick.AddListener(OpenCatalogue); 
            }
            
        backButton.onClick.AddListener(GoBack);

        categoriesPage.Init(this);
        booksPage.Init(this);
        bookDetailPage.Init(this);

        HideAllPages();
        catalogueRoot.SetActive(false);

    }

    //----------------ouverture/fermeture du catalogue---------------------

    public void OpenCatalogue()
    {
        Debug.Log("OpenCatalogue appelé!");
        catalogueRoot.SetActive(true);
        history.Clear();
        currentPage = null;

        categoriesPage.Populate(categories);
        GoTo(categoriesPage.gameObject);
    }

    public void CloseCatalogue()
    {
        history.Clear();
        currentPage = null;
        HideAllPages();
        catalogueRoot.SetActive(false);
    }

    //----------------Navigation------------------

    public void ShowCategory(CategoryDataSO category)
    {
        booksPage.Show(category);
        GoTo(booksPage.gameObject);
    }

    public void ShowBook(BookDataSO book)
    {
        bookDetailPage.Show(book);
        GoTo(bookDetailPage.gameObject);
    }

    public void GoBack()
    {
        if(history.Count == 0) // fermera le catalogue
        {
            CloseCatalogue();
            return;
        }

        currentPage.SetActive(false);
        currentPage = history.Pop();
        currentPage.SetActive(true);
    }

    public void GoTo(GameObject page)
    {
        if(currentPage != null)
        {
            history.Push(currentPage);
            currentPage.SetActive(false);
        }

        currentPage = page;
        currentPage.SetActive(true);

    }

    private void HideAllPages()
    {
        categoriesPage.gameObject.SetActive(false);
        booksPage.gameObject.SetActive(false);
        bookDetailPage.gameObject.SetActive(false);

    }

    // --------------choix final------------------

    public void ConfirmBook(BookDataSO book)
    {
        BookChosen?.Invoke(book);
        CloseCatalogue();

    }


}
