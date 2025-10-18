using UnityEngine;

public class GameResult : MonoBehaviour
{
    [SerializeField] private GameObject[] titles;

    private void OnEnable()
    {
        ResetState();
    }

    public void Lose()
    {
        titles[0].SetActive(true);
    }

    public void Win()
    {
        titles[1].SetActive(true);
    }

    public void ResetState()
    {
        if (titles == null)
        {
            return;
        }

        foreach (GameObject title in titles)
        {
            if (title != null)
            {
                title.SetActive(false);
            }
        }
    }
}
