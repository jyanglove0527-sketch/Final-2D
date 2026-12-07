using UnityEngine;

// Write a timer that destroys the gameobject it's attached to when time is up.
// Use this to remove your explosion VFX when they're done playing.
public class TimedDestroy : MonoBehaviour
{
    [SerializeField] private float _lifetime = 0.8f;
    private float _timer;

    private void Start()
    {
        _timer = _lifetime;
    }

    private void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            Destroy(gameObject);
        }
    }
}
