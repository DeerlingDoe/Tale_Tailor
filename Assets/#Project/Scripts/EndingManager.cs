using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingManager : MonoBehaviour
{
    [SerializeField] private ActorSO actor;

    [SerializeField] private CatalogueManager catalogue;

    [SerializeField] private string correctScene;

    [SerializeField] private string incorrectScene;

    private void OnEnable()
    {
        catalogue.BookChosen += OnBookChosen;
    }

    private void OnDisable()
    {
        catalogue.BookChosen -= OnBookChosen;
    }

    private void OnBookChosen(BookDataSO chosenBook)
    {
        if (chosenBook == actor.correctBook)
        {
            SceneManager.LoadScene(correctScene);
            
        }
        else
        {
            SceneManager.LoadScene(incorrectScene);
        }
    }
}
