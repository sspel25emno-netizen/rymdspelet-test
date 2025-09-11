using UnityEngine;

public class playerScript : MonoBehaviour
{

    public float playerspeed = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.transform.position = new Vector3(0, -4, 0); 
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {
            
            transform.Translate(Vector2.right * 5 *Time.deltaTime);
        }

        
        if (Input.GetKey(KeyCode.A))
        {


            transform.Translate(Vector2.left * 5 * Time.deltaTime);


           
        }
        if (transform.position.x <= -11)
        {
            transform.position = new Vector3(10.9f, transform.position.y, 0);



        }
        if (transform.position.x >= 11)
        {
            transform.position = new Vector3(-10.9f, transform.position.y, 0);



                    

        }








                


    }
}
