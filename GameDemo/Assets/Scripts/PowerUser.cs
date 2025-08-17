using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUser : MonoBehaviour
{
    public int producingPower;
    public int consummingPower;
    public bool isProducer;

    public void PowerOn()
    {
        if (isProducer)
        {
            PowerManager.Instance.AddPower(producingPower);
        }
        else
        {
            PowerManager.Instance.ConsumePower(consummingPower);
        }
    }

    private void OnDestroy()
    {
        if (GetComponent<Constructable>().inPreviewMode == false)
        {

            if (isProducer)
            {
                PowerManager.Instance.RemovePower(producingPower);
            }
            else
            {
                PowerManager.Instance.ReleasePower(consummingPower);
            }
        }

    }
}
