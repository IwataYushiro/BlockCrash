using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    //速度
    public float speed = 1.0f;
    //移動上限
    private const float MIN_MAX_X = 7.5f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    private void Move()
    {
        Vector3 pos = transform.position;

        if (Input.GetKey(KeyCode.LeftArrow)||Input.GetKey(KeyCode.A))
        {
            pos -= speed * transform.right * Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            pos += speed * transform.right * Time.deltaTime;
        }
        //移動上限
        pos.x = Mathf.Clamp(pos.x, -MIN_MAX_X, MIN_MAX_X);

        //代入
        transform.position = pos;
    }
}
