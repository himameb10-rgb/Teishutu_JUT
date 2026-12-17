using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.PlayerLoop;

public class JUT_Wind : MonoBehaviour
{
    [SerializeField] GameObject _player;
    [SerializeField] JUT_PlayerCon _PlayerCon;

    [SerializeField] JUT_WeatherforecastGene _WeatherforecastGene;

    [SerializeField] float CTmin;
    [SerializeField] float CTmax;
    public float CT;
    public float CTcount = 0;

    public Vector3 windVec;
    private Vector3 nextwindVec;
    [SerializeField] float windSpeed;

    [SerializeField] UnityEvent _windStart;
    [SerializeField] UnityEvent _windStop;

    Vector3 positionShift;
    [SerializeField] float shiftSize;

    bool isgenerated;

    private void Start()
    {
        CT = Random.Range(CTmin, CTmax);
        CTcount = CT;

        positionShift = Vector3.zero;
        nextwindVec = Vector3.zero;

        isgenerated = false;
    }

    private void FixedUpdate()
    {
        this.transform.position = _player.transform.position + positionShift + new Vector3(0, 5, 0);

        CTcount -= Time.fixedDeltaTime;
        if (CTcount < 5 && !isgenerated && nextwindVec != windVec)
        {
            if(nextwindVec == Vector3.zero)
            {
                _WeatherforecastGene.IconGenerate(JUT_WeatherforecastGene.weather.windstop, Vector3.zero);
            }
            else _WeatherforecastGene.IconGenerate(JUT_WeatherforecastGene.weather.wind, nextwindVec);

            isgenerated = true;
        }

        if (CTcount < 0)
        {
            windVec = nextwindVec;
            if(windVec == Vector3.zero)
            {
                _windStop.Invoke();
            }
            if(windVec == new Vector3(1, 0, 0))
            {
                this.transform.rotation = Quaternion.Euler(new Vector3(0, 90, 0));
                _windStart.Invoke();
            }
            if (windVec == new Vector3(-1, 0, 0))
            {
                this.transform.rotation = Quaternion.Euler(new Vector3(0, 270, 0));
                _windStart.Invoke();
            }
            if (windVec == new Vector3(0, 0, 1))
            {
                this.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
                _windStart.Invoke();
            }
            if (windVec == new Vector3(0, 0, -1))
            {
                this.transform.rotation = Quaternion.Euler(new Vector3(0, 180, 0));
                _windStart.Invoke();
            }
            if (windVec == new Vector3(1, 0, 1))
            {
                this.transform.rotation = Quaternion.Euler(new Vector3(0, 45, 0));
                _windStart.Invoke();
            }
            if (windVec == new Vector3(-1, 0, -1))
            {
                this.transform.rotation = Quaternion.Euler(new Vector3(0, 225, 0));
                _windStart.Invoke();
            }
            if (windVec == new Vector3(-1, 0, 1))
            {
                this.transform.rotation = Quaternion.Euler(new Vector3(0, 315, 0));
                _windStart.Invoke();
            }
            if (windVec == new Vector3(1, 0, -1))
            {
                this.transform.rotation = Quaternion.Euler(new Vector3(0, 135, 0));
                _windStart.Invoke();
            }

            int n = Random.Range(1, 17);

            if (n <= 8)
            {
                nextwindVec = new Vector3(0, 0, 0);
            }
            else if (n == 9)
            {
                nextwindVec = new Vector3(1, 0, 0);
            }
            else if (n == 10)
            {
                nextwindVec = new Vector3(-1, 0, 0);
            }
            else if (n == 11)
            {
                nextwindVec = new Vector3(0, 0, 1);
            }
            else if (n == 12)
            {
                nextwindVec = new Vector3(0, 0, -1);
            }
            else if (n == 13)
            {
                nextwindVec = new Vector3(1, 0, 1);
            }
            else if (n == 14)
            {
                nextwindVec = new Vector3(-1, 0, -1);
            }
            else if (n == 15)
            {
                nextwindVec = new Vector3(-1, 0, 1);
            }
            else if (n == 16)
            {
                nextwindVec = new Vector3(1, 0, -1);
            }

            _PlayerCon.Wind(windVec, windSpeed);

            CT = Random.Range(CTmin, CTmax);
            CTcount = CT;

            isgenerated = false;
        }
    }

    public void WindPos()
    {
        positionShift = -windVec * shiftSize;        
    }
}


