using UnityEngine;

public class followmouse : MonoBehaviour
{

    [SerializeField] Camera cam;
    
    public float speed = 5f;

    void Update()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = cam.transform.position.z + cam.nearClipPlane;
        transform.position = mousePosition;
    }
}
