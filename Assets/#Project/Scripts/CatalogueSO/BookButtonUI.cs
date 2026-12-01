using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using Unity.VisualScripting;

//A mettre sur le prefab du bouton pour les livres

[RequireComponent(typeof(Button))]
public class BookButtonUI : MonoBehaviour
{
    private Image coverImage;
    private TMP_Text titleText;

    public void Setup(BookDataSO book, Action<BookDataSO> onClick)
    {
        coverImage.sprite = book.cover;
        titleText.text = book.title;
        GetComponent<Button>().onClick.AddListener(() => onClick(book));
    }
}
