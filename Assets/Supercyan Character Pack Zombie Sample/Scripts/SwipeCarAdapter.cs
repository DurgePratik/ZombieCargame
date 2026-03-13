using UnityEngine;

public class SwipeCarAdapter : MonoBehaviour
{
    public SwipeSteering swipeSteering;
    public PrometeoCarController carController;

    void Update()
    {
        if (swipeSteering == null || carController == null)
            return;
        
        carController.GoForward();

        float steer = swipeSteering.GetSteer();

        // Swipe Left
        if (steer < -0.1f)
        {
            carController.TurnLeft();
        }
        // Swipe Right
        else if (steer > 0.1f)
        {
            carController.TurnRight();
        }
        // No swipe
        else
        {
            carController.ResetSteeringAngle();
        }
    }
}