using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public partial class MuseumRestorerGame : MonoBehaviour
{

    private void Win()
    {
        int score = collected * 100 - mistakes * 25;
        runScore += score;
        bestScore = SaveService.SaveBestScore(level, score);
        SaveService.AddBonusPoints(Mathf.Max(0, score / 10));
        if (level < 3) unlocked = Mathf.Max(unlocked, level + 1);
        SaveService.SetUnlockedLevel(unlocked);

        if (level < 3)
        {
            gachaFreeSpin = true;
            gachaFinalMode = false;
            lastGachaMessage = "";
            ShowGacha();
        }
        else
        {
            lastGachaMessage = "";
            ShowPreGachaSummary();
        }
    }

    private void Lose(bool timeExpired = false)
        {
            screen=5; Clear();
            Header("ПОПЫТКА НЕ УДАЛАСЬ", timeExpired ? "Время вышло — не удалось завершить реставрацию." : "Три ошибки — копии нельзя принимать за подлинники.");
            MakeText(root.transform,"Собрано фрагментов: "+collected+"/"+target,22,Color.white,new Vector2(.5f,.5f),new Vector2(0,55),new Vector2(700,45));
            MakeButton(root.transform,"ПОПРОБОВАТЬ СНОВА",new Vector2(.5f,.5f),new Vector2(0,-25),new Vector2(360,60),()=>StartLevel(level),mint);
            MakeButton(root.transform,"В МЕНЮ",new Vector2(.5f,.5f),new Vector2(0,-105),new Vector2(250,52),ShowMenu);
        }

    private void ShowComplete()
    {
        ShowFinalResults();
    }

    private void ShowPreGachaSummary()
    {
        screen = 11;
        Clear();
        string collection = SaveService.GetCollection();
        string[] prizes = collection.Split(new char[] { '|' }, System.StringSplitOptions.RemoveEmptyEntries);
        string prizeText = prizes.Length == 0 ? "Пока нет предметов в коллекции." : "ВАШИ НАХОДКИ:\n• " + string.Join("\n• ", prizes);
        Header("ТРЕТИЙ УРОВЕНЬ ПРОЙДЕН!", "Все картины отреставрированы. Вот ваши находки.");
        MakeText(root.transform, "БОНУСНЫЕ ОЧКИ: " + SaveService.GetBonusPoints(), 25, mint,
            new Vector2(.5f,.5f), new Vector2(0,95), new Vector2(700,42));
        MakeText(root.transform, prizeText, 20, Color.white,
            new Vector2(.5f,.5f), new Vector2(0,-5), new Vector2(780,150));
        MakeButton(root.transform, "ПЕРЕЙТИ К ФИНАЛЬНОМУ АВТОМАТУ", new Vector2(.5f,.5f),
            new Vector2(0,-155), new Vector2(470,54), () => { gachaFreeSpin = false; gachaFinalMode = true; ShowGacha(); }, mint);
    }

    private void ShowFinalResults()
    {
        screen = 6;
        Clear();
        fireworks.Clear();
        nextFireworkTime = 0f;
        Header("ВЫ МОЛОДЕЦ, " + characterName.ToUpper() + "!", "Все три зала восстановлены, а экспонаты снова сияют. Отличная работа!");
        MakeText(root.transform, "Вы собрали все подлинные фрагменты и успешно отреставрировали картины!", 21, Color.white,
            new Vector2(.5f,.5f), new Vector2(0,125), new Vector2(950,48));
        MakeText(root.transform, "ИТОГОВЫЕ ОЧКИ: " + runScore, 27, gold,
            new Vector2(.5f,.5f), new Vector2(0,75), new Vector2(700,42));
        MakeText(root.transform, "БОНУСНЫЕ ОЧКИ: " + SaveService.GetBonusPoints(), 23, mint,
            new Vector2(.5f,.5f), new Vector2(0,28), new Vector2(700,38));
        string collection = SaveService.GetCollection();
        string[] prizes = collection.Split(new char[] { '|' }, System.StringSplitOptions.RemoveEmptyEntries);
        string prizeText = prizes.Length == 0 ? "Пока нет предметов — загляните в автомат находок!" : "ВАШИ НАХОДКИ:\n• " + string.Join("\n• ", prizes);
        MakeText(root.transform, prizeText, 18, Color.white,
            new Vector2(.5f,.5f), new Vector2(0,-55), new Vector2(780,145));
        MakeText(root.transform, "Спасибо за бережную работу, " + characterName + "! Теперь это настоящая музейная коллекция.", 17, gold,
            new Vector2(.5f,.5f), new Vector2(0,-145), new Vector2(850,34));
        MakeButton(root.transform, "В ГЛАВНОЕ МЕНЮ", new Vector2(.5f,.5f),
            new Vector2(0,-225), new Vector2(280,46), ShowMenu);
    }

    private void UpdateFireworks()
    {
        nextFireworkTime -= Time.deltaTime;
        if (nextFireworkTime <= 0f)
        {
            SpawnFireworkBurst();
            nextFireworkTime = Random.Range(0.55f, 1.05f);
        }

        for (int i = fireworks.Count - 1; i >= 0; i--)
        {
            FireworkParticle particle = fireworks[i];
            particle.life -= Time.deltaTime;
            if (particle.life <= 0f)
            {
                if (particle.rect != null) Destroy(particle.rect.gameObject);
                fireworks.RemoveAt(i);
                continue;
            }
            particle.velocity += new Vector2(0f, -95f) * Time.deltaTime;
            particle.rect.anchoredPosition += particle.velocity * Time.deltaTime;
            float fade = Mathf.Clamp01(particle.life / particle.maxLife);
            Color c = particle.image.color; c.a = fade; particle.image.color = c;
            particle.rect.localRotation = Quaternion.Euler(0, 0, particle.rect.localEulerAngles.z + 140f * Time.deltaTime);
        }
    }

    private void SpawnFireworkBurst()
    {
        if (effectsAudioSource != null)
            effectsAudioSource.PlayOneShot(Resources.Load<AudioClip>("Audio/FireworkBurst"), 0.55f);

        Vector2 center = new Vector2(Random.Range(-440f, 440f), Random.Range(-20f, 230f));
        Color[] palette = { gold, mint, new Color(1f,.42f,.35f), new Color(.55f,.72f,1f), new Color(1f,.65f,.88f) };
        Color burstColor = palette[Random.Range(0, palette.Length)];
        int count = 18;
        for (int i = 0; i < count; i++)
        {
            float angle = (Mathf.PI * 2f * i) / count + Random.Range(-.08f,.08f);
            float speed = Random.Range(90f, 190f);
            GameObject go = new GameObject("FireworkSpark", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(root.transform, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(.5f,.5f);
            rect.anchoredPosition = center;
            float size = Random.Range(5f, 10f);
            rect.sizeDelta = new Vector2(size, size * 1.7f);
            Image image = go.GetComponent<Image>(); image.color = burstColor;
            fireworks.Add(new FireworkParticle {
                rect = rect,
                velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed,
                life = Random.Range(1.0f,1.65f), maxLife = 1.65f,
                image = image
            });
        }
    }

    private void ShowPause(bool fromFocus)
        {
            screen=3; isPaused=true; Clear(); Header(fromFocus ? "ПАУЗА — ОКНО ПОТЕРЯЛО ФОКУС" : "ПАУЗА", "Игра остановлена. Продолжение только по кнопке.");
            MakeButton(root.transform,"ПРОДОЛЖИТЬ",new Vector2(.5f,.5f),new Vector2(0,45),new Vector2(320,60),Resume,mint);
            MakeButton(root.transform,"В ГЛАВНОЕ МЕНЮ",new Vector2(.5f,.5f),new Vector2(0,-35),new Vector2(320,58),ShowMenu);
        }

    private void Resume()
        {
            BuildBoardAfterPause();
        }

    private void BuildBoardAfterPause()
        {
        
            int savedCollected=collected, savedMistakes=mistakes, savedPlayer=playerController.CurrentCell;
            List<int> savedTypes=new List<int>(tileTypes);
            BuildBoard();
            collected=savedCollected; mistakes=savedMistakes; playerController.SetCell(savedPlayer);
            tileTypes.Clear(); tileTypes.AddRange(savedTypes);
            UpdateBoard();
            focusPause=false;
        }
}
