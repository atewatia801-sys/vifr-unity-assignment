using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private BaseInteractable[] interactables;

    private void Start()
    {
        int randomIndex = Random.Range(0, interactables.Length);

        CubeInteractable cube =
            interactables[randomIndex] as CubeInteractable;

        if (cube != null)
        {
            cube.SetCorrect(true);
        }
    }
}