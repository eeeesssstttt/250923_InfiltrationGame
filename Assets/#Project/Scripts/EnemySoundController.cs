using UnityEngine;
using UnityEngine.Audio;

public class EnemySoundController : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Transform target;
    [SerializeField] private float maxDistance = 5;
    [SerializeField] private AnimationCurve animationCurve;

    private void Update()
    {
        float distance = Vector3.Distance(transform.position, target.transform.position);
        float frequency = Mathf.Lerp(0f, -80f, distance / maxDistance);
        // float frequency = animationCurve.Evaluate(distance / maxDistance); //to get value between 0 and 1
        // float frequency = animationCurve.Evaluate(distance / maxDistance); //to get value between 0 and 1
        mixer.SetFloat("EnemyVolume", frequency);
    }
}