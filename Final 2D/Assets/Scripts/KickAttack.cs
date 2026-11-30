using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = new Vector3(4f, 6f, 0f);

    private float _timer;

    // ------------------------------------------------------------------------
    private void OnEnable()
    {
        // Setup timer
        _timer = _lifetime;
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        // Disable this GameObject when time runs out
        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            gameObject.SetActive(false);
        }
    }

    // ------------------------------------------------------------------------
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the colliding object has a Kickable component- if so, Kick it!
        Kickable kickable = other.GetComponent<Kickable>();
        if (kickable != null)
        {
            Vector3 force = _kickAmount;
            if (transform.localPosition.x < 0f)
            {
                force.x = -force.x; // left kick goes left
            }
            kickable.Kick(force);
        }
    }
}
