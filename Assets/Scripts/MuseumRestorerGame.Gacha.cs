using UnityEngine;
using UnityEngine.UI;

public partial class MuseumRestorerGame : MonoBehaviour
{
    private static readonly string[] MuseumItems =
    {
        "Древняя монета", "Фрагмент античной вазы", "Музейный ключ",
        "Старинная печать", "Миниатюрная статуэтка", "Древний кристалл"
    };

    private void ShowGacha()
    {
        screen = 10;
        Clear();
        Header("АВТОМАТ МУЗЕЙНЫХ НАХОДОК",
            gachaFinalMode ? "Финальная коллекция: попытки стоят 30 бонусных очков" :
            "Награда за прохождение уровня — первая попытка бесплатная");
        MakeText(root.transform, "БОНУСНЫЕ ОЧКИ: " + SaveService.GetBonusPoints(),
            22, gold, new Vector2(.5f,1f), new Vector2(0,-150), new Vector2(500,38));

        DrawGachaMachine(new Vector2(0,20));

        if (!string.IsNullOrEmpty(lastGachaMessage))
            MakeText(root.transform, lastGachaMessage, 19, mint,
                new Vector2(.5f,.5f), new Vector2(0,-115), new Vector2(800,60));

        if (gachaFreeSpin)
        {
            MakeButton(root.transform, "БЕСПЛАТНО КРУТИТЬ", new Vector2(.5f,.5f),
                new Vector2(0,-190), new Vector2(330,56), SpinGacha, mint);
        }
        else
        {
            MakeButton(root.transform, "КРУТИТЬ ЗА 30 ОЧКОВ", new Vector2(.5f,.5f),
                new Vector2(0,-190), new Vector2(330,56), BuyGachaSpin, mint);
        }

        if (gachaFinalMode)
        {
            MakeButton(root.transform, "ЗАВЕРШИТЬ", new Vector2(.5f,.5f),
                new Vector2(0,-260), new Vector2(220,46), ShowFinalResults);
        }
        else
        {
            MakeButton(root.transform, "ПРОДОЛЖИТЬ", new Vector2(.5f,.5f),
                new Vector2(0,-260), new Vector2(220,46), ContinueAfterGacha);
        }
    }

    private void DrawGachaMachine(Vector2 position)
    {
        GameObject body = new GameObject("MuseumGachaMachine", typeof(RectTransform), typeof(Image));
        body.transform.SetParent(root.transform, false);
        RectTransform r = body.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = new Vector2(.5f,.5f);
        r.anchoredPosition = position;
        r.sizeDelta = new Vector2(310,250);
        body.GetComponent<Image>().color = new Color(.30f,.20f,.12f);

        GameObject glass = new GameObject("GlassDisplay", typeof(RectTransform), typeof(Image));
        glass.transform.SetParent(body.transform, false);
        RectTransform gr = glass.GetComponent<RectTransform>();
        gr.anchorMin = new Vector2(.5f,.5f); gr.anchorMax = new Vector2(.5f,.5f);
        gr.anchoredPosition = new Vector2(0,30); gr.sizeDelta = new Vector2(270,165);
        glass.GetComponent<Image>().color = new Color(.12f,.25f,.28f);

        string[] capsuleColors = { "●", "●", "●", "●", "●", "●" };
        Color[] colors = { new Color(.8f,.25f,.22f), new Color(.25f,.65f,.4f),
            new Color(.25f,.45f,.8f), new Color(.9f,.7f,.25f),
            new Color(.75f,.45f,.75f), new Color(.9f,.9f,.85f) };
        for (int i=0;i<6;i++)
            MakeText(glass.transform, capsuleColors[i], 34, colors[i],
                new Vector2((i%3)*.32f+.18f, (i/3)*.55f+.22f),
                Vector2.zero, new Vector2(60,55));

        GameObject slot = new GameObject("CapsuleSlot", typeof(RectTransform), typeof(Image));
        slot.transform.SetParent(body.transform, false);
        RectTransform sr = slot.GetComponent<RectTransform>();
        sr.anchorMin = sr.anchorMax = new Vector2(.5f,.5f);
        sr.anchoredPosition = new Vector2(0,-88); sr.sizeDelta = new Vector2(130,30);
        slot.GetComponent<Image>().color = new Color(.08f,.08f,.08f);
        MakeText(body.transform, "МУЗЕЙНЫЕ НАХОДКИ", 14, gold,
            new Vector2(.5f,1f), new Vector2(0,-8), new Vector2(270,28));
    }

    private void SpinGacha()
    {
        if (!gachaFreeSpin) return;
        gachaFreeSpin = false;
        RollGachaReward();
        ShowGacha();
    }

    private void BuyGachaSpin()
    {
        if (!SaveService.SpendBonusPoints(30))
        {
            lastGachaMessage = "Недостаточно бонусных очков. Нужно 30.";
            ShowGacha();
            return;
        }
        RollGachaReward();
        ShowGacha();
    }

    private void RollGachaReward()
    {
        lastGachaPoints = 0;
        int roll = Random.Range(0,100);
        if (roll < 10)
        {
            lastGachaMessage = "В этот раз капсула оказалась пустой. Попробуй ещё!";
            return;
        }

        if (roll < 55)
        {
            lastGachaPoints = Random.Range(5,21);
            SaveService.AddBonusPoints(lastGachaPoints);
            lastGachaMessage = "НАГРАДА: +" + lastGachaPoints + " бонусных очков!";
            return;
        }

        string item = MuseumItems[Random.Range(0,MuseumItems.Length)];
        bool isNew = SaveService.AddCollectionItem(item);
        lastGachaMessage = isNew ? "НОВАЯ НАХОДКА: " + item + "!" :
            "Повторная находка: " + item + ". Предмет уже есть в коллекции.";
    }

    private void ContinueAfterGacha()
    {
        lastGachaMessage = "";
        StartLevel(level + 1);
    }
}
