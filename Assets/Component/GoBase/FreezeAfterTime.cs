using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FreezeAfterTime : MonoBehaviour
{
    [SerializeField] private float _freezeDelay = 3f;

    private void Start()
    {
        StartCoroutine(FreezeRoutine());
    }

    private IEnumerator FreezeRoutine()
    {
        yield return new WaitForSeconds(_freezeDelay);

        var rigibody = GetComponent<Rigidbody2D>();

        if (rigibody != null)
        {
            rigibody.bodyType = RigidbodyType2D.Kinematic;
            rigibody.velocity = Vector3.zero;
            rigibody.angularVelocity = 0f;
        }
    }
}
