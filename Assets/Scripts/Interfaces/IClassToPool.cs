using UnityEngine;

// #1
public interface IClassToPool
{
    // This returns the class as a gameObject that could be instantiated in the pooler
    // For the purpose of if you want to initialize data before passing it to a pool
    public GameObject initializeToObject(ObjectPooler Pool);

    // Own way of reseting values before entering to the pool
    public GameObject returnAsObject();
}
