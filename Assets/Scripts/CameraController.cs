using UnityEngine;

public class CameraController : MonoBehaviour
{
    public bool locked;
    public GameObject player;
    public Transform lockpoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (locked)
        {
            transform.position = lockpoint.position;
        }
        else
        {
            transform.position = player.transform.position + new Vector3(0f, 0f, -10f) + (player.transform.up * 4.5f);
        }
        transform.rotation = player.transform.rotation;
    }
}
