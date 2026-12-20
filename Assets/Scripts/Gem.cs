using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gem : MonoBehaviour, IItems
{
    public void Collect()
    {
        Destroy(gameObject);
    }
}
