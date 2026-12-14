using UnityEngine;

public class CameraController : MonoBehaviour
{
    public bool locked; // whether the camera should stay still
    public GameObject player;
    public Transform lockpoint; // the place for the camera to stay

    void Update()
    {
        if (locked)
        {
            transform.position = lockpoint.position;
        }
        else
        {
            // first set the camera's position to match the player's
            // then move it to z = -10 so it can actually see the scene
            // then move it up 4.5 (relative to the player) so the view isn't half floor
            transform.position = (
                player.transform.position
                + new Vector3(0f, 0f, -10f)
                + (player.transform.up * 4.5f));
        }
        transform.rotation = player.transform.rotation; // rotate with the player
    }
}
