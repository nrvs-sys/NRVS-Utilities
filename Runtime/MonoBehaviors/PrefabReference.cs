using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrefabReference : MonoBehaviour
{
    public GameObject prefab;

    public bool IsInstanceOfPrefab(GameObject gameObject) => gameObject != null && gameObject == prefab;
}
