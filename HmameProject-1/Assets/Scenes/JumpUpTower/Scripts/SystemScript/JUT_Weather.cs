using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;

public class JUT_Weather : MonoBehaviour
{
    [SerializeField] Light _Light;
    [SerializeField] JUT_WeatherforecastGene _WeatherforecastGene;

    [SerializeField] Material sunnySky; //晴れのマテリアル
    [SerializeField] Material rainySky; //雨のマテリアル

    [SerializeField] UnityEvent _changetosunny;
    [SerializeField] UnityEvent _changetorainy;

    [SerializeField] float changeCTMin; //天気が変わる最小時間
    [SerializeField] float changeCTMax; //天気が変わる最大時間

    public float changeWeatherCT;   //天気が変わるまでの時間
    float changeWeatherCount;   //天気が変わるまでのカウント
    public bool isRainy;   //今雨が降っているかどうか

    private enum Weather
    {
        sunny,
        rainy,
        Count
    }

    Weather nextWeather;
    bool isgenerated;

    private void Start()
    {
        changeWeatherCT = Random.Range(changeCTMin, changeCTMax);
        changeWeatherCount = changeWeatherCT;
        nextWeather = (Weather)Random.Range(0, (int)Weather.Count);

        isRainy = false;
    }

    private void Update()
    {
        changeWeatherCount -= Time.deltaTime;
        if(changeWeatherCount < 5f && !isgenerated)
        {
            if(nextWeather == Weather.sunny && isRainy)
            {
                _WeatherforecastGene.IconGenerate(JUT_WeatherforecastGene.weather.sunny, Vector3.zero);
            }

            if(nextWeather == Weather.rainy && !isRainy)
            {
                _WeatherforecastGene.IconGenerate(JUT_WeatherforecastGene.weather.rainy, Vector3.zero);
            }

            isgenerated = true;
        }

        if(changeWeatherCount < 0)
        {
            if(isRainy && nextWeather == Weather.sunny)
            {
                ChangeToSunny();
                _changetosunny.Invoke();
            }

            if(!isRainy && nextWeather == Weather.rainy)
            {
                ChangeToRainy();
                _changetorainy.Invoke();
            }

            changeWeatherCT = Random.Range(changeCTMin, changeCTMax);
            changeWeatherCount = changeWeatherCT;
            nextWeather = (Weather)Random.Range(0, (int)Weather.Count);
            isgenerated = false;
        }
    }


    public void ChangeToRainy()
    {
        // ライティング設定のSkyboxを差し替え
        RenderSettings.skybox = rainySky;
        // 反射光などを更新（重要！）
        DynamicGI.UpdateEnvironment();

        _Light.color = new Color((214f / 255f), (244f / 255f), (255f / 255));

        isRainy = true;
    }

    public void ChangeToSunny()
    {
        // ライティング設定のSkyboxを差し替え
        RenderSettings.skybox = sunnySky;
        // 反射光などを更新（重要！）
        DynamicGI.UpdateEnvironment();

        _Light.color = new Color((255 / 255f), (244 / 255f), (214 / 255f));

        isRainy = false;
    }
}
