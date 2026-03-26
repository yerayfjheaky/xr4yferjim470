using UnityEngine;
using TMPro;

public class LightController : MonoBehaviour
{
    public Light spotLight;
    public Light directionalLight;
    public TextMeshProUGUI buttonText;

    private bool spotOn = true;
    private bool directionalOn = true;

    void Update()
    {
        // Trigger derecho
        if (OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
        {
            buttonText.text = "Trigger Derecho";
        }

        // Trigger izquierdo
        if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger))
        {
            buttonText.text = "Trigger Izquierdo";
        }

        // Grip derecho
        if (OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
        {
            buttonText.text = "Grip Derecho";

            spotOn = !spotOn;
            spotLight.enabled = spotOn;
        }

        // Grip izquierdo
        if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger))
        {
            buttonText.text = "Grip Izquierdo";

            directionalOn = !directionalOn;
            directionalLight.enabled = directionalOn;
        }
    }
}