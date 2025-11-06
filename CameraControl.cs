using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [SerializeField] Cam cam;
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == "Main Camera (1)")
        {
            StartCoroutine(Out());
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Main Camera (1)")
        {
            StartCoroutine(In());
        }
    }
    IEnumerator In()
    {
        yield return new WaitForSeconds(1.0f);
        cam.ToLook = true;
    }
    IEnumerator Out()
    {
        yield return new WaitForSeconds(1.0f);
        cam.ToLook = false;
    }
}
