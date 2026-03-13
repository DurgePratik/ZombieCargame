using UnityEngine;

public class SwipeSteering : MonoBehaviour
{
    private float steerValue;

    public float sensitivity = 8f;   // increase steering strength

    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            steerValue = Input.GetAxis("Mouse X") * sensitivity;
        }
        else
        {
            steerValue = 0;
        }
    }

    public float GetSteer()
    {
        return steerValue;
    }
}