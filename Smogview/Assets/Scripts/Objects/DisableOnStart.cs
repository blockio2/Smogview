using System.Collections;
using UnityEngine;

public class DisableOnStart : MonoBehaviour
{
    void Start()
    {
        StartCoroutine("Disable");
    }

    IEnumerator Disable()
    {
        yield return new WaitForSeconds(0.3f);
        gameObject.SetActive(false);
    }
}
