using UnityEngine;

public class FootstepSounds : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    //on audioSource object, after adding this component, must drag AudioSource component onto this.
    public bool play;
    public float delay = 1f;
    private float timer = 0f; // so enemy can access this and trigger sounds at specific times.

    private void Update()
    {
        if (play)
        {
            timer += Time.deltaTime;
            if (timer >= delay)
            {
                timer = 0f;
                audioSource.Play();
            }
        }
        else
        {
            timer = 0f;
        }
    }
}
