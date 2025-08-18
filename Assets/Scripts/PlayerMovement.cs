using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    // static variable belonging to the class, not the object (name could be anything other than "Instance")
    public static PlayerMovement Instance;

    // reference for the walls and objects to push
    // it is an array
    private GameObject[] obstacles;
    private PushObject[] objects_to_push;
    private PlayerTarget[] targets;

    // to initialize player movement
    private bool player_move_bool;

    // called once before Start()
    // used for setting things up that need to exist before Start()
    // eg. loading references, initializing managers etc.
    void Awake()
    {
        // current PlayerMovement assigned to this "Instance"
        // allows other scripts to access this file (eg. PlayerMovement.Instance.function)
        // this is known as a "singleton pattern", guarantees single point of access to PlayerMovement
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // use for logic depending on other objects already being initialized
    // eg. finding all relevant objects (eg obstacles, targets etc) in the scene
    void Start()
    {
        obstacles = GameObject.FindGameObjectsWithTag("obstacles");
        objects_to_push = FindObjectsOfType<PushObject>();
        targets = Object.FindObjectsByType<PlayerTarget>(FindObjectsSortMode.None);
        // Debug.Log(targets.Length);
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 player_input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        player_input.Normalize();

        if (player_input.sqrMagnitude > 0.5)
        {
            if (player_move_bool)
            {
                // if not false, button can be pressed down and player keeps moving
                player_move_bool = false;
                movement (player_input);
            }
        }

        else
        {
            player_move_bool = true;
        }
    }

    // Vector2 for 2D
    public bool movement (Vector2 direction)
    {
        // Abs returns absolute value of the float
        if (Mathf.Abs(direction.x) < 0.5)
        {
            direction.x = 0;
        }

        else
        {
            direction.y  = 0;
        }

        direction.Normalize();

        if (restricted(transform.position, direction))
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
    public bool restricted (Vector3 position, Vector2 direction)
    {
        Vector2 new_position = new Vector2(position.x, position.y) + direction;

        // find what can block us
        foreach (var obs in obstacles)
        {
            if (obs.transform.position.x == new_position.x && obs.transform.position.y == new_position.y)
            {
                return true;
            }
        }

        // find what can be pushed
        foreach (var obp in objects_to_push)
        {
            if (obp.transform.position.x == new_position.x && obp.transform.position.y == new_position.y)
            {
                if (obp.movement(direction))
                {
                    return false;
                }

                else
                {
                    return true;
                }
            }
        }

        return false;
    }

    public void check_level_complete()
    {
        Debug.Log(targets.Length);
        foreach (var target in targets)
        {
            if (!target.target_acquired)
            {
                return;
            }
        }
        next_level();
        Debug.Log("Level Complete!");
    }


    public void next_level()
   {
       int current_level = SceneManager.GetActiveScene().buildIndex;
       SceneManager.LoadScene (current_level + 1);
   }


}
