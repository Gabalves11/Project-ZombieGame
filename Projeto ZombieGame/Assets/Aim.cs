using UnityEngine;
using UnityEngine.InputSystem;

public class Aim : MonoBehaviour
{
   public Transform Player;
   public float velocity = 0f;
   
   private Ray ray;
   private RaycastHit hit;

    void Update()
    {
        if (Mouse.current == null)
            return;

        ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        
        if (!Physics.Raycast(ray, out hit))
            return;
            
        Vector3 pos = hit.point - Player.position;

        Quaternion rot = Quaternion.LookRotation(pos);

        Player.rotation = Quaternion.Lerp(Player.rotation, rot,velocity * Time.deltaTime);
    }
}