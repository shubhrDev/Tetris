using System.Collections.Generic;
using System.Linq.Expressions;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Tetromino : MonoBehaviour
{ 
    //Variables
    private float time;
    public static float maxTime = 0.5f;
    public static float newPos_Y = 1f;
    static int height = 20;
    static int width = 10;
    static List<Transform> blocks_L = new List<Transform>();
    
    void Update()
    {
        //call functions
        moveDown();
        checkInputs();
        isDead();
    }

    private void moveDown()
    {
        //time.deltaTime = time between each frame
        time += Time.deltaTime;

        //check if 1/2 second has passed
        if (time > maxTime)
        {
            //Debug.Log("1/2 second has passed!");
            transform.position += new Vector3(0, -newPos_Y, 0);

            time = 0;

            //check if the tetromino can move down
            if (!canMove())
            {
                transform.position += new Vector3(0, newPos_Y, 0);
                blocks_L.Add(transform);
                deleteRow();
                TetrominoSpawner.Instance.SpawnTetromino();

                // print(blocks);
                this.enabled = false;
            }
        }
    }


    //check if any block is at the spawner position
    //nullreference exception error handlers are present
    //CLEAR THE LIST AND RESTART THE SCENE IF TRUE IMPORTATNT
    private void isDead()
    {
        float spawnerPos = FindAnyObjectByType<TetrominoSpawner>().transform.position.y;

        foreach (Transform tetromino in blocks_L)
        {
            if (tetromino != null && tetromino.gameObject.activeInHierarchy)
            {
                foreach (Transform block in tetromino)
                {
                    if (block != null && block.gameObject.activeInHierarchy)
                    {
                        if (Mathf.RoundToInt(block.position.y) >= Mathf.RoundToInt(spawnerPos))
                        {
                            Debug.Log("Dies");
                            blocks_L.Clear();
                            SceneManager.LoadScene(0);
                            return;
                        }
                    }
                }
            }
        }
    }

    private void deleteRow()
    {

        //take count of all the blocks at that y coordinate
        for (int i = 0; i < height; i++)
        {
            int count = 0;

            foreach (Transform block in blocks_L)
            {
                foreach (Transform t in block)
                {
                    if (Mathf.RoundToInt(t.position.y) == i)
                    {
                        count++;

                    }
                }
            }
            //check if the row is full
            if (count >= width)
            {
                //add all the blocks to be deleted(list)
                List<Transform> rowBlocks = new List<Transform>();
                Debug.Log("Rows at index: " + i + " - will be deleted");


                foreach (Transform k in blocks_L)
                {
                    foreach (Transform j in k)
                    {
                        if (Mathf.RoundToInt(j.position.y) == i)
                        {
                            rowBlocks.Add(j);
                        }
                    }

                }


                //delete the row
                foreach (Transform block_ in rowBlocks)
                {
                    block_.SetParent(null);
                    Destroy(block_.gameObject);
                }

                //clear the list
                rowBlocks.Clear();

                foreach (Transform t in blocks_L)
                {
                    foreach (Transform moveDownBlock in t)
                    {
                        if (moveDownBlock != null && Mathf.RoundToInt(moveDownBlock.position.y) > i)
                        {
                            moveDownBlock.position += new Vector3(0, -1, 0);
                        }
                    }
                }

                i--; //important to check the same row again as all the rows above have moved down can do multiple lines removal
            }

        }
        
    }

    
    private void checkInputs()
    {

        if (Input.GetKeyDown(KeyCode.W) && gameObject.tag != "O")
        {
            transform.localRotation *= Quaternion.Euler(0, 0, -90);
            if (canMove() == false)
            {
                transform.localRotation *= Quaternion.Euler(0, 0, 90);
            }
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            transform.position -= new Vector3(1, 0, 0);
            if (!canMove())
            {
                transform.position -= new Vector3(-1, 0, 0);
            }
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            transform.position += new Vector3(1, 0, 0);
            if (!canMove())
            {
                transform.position += new Vector3(-1, 0, 0);
            }
        }



        if (Input.GetKey(KeyCode.S))
        {
            maxTime = 0.10f;
        }
        else
        {
            maxTime = 0.5f;
        }
    }

    private bool canMove()
    {
        foreach (Transform children in transform)
        {
            if (children != null && Mathf.RoundToInt(children.position.y) < 0 || Mathf.RoundToInt(children.position.x) > 9 || Mathf.RoundToInt(children.position.x) < 0)
            {

                return false;
            }

            if (children != null && Mathf.RoundToInt(children.position.y) < 20)
            {
                foreach (Transform tetromino in blocks_L)
                {
                    
                    foreach (Transform b in tetromino)
                    {

                        if (Mathf.RoundToInt(children.position.x) == Mathf.RoundToInt(b.position.x) && Mathf.RoundToInt(children.position.y) == Mathf.RoundToInt(b.position.y))
                        {
                            return false;
                        }
                    }
                }
            }
                
        }
        return true;
    }
}
