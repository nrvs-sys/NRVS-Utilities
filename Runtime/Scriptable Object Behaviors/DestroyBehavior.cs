using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Destroy Object_ New", menuName = "Behaviors/Destroy")]
public class DestroyBehavior : ScriptableObject
{
    public void Destroy(GameObject gameObject)
    {
        Object.Destroy(gameObject);
    }
}
