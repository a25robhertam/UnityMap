using UnityEngine;

public class Script_Mobe_camera_player : MonoBehaviour
{

    [SerializeField]private Transform player;
    Vector2 cameraPosition;


    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        transform.position = new Vector3(player.position.x + cameraPosition.x,(player.position.y+2) + cameraPosition.y,-10f);

    }
}
