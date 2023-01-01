using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.SceneManagement;
using UnityEngine;




public class GameController : MonoBehaviour
{
    private const string PLAYER_GAME_OBJECT_NAME = "Players";
    private const string CLOWN_GAME_OBJECT_NAME = "Clown";

    private const string PLATFORM_GAME_OBJECT_NAME = "ground";
    private const string PLATFORM_2_GAME_OBJECT_NAME = "ground2";
    private const string LEFT_WALL = "LeftWall";

    //[SerializeField] private float 

    [SerializeField] private Transform player;
    [SerializeField] private Transform leftWall;
    private float platformWidth;
    [SerializeField] private Transform leftPlatform;
    [SerializeField] private Transform rightPlatform;
    [SerializeField] private Transform generalObstacle;


    


    // Start is called before the first frame update
    void Start()
    {
        rightPlatform.gameObject.SetActive(false);
        platformWidth = leftPlatform.GetComponent<BoxCollider2D>().size.x;
        generalObstacle = Instantiate(Resources.Load("General obstacle"),
            new Vector3(player.position.x + 15, 0, 0), Quaternion.identity, leftPlatform) as Transform;
        
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player.position.x > leftPlatform.position.x + (platformWidth/2) - 15 && !rightPlatform.gameObject.activeSelf)
        {
            rightPlatform.gameObject.SetActive(true);
        }

        if (player.position.x > leftPlatform.position.x + (platformWidth/2) + 15)
        {
            platformWidth = rightPlatform.GetComponent<BoxCollider2D>().size.x;
            leftPlatform.position = rightPlatform.position + platformWidth * Vector3.right;
            leftPlatform.gameObject.SetActive(false);
            (leftPlatform, rightPlatform) = (rightPlatform, leftPlatform);
            leftWall.position = leftPlatform.position + Vector3.left * (platformWidth/2);
        }
        
    }
}
