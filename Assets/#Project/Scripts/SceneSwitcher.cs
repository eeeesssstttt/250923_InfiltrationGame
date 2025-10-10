using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneSwitcher : MonoBehaviour
{
    [SerializeField] private string sceneName;

    private void Start()
    {
        Button button = GetComponent<Button>();
        button.onClick.AddListener(SwitchScene);
    }
    public void SwitchScene()
    {
        GameManager1.Instance.score += 5;
        SceneManager.LoadScene(sceneName);
        // can use SceneManager.GetActiveScene().name to see name and adjust path depending.
        // and SceneManager.GetActiveScene().buildIndex +1 can give you next scene by index.
    }
}