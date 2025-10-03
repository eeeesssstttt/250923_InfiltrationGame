using UnityEngine;
using UnityEngine.Audio;

public class LowpassController : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Transform target;
    [SerializeField] private float maxDistance = 5;
    [SerializeField] private AnimationCurve animationCurve;

    private void Update()
    {
        float distance = Vector3.Distance(transform.position, target.transform.position);
        // float frequency = Mathf.Lerp(22000f, 10f, distance / maxDistance);
        float frequency = animationCurve.Evaluate(distance / maxDistance); //to get value between 0 and 1
        mixer.SetFloat("LowpassCutoff", frequency);
    }
}
