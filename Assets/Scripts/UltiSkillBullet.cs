using System.Collections;
using UnityEngine;

public class UltiSkillBullet : MonoBehaviour, IClassToPool
{
    [SerializeField] float force;
    [SerializeField] float lifetime;
    [SerializeField] float returnTimeFactor;
    [SerializeField] float returnSpeed;
    [SerializeField] public ObjectPooler Pool;

    Rigidbody rb;
    Vector3 startPosition;
    bool returning = false;

    public void Shoot() {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
        rb.AddForce(transform.forward * force, ForceMode.Impulse);
        StartCoroutine(StartReturn());
        StartCoroutine(returnObj());
    }
    
    public IEnumerator returnObj() {
        yield return new WaitForSeconds(lifetime);
        Pool.returnToPool(returnAsObject());
    }
    
    public IEnumerator StartReturn() {
        yield return new WaitForSeconds(lifetime * returnTimeFactor);
        returning = true;
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
    }

    private void Update() {
        if (returning) {
            transform.position = Vector3.MoveTowards(
                transform.position,
                startPosition,
                returnSpeed * Time.deltaTime
            );
        }
    }

    public GameObject initializeToObject(ObjectPooler Pool) {
        this.Pool = Pool;
        return gameObject;
    }

    public GameObject returnAsObject() {
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        gameObject.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        returning = false;

        return gameObject;
    }
}
