
using UnityEngine;

public class GateController : MonoBehaviour
{
    public GameObject gate;


    public bool isFarmGate = false;

    void Start()
    {

        if (isFarmGate)
        {
            if (GameData.farmGateOpened)
            {
                gate.SetActive(false);
            }
        }
        else
        {
            if (GameData.forestGateOpened)
            {
                gate.SetActive(false);
            }
        }
    }

    // 길 열기
    public void OpenGate()
    {
        if (isFarmGate)
        {
            GameData.farmGateOpened = true;
        }
        else
        {
            GameData.forestGateOpened = true;
        }

        gate.SetActive(false);
    }
}
