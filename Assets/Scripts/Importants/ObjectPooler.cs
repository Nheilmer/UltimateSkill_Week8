using System.Collections.Generic;
using UnityEngine;

// #1
public class ObjectPooler : MonoBehaviour, IPooler
{
    [SerializeField] public Queue<GameObject> Pool = new Queue<GameObject>();
    public GameObject Prefab;
    public Transform PrefabParent;
    public int MaxCount;
    public int InitialCount;

    public void returnToPool(GameObject obj) {
        if (Pool.Count >= MaxCount) return;
        if (Pool.Count <= 0) return;
        obj.SetActive(false);
        IClassToPool CTP = obj.GetComponent<IClassToPool>();
        Pool.Enqueue(CTP.returnAsObject());
    }

    public GameObject getFromPool() {
        GameObject gObject = Pool.Dequeue();
        return gObject;
    }
}
