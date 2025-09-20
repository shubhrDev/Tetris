using UnityEditor;
using UnityEngine;

public class TetrominoSpawner : MonoBehaviour
{
    [Header("Tetromino Prefabs")]
    public GameObject[] tetrominoes;
    public static TetrominoSpawner Instance;
    void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        SpawnTetromino();
    }
    public void SpawnTetromino()
    {
        int randomTetromino = Random.Range(0, tetrominoes.Length);
        Instantiate(tetrominoes[randomTetromino], this.transform.position, Quaternion.identity);
    }
}
