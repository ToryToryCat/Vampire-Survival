using System.Linq;
using UnityEngine;

public class LevelUp : MonoBehaviour
{
    private RectTransform rect;
    private Item[] items;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        items = GetComponentsInChildren<Item>(true);
    }

    public void Show()
    {
        Next();
        rect.localScale = Vector3.one;
        GameManager.Instance.Stop();
        AudioManager.Instance?.PlaySfx(AudioManager.Sfx.LevelUp);
        AudioManager.Instance?.EffectBgm(true);
    }

    public void Hide()
    {
        rect.localScale = Vector3.zero;
        GameManager.Instance.Resume();
        AudioManager.Instance?.PlaySfx(AudioManager.Sfx.Select);
        AudioManager.Instance?.EffectBgm(false);
    }

    public void Select(int index)
    {
        if (index < 0 || index >= items.Length)
        {
            return;
        }

        items[index].OnClikc();
    }

    public void Next()
    {
        foreach (Item item in items)
        {
            item.gameObject.SetActive(false);
        }

        int[] ran = Enumerable.Range(0, items.Length).OrderBy(_ => Random.value).Take(3).ToArray();

        for (int i = 0; i < ran.Length; i++)
        {
            Item ranItem = items[ran[i]];

            if (ranItem.level == ranItem.data.damages.Length)
            {
                items[4].gameObject.SetActive(true);
            }
            else
            {
                ranItem.gameObject.SetActive(true);
            }
        }
    }
}
