using UnityEngine;

// #1
public interface IPooler
{
    // Method used to return class as a game object to the Pooler Class
    public void returnToPool(GameObject obj);

    // Method that converts the class into gameobject so Pooler Class can use it
    public GameObject getFromPool();
}
