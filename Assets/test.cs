using UnityEngine;

public class Test : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector2 playerPos = new Vector2(3.0f, 4.0f);
        Vector2 move = new Vector2(8.0f, 5.0f);
        playerPos = playerPos + move;
        Debug.Log(playerPos);

        float len = playerPos.magnitude;
        Debug.Log(len);
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
