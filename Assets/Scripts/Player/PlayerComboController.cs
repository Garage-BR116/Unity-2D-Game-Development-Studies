using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerComboController : MonoBehaviour
{
    public PlayerCombatController combatController;
    public PlayerController playerController;

    public float comboTime = 1f;
    public float comboTime2 = 0.5f;

    private List<KeyCode> inputs = new List<KeyCode>();

    private float lastInputTime;

    public void RegisterInput(KeyCode key)
    {
        // Verifica se o tempo entre entradas expirou.

        if (Time.time - lastInputTime > comboTime)
        {
            inputs.Clear();
            // Debug.Log("Combo Resetado por tempo.");
        }

        inputs.Add(key);

        lastInputTime = Time.time;

        // Debug.Log("Sequência Atual: " + string.Join("-", inputs));

        CheckCombo();
    }

    void CheckCombo()
    {
        if (inputs.Count == 1)
        {
            if (inputs[0] == KeyCode.Z)
            {
                playerController.keyCodeZ = true;
                if (Time.time - lastInputTime > comboTime - comboTime2)
                {
                    inputs.Clear();
                }
            }
        }

        // if (inputs.Count == 2)
        // {
        //     if (inputs[0] == KeyCode.Z &&
        //         inputs[1] == KeyCode.Z)
        //     {
        //         Debug.Log("Sequência ZZ Detectada");
        //     }
        // }

        if (inputs.Count == 3)
        {
            if (inputs[0] == KeyCode.Z &&
                inputs[1] == KeyCode.Z &&
                inputs[2] == KeyCode.Z)
            {
                combatController.ExecuteCombo("ZZZ");
            }

            else if (inputs[0] == KeyCode.Z &&
                     inputs[1] == KeyCode.Z &&
                     inputs[2] == KeyCode.X)
            {
                combatController.ExecuteCombo("ZZX");
            }

            else if (inputs[0] == KeyCode.Z &&
                     inputs[1] == KeyCode.X &&
                     inputs[2] == KeyCode.Z)
            {
                combatController.ExecuteCombo("ZXZ");
            }

            else
            {
                Debug.Log("Sequência não reconhecida.");
            }

            inputs.Clear();
        }
    }
}
