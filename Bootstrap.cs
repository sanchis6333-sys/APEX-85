using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private UI ui;
    public void Start()
    {
        ui.GetTXT();
    }
}
