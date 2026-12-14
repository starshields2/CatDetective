using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CabinetBouncer : MonoBehaviour
{
    public Cabinet _cabinet;
    [SerializeField] private Transform bouncePoint;
    [SerializeField] private PlayerController player;
    float catMoveDuration = 1f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            if (_cabinet.isOpen)
            {
                Bounce();
            }
            
        }
    }

    public void Bounce()
    {

           Debug.Log("Cat got bounced away from cabinet, meow.");
           
          
           StartCoroutine(MoveCat(player.transform.position, bouncePoint.position));
 


        }

    private IEnumerator MoveCat(Vector3 start, Vector3 end)
    {
        float timer = 0f;

        while (timer < catMoveDuration)
        {
            timer += Time.deltaTime;

            float t = timer / catMoveDuration;

            player.transform.position = Vector3.Lerp(start, end, t);

            yield return null;
        }

        player.transform.position = end;
    }
}

