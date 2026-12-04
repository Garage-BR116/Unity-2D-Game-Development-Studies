using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombatController : MonoBehaviour
{
    public void ExecuteCombo(string combo)
    {
        switch (combo)
        {
            case "Z":
                Debug.Log("COMBO EXECUTADO: Ataque Triplo");
                break;

            case "ZZZ":
                Debug.Log("COMBO EXECUTADO: Ataque Triplo");
                break;

            case "ZZX":
                Debug.Log("COMBO EXECUTADO: Ataque Alternativo");
                break;

            case "ZXZ":
                Debug.Log("COMBO EXECUTADO: Ataque Especial");
                break;

            default:
                Debug.Log("Ataque não encontrado.");
                break;
        }
    }
}
