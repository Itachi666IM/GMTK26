using UnityEngine;

public class BlinkingLight : MonoBehaviour
{
    [SerializeField] private float timeBetweenBlinks;
    private float nextTimeToBlink;
    private Light myLight;

    private void Awake()
    {
        myLight = GetComponent<Light>();
    }

    private void Update()
    {
        if(Time.time >= nextTimeToBlink)
        {
            nextTimeToBlink = Time.time + timeBetweenBlinks;
            ToggleLightIntensity();
        }
    }

    private void ToggleLightIntensity()
    {
        if(myLight.intensity ==1)
        {
            myLight.intensity = 0.5f;
        }
        else
        {
            myLight.intensity = 1f;
        }
    }

}
