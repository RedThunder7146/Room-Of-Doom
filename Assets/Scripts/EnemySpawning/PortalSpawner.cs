using UnityEngine;

public class PortalSpawner : MonoBehaviour
{

    public GameObject[] portals;
    int rng;
    int rngTimer;
    float timer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rng = Random.Range(0, 7);
        rngTimer = Random.Range(30, 60);

        if (rng == 0)
        {
            portals[0].SetActive(true);


            rng = Random.Range(0, 7);
        }

        else if (rng == 1)
        {

            portals[1].SetActive(true);
      

            rng = Random.Range(0, 7);
        }

        else if (rng == 2)
        {

            portals[2].SetActive(true);


            rng = Random.Range(0, 7);
        }

        else if (rng == 3)
        {

            portals[3].SetActive(true);


            rng = Random.Range(0, 7);
        }

        else if (rng == 4)
        {

            portals[4].SetActive(true);


            rng = Random.Range(0, 7);
        }

        else if (rng == 5)
        {

            portals[5].SetActive(true);


            rng = Random.Range(0, 7);
        }

        else if (rng == 6)
        {

            portals[6].SetActive(true);


            rng = Random.Range(0, 7);
        }

        else if (rng == 7)
        {

            portals[7].SetActive(true);

            rng = Random.Range(0, 7);
        }




    }

    // Update is called once per frame
    void Update()
    {

        timer += Time.deltaTime;

        if(timer > rngTimer)
        {
            if (rng == 0)
            {
                portals[0].SetActive(true);


                rng = Random.Range(0, 7);
                rngTimer = Random.Range(30, 60);
                timer = 0;
            }

            else if (rng == 1)
            {

                portals[1].SetActive(true);


                rng = Random.Range(0, 7);
                rngTimer = Random.Range(30, 60);
                timer = 0;
            }

            else if (rng == 2)
            {

                portals[2].SetActive(true);


                rng = Random.Range(0, 7);
                rngTimer = Random.Range(30, 60);
                timer = 0;
            }

            else if (rng == 3)
            {

                portals[3].SetActive(true);


                rng = Random.Range(0, 7);
                rngTimer = Random.Range(30, 60);
                timer = 0;
            }

            else if (rng == 4)
            {

                portals[4].SetActive(true);


                rng = Random.Range(0, 7);
                rngTimer = Random.Range(30, 60);
                timer = 0;
            }

            else if (rng == 5)
            {

                portals[5].SetActive(true);


                rng = Random.Range(0, 7);
                rngTimer = Random.Range(30, 60);
                timer = 0;
            }

            else if (rng == 6)
            {

                portals[6].SetActive(true);


                rng = Random.Range(0, 7);
                rngTimer = Random.Range(30, 60);
                timer = 0;
            }

            else if (rng == 7)
            {

                portals[7].SetActive(true);

                rng = Random.Range(0, 7);
                rngTimer = Random.Range(30, 60);
                timer = 0;
            }
        }




        
    }
}