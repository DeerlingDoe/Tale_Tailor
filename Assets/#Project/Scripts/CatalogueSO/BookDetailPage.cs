using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BookDetailPage : MonoBehaviour
{
   [SerializeField] private TMP_Text titleText;
   [SerializeField] private TMP_Text summaryText;

   [SerializeField] private Button chooseButton; //Pour choisir ce livre ci

   [SerializeField] private GameObject confirmPopup; //Pop up pour confirmer le choix

   [SerializeField] private Button confirmYesButton;

   [SerializeField] private Button confirmNoButton;

   private CatalogueManager manager;

   private BookDataSO currentBook;

   public void Init(CatalogueManager manager)
    {
        this.manager = manager;

        chooseButton.onClick.AddListener(() => confirmPopup.SetActive(true));
        confirmNoButton.onClick.AddListener(() => confirmPopup.SetActive(false));
        confirmYesButton.onClick.AddListener(() =>
        {
            confirmPopup.SetActive(false);
            manager.ConfirmBook(currentBook);
        });
    }

    public void Show(BookDataSO book)
    {
        currentBook = book;
        titleText.text = book.title;
        summaryText.text = book.summary;
        confirmPopup.SetActive(false);
    }

}
