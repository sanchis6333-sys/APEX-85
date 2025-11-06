using UnityEngine;

public class Plane_Spawn : MonoBehaviour
{
    [SerializeField] private GameObject spawnTrig;
    [SerializeField] private GameObject delTrig;
    [SerializeField] private GameObject plane_Pref;
    [SerializeField] private GameObject prev;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Plane_Spawn_Trigger")
        { 
            
            GameObject plane = Instantiate(plane_Pref);
            plane.transform.position = new Vector3(prev.transform.position.x, prev.transform.position.y - 9.6f, prev.transform.position.z - 1000);
           // Destroy(prev);
        }
    }
}
