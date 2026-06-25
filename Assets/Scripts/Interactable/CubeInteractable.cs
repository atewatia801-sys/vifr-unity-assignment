using UnityEngine;

public class CubeInteractable : BaseInteractable
{
    [SerializeField] private bool isCorrect = false;

    private Renderer cubeRenderer;
    private Color originalColor;
    private bool hasBeenSolved = false;

    private void Awake()
    {
        cubeRenderer = GetComponent<Renderer>();
        originalColor = cubeRenderer.material.color;
    }

    public void SetCorrect(bool value)
    {
        isCorrect = value;
    }

    public override void Interact()
    {
        if (hasBeenSolved)
            return;

        if (isCorrect)
        {
            cubeRenderer.material.color = Color.white;
            hasBeenSolved = true;

            UIManager.Instance.ShowMessage("Correct");
            AudioManager.Instance.PlaySuccess();
        }
        else
        {
            StartCoroutine(FlashRed());
        }
    }

    private System.Collections.IEnumerator FlashRed()
    {
        cubeRenderer.material.color = Color.red;

        yield return new WaitForSeconds(0.2f);

        cubeRenderer.material.color = originalColor;

        UIManager.Instance.ShowMessage("Try Again");
        AudioManager.Instance.PlayWrong();
    }
}