using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInputController : MonoBehaviour
{
    //Claas for Player attack;
    public PlayerController playerController;
    
    public PlayerComboController comboController;

    void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    void Update()
    {
        CaptureInput();
        OnInput();
    }

    void OnInput()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        playerController.horizontalInput = horizontalInput;
    }

    void CaptureInput()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {   
            playerController.keyCodeZ = true;
        }

        // if (Input.GetKeyDown(KeyCode.X))
        // {
        //     comboController.RegisterInput(KeyCode.X);
        // }
    }

    /*void ColorSpriteChange() {
        if (Input.GetKeyDown(KeyCode.R))
        {
            this.GetComponent<SpriteRenderer>().color = Color.red;
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            this.GetComponent<SpriteRenderer>().color = Color.blue;
        }

        if (Input.GetKeyDown(KeyCode.Y))
        {
            this.GetComponent<SpriteRenderer>().color = Color.yellow;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            this.GetComponent<SpriteRenderer>().color = Color.white;
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            this.GetComponent<SpriteRenderer>().color = Color.green;
        }
    }
    */
}
