using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class MiniGunCharacter : MonoBehaviour
{
   [SerializeField] private GameObject projectilePrefab;

   [SerializeField] private Transform bulletSpawnPoint;
   

   private void Update()
    { 
        //while the SPACEBAR is held down, shoort bullet EACH FRAME 
        if (Keyboard.current.spaceKey.isPressed)
        {
            Instantiate(projectilePrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        }
    }
}
