using UnityEngine;

public class JUT_WeatherforecastGene : MonoBehaviour
{
    [SerializeField] GameObject parentObject;

    [SerializeField] GameObject sunnyIcon;
    [SerializeField] GameObject rainyIcon;
    [SerializeField] GameObject windIcon;
    [SerializeField] GameObject windstopIcon;

    GameObject generatePre;

    JUT_WingWeatherforecastIconRote wingWeatherforecastIconRote;

    public enum weather
    {
        sunny,
        rainy,
        wind,
        windstop,
    }

    private void Start()
    {
        wingWeatherforecastIconRote = windIcon.GetComponent<JUT_WingWeatherforecastIconRote>();
    }

    public void IconGenerate(weather weather, Vector3 windVec)
    {
        if (weather == weather.sunny) generatePre = sunnyIcon;
        if (weather == weather.rainy) generatePre = rainyIcon;
        if (weather == weather.windstop) generatePre = windstopIcon;
        if (weather == weather.wind)
        {
            generatePre = windIcon;
            wingWeatherforecastIconRote.nextWindVec = windVec;
        }

        if (generatePre == null)
        {
            Debug.Log("NULL‚Å‚·");
        }
        else
        {
            GameObject genePre = Instantiate(generatePre, parentObject.transform);
            genePre.transform.position = this.transform.position;
        }
    }
}
