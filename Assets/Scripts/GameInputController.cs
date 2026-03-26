using UnityEngine;
using TMPro;

public class GameInputController : MonoBehaviour
{
    public Light spotLight;
    public Light directionalLight;
    public ShootController shootController;
    public AudioSource ambientAudio;
    public TextMeshProUGUI buttonText;

    private bool spotOn = true;
    private bool directionalOn = true;

    void SetText(string msg)
    {
        if (buttonText != null)
        {
            buttonText.text = msg;
        }

        Debug.Log(msg);
    }

    void Update()
    {
        // Trigger izquierdo -> encender/apagar Spot Light
        if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger))
        {
            spotOn = !spotOn;

            if (spotLight != null)
            {
                spotLight.enabled = spotOn;
            }

            SetText("Trigger izquierdo");
        }

        // Grip izquierdo -> encender/apagar Directional Light
        if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger))
        {
            directionalOn = !directionalOn;

            if (directionalLight != null)
            {
                directionalLight.enabled = directionalOn;
            }

            SetText("Grip izquierdo");
        }

        // Trigger derecho -> disparar
        if (OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
        {
            if (shootController != null)
            {
                shootController.Disparar();
            }

            SetText("Trigger derecho");
        }

        // Grip derecho -> encender/apagar sonido ambiente
        if (OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
        {
            if (ambientAudio != null)
            {
                ambientAudio.mute = !ambientAudio.mute;
            }

            SetText("Grip derecho");
        }
    }
}