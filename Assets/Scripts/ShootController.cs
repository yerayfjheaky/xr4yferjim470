using System.Collections;
using UnityEngine;

public class ShootController : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform shootPoint;
    public float shootForce = 30f;
    public float bulletLifeTime = 3f;
    public AudioSource shootSound;

    public float vibrationDuration = 0.15f;
    public float vibrationFrequency = 1f;
    public float vibrationAmplitude = 0.8f;

    public void Disparar()
    {
        if (bulletPrefab == null)
        {
            Debug.LogWarning("No hay bulletPrefab asignado en ShootController.");
            return;
        }

        if (shootPoint == null)
        {
            Debug.LogWarning("No hay shootPoint asignado en ShootController.");
            return;
        }

        StartCoroutine(VibrateForSeconds(
            vibrationDuration,
            vibrationFrequency,
            vibrationAmplitude,
            OVRInput.Controller.RTouch
        ));

        GameObject bullet = Instantiate(
            bulletPrefab,
            shootPoint.position,
            shootPoint.rotation
        );

        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.AddForce(shootPoint.forward * shootForce, ForceMode.Impulse);
        }
        else
        {
            Debug.LogWarning("La bala no tiene Rigidbody.");
        }

        if (shootSound != null)
        {
            shootSound.Play();
        }

        Destroy(bullet, bulletLifeTime);
    }

    IEnumerator VibrateForSeconds(float duration, float frequency, float amplitude, OVRInput.Controller controller)
    {
        OVRInput.SetControllerVibration(frequency, amplitude, controller);
        yield return new WaitForSeconds(duration);
        OVRInput.SetControllerVibration(0f, 0f, controller);
    }
}