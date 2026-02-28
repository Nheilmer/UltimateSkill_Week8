using UnityEngine;

public class EnemyScript : MonoBehaviour, IClassToPool
{
    [SerializeField] int health;
    [SerializeField] int damage;
    [SerializeField] int current_health;
    [SerializeField] float speed;
    [SerializeField] Rigidbody rb;
    [SerializeField] public Transform player;
    [SerializeField] public ObjectPooler Pool;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake() {
        current_health = health;
    }

    private void FixedUpdate() {
        rb.MovePosition(
            Vector3.MoveTowards(
                rb.position, player.position, Time.fixedDeltaTime * speed
            )
        );
    }

    private void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.CompareTag("Bullet")) {
            Debug.Log(" > --------------------------- Hit");
            decreaseHealth();
        }
    }

    public void decreaseHealth() {
        if (current_health <= 0) Pool.returnToPool(returnAsObject());
        current_health--;
    }

    public GameObject initializeToObject(ObjectPooler Pool) {
        this.Pool = Pool;
        return gameObject;
    }

    public GameObject returnAsObject() {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        gameObject.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        current_health = health;

        return gameObject;
    }
}
