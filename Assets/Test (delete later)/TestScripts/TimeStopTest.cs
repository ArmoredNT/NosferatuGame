using UnityEngine;

public class TimeStopTest : MonoBehaviour
{
    bool pause = true;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (pause)
            {
                pause = false;
                Time.timeScale = 0;
            }
            else
            {
                pause = true;
                Time.timeScale = 1;
            }
        }
    }
}
