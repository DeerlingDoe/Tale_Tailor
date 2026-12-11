using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private string sceneToLoad;

    private ActorSO actor;

    private CatalogueManager choice;

    public void SceneToLoad()
    {
        SceneManager.LoadScene(sceneToLoad);
    }

    
}
