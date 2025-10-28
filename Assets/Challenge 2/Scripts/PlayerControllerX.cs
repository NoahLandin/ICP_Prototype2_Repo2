using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public GameObject dogPrefab;
    private bool canSend = true;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && canSend)
        {
            Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);
            canSend = false;
            StartCoroutine(ResetSend());
        }
    }

    IEnumerator ResetSend()
    {
        yield return new WaitForSeconds(0.5f);
        canSend = true;
    }
}