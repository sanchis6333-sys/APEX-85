using System.Collections;
using UnityEngine;

public class Stunts : MonoBehaviour 
{
    [SerializeField] CarControl carControl;
    [SerializeField] private GameObject DriftSplash, SpeedSplash;
    [SerializeField] private UI uI;

    private bool a = false, b = true;
    private void Update()
    {
        if (carControl.sideSpeed >= 0.3f || carControl.sideSpeed <= -0.3f)
        {
            DriftSplash.SetActive(true);
            if (!a)
            {
                uI.points += 10;
                a = true;
            }
        }
        else
        {
            DriftSplash.SetActive(false);
            a = false;
        }

        if (-carControl.rigidBody.linearVelocity.z > 150 && b)
        {
            StartCoroutine(speed());
        }
    }
    IEnumerator speed()
    {
        b = false;
        SpeedSplash.SetActive(true);
        yield return new WaitForSeconds(2);
        uI.points += 5;
        if (carControl.rigidBody.linearVelocity.z < 150)
        {
            SpeedSplash.SetActive(false);
        }
        b = true;
    }
}
