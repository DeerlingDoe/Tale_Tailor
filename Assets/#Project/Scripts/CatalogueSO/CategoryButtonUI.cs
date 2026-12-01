using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

//Mettre sur le prefab du bouton catégorie

[RequireComponent(typeof(Button))]
public class CategoryButtonUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text label;

    public void Setup(CategoryDataSO category, Action<CategoryDataSO> onClick)
    {
        iconImage.sprite = category.icon;
        label.text = category.categoryName;
        GetComponent<Button>().onClick.AddListener(() => onClick(category));

    }
}
