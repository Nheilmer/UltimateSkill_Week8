using System.Collections;
using UnityEngine;

public class BulletScript : MonoBehaviour, IClassToPool
{
    [SerializeField] float force;
    [SerializeField] float lifetime;
    [SerializeField] Rigidbody rb;
    [SerializeField] public ObjectPooler Pool;

    public void Shoot() {
        rb.AddForce(transform.forward * force, ForceMode.Impulse);
        StartCoroutine(returnObj());
    }
    
    public IEnumerator returnObj() {
        yield return new WaitForSeconds(lifetime);
        Pool.returnToPool(returnAsObject());
    }

    private void OnCollisionEnter(Collision collision) {
        Pool.returnToPool(returnAsObject());
    }

    public GameObject initializeToObject(ObjectPooler Pool) {
        this.Pool = Pool;
        return gameObject;
    }

    public GameObject returnAsObject() {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        gameObject.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

        return gameObject;
    }
}
