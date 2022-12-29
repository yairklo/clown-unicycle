using System.Collections;
using System.Collections.Generic;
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

    


    // Start is called before the first frame update
    void Start()
    {
        /*for (int i = 0; i < transform.childCount; i++)
        {
            Transform temp = transform.GetChild(i);
            if (temp.name == PLAYER_GAME_OBJECT_NAME)
            {
                for (int j = 0; j < temp.childCount; j++)
                {
                    Transform temp2 = temp.GetChild(j);
                    if (temp2.name == CLOWN_GAME_OBJECT_NAME)
                    {
                        player = temp2;
                    }
                }
            }

            if (temp.name == PLATFORM_GAME_OBJECT_NAME)
                leftPlatform = temp;
            if (temp.name == PLATFORM_2_GAME_OBJECT_NAME)
                rightPlatform = temp;
            if (temp.name == LEFT_WALL)
                leftWall = temp;
        }*/
        rightPlatform.gameObject.SetActive(false);
        platformWidth = leftPlatform.lossyScale.x;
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
            platformWidth = rightPlatform.lossyScale.x;
            leftPlatform.position = rightPlatform.position + platformWidth * Vector3.right;
            leftPlatform.gameObject.SetActive(false);
            (leftPlatform, rightPlatform) = (rightPlatform, leftPlatform);
            leftWall.position = leftPlatform.position + Vector3.left * (platformWidth/2);
        }
        
    }
}
