using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ToNext : MonoBehaviour
{
    [SerializeField] private GameObject nextMaze;
    [SerializeField] private bool done = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (done) SceneManager.LoadScene("Iteration 5 Puzzle");
        collision.transform.position = nextMaze.transform.position;
    }

}
