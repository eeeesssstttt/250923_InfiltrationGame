using TMPro;
using UnityEngine;

public class PlayerPrefsCounter : MonoBehaviour
{
    private int counter;
    private const string COUNTERVALUE_NAME = "CounterValue";
    [SerializeField] private TMP_Text label; // often used to mean descriptive text on screen.

    private void Start()
    {
        counter = PlayerPrefs.GetInt(COUNTERVALUE_NAME);
        label.SetText($"{counter}");
    }

    public void IncreaseCounter()
    {
        counter++;
        label.SetText($"{counter}");
    }

    private void OnDestroy()
    {
        //doesn't write intermediate values to disk, only counter value on exit.
        PlayerPrefs.SetInt(COUNTERVALUE_NAME, counter);
        GameManager1.Instance.score = PlayerPrefs.GetInt(COUNTERVALUE_NAME);
    }
}