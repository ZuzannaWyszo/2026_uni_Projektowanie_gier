using UnityEngine;

public class SimonSays_btn : MonoBehaviour
{
    public GameObject button;
    public void set_radius_angle(float radius,float angle)
    {
        button.transform.localPosition = new Vector3(radius, 0, 0);
        transform.Rotate(0.0f,0.0f, angle,Space.Self);
        Debug.Log("rotated by "+angle+" radius of "+radius);
    }
}
