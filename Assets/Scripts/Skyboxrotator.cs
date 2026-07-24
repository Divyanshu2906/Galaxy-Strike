using UnityEngine;

public class SkyboxRotator : MonoBehaviour
{
    [SerializeField]
    private float rotationSpeed = 0.5f;

    private float currentRotation = 0f;

    void Update()
    {
        currentRotation += rotationSpeed * Time.deltaTime;

        RenderSettings.skybox.SetFloat("_Rotation", currentRotation);
    }
}