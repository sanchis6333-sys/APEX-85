using UnityEngine;

public class Cam : MonoBehaviour
{
    [SerializeField] private Transform Camera;
    [SerializeField] private Transform CameraTarget;
    public bool ToLook = true;
    private void Update()
    {
        if (ToLook)
        {
            Camera.position = new Vector3(-31.12143f, 14.6f, CameraTarget.position.z + 18);
            Camera.rotation = new Quaternion(-0.00011116016f, 0.999873221f, 0.0137028955f, -0.00811115745f);
        }
        else
        {
            Camera.position = new Vector3(-31.12143f, 14.6f, CameraTarget.position.z + 18);
            Camera.LookAt(CameraTarget);
        }
    }
    
}
