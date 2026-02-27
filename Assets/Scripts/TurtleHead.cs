using UnityEngine;

public class TurtleHead : MonoBehaviour {
    [SerializeField] TurtleController turtleController;

    void OnCollisionEnter2D(Collision2D other)  {
        //Debug.Log("[TurtleHead] " + other.gameObject.name);
        turtleController.HeadCollision(other);

    }
}
