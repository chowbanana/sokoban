using UnityEngine;

public class PushObject : MonoBehaviour
{
    // reference for the walls and objects to push
    // it is an array
    private GameObject[] obstacles;
    private GameObject[] objects_to_push;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        obstacles = GameObject.FindGameObjectsWithTag("obstacles");
        objects_to_push = GameObject.FindGameObjectsWithTag("objects_to_push");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool movement (Vector2 direction)
    {
        // if return true, means there is a wall and it is being blocked
        // hence return false to indicate it cannot move
        if (restricted_objects(transform.position, direction))
        {
            return false;
        }

        else
        {
            transform.Translate(direction);
            return true;
        }
    }

    // Vector3 for 3D
    public bool restricted_objects (Vector3 position, Vector2 direction)
    {
        Vector2 new_position = new Vector2(position.x, position.y) + direction;

        // find what can block us
        foreach (var obs in obstacles)
        {
            if (obs.transform.position.x == new_position.x && obs.transform.position.y == new_position.y)
            {
                // cannot move inside walls
                return true;
            }
        }

        // find what can be pushed
        foreach (var obp in objects_to_push)
        {
            if (obp.transform.position.x == new_position.x && obp.transform.position.y == new_position.y)
            {
                return true;
            }
        }
        return false;
    }
}
