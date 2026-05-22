using UnityEngine;

public class DestroyOut : MonoBehaviour
{
    private float topSup = 18.50f;
    private float topInf = -8.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(this.transform.position.z > topSup)
        {
            Destroy(gameObject);
        }

        if (this.transform.position.z < topInf)
        {
            Debug.Log("GAME OVER");
            Destroy(gameObject);

            Time.timeScale = 0;
        }
    }
}
