using UnityEngine;

// #2
public class InstantiationFactory : MonoBehaviour
{
    [SerializeField] public ObjectPooler skillBullets;
    [SerializeField] public ObjectPooler ultiBullets;
    [SerializeField] public ObjectPooler enemyPool;

    // Used this class for creating gameplay objects
    void Start() {
        Instantiate(skillBullets);
        Instantiate(ultiBullets);
        Instantiate(enemyPool);
    }

    // Object Instantiation moved to InstantiationFactory for a single consistent spawn class
    public void Instantiate(ObjectPooler Pooler) {
        if (Pooler.InitialCount > Pooler.MaxCount && Pooler.Prefab == null) return;
        for (int i = 0; i < Pooler.InitialCount; i++) {
            GameObject gObject = Instantiate(Pooler.Prefab, Pooler.PrefabParent);
            gObject.SetActive(false);
            IClassToPool CTP = gObject.GetComponent<IClassToPool>();
            Pooler.Pool.Enqueue(CTP.initializeToObject(Pooler));
        }
    }

}
