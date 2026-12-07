using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public partial class MuseumRestorerGame : MonoBehaviour
{

    private void CreateCanvas()
        {
            GameObject canvasObject = new GameObject("MuseumRestorerCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }
        }

    private void Clear()
        {
            if (root != null) Destroy(root);
            root = new GameObject("Screen");
            root.transform.SetParent(canvas.transform, false);
            RectTransform rt = root.AddComponent<RectTransform>();
            // Keep interactive UI inside the device safe area (notches / rounded corners).
            Rect safe = Screen.safeArea;
            Vector2 min = safe.position;
            Vector2 max = safe.position + safe.size;
            min.x /= Screen.width; min.y /= Screen.height;
            max.x /= Screen.width; max.y /= Screen.height;
            rt.anchorMin = min; rt.anchorMax = max;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            Image back = root.AddComponent<Image>(); back.color = bg;
            isPaused = false;
        }

    private Text MakeText(Transform parent, string value, int size, Color color, Vector2 anchor, Vector2 pos, Vector2 boxSize, TextAnchor align = TextAnchor.MiddleCenter)
        {
            GameObject go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform r = go.GetComponent<RectTransform>();
            r.anchorMin = anchor; r.anchorMax = anchor; r.anchoredPosition = pos; r.sizeDelta = boxSize;
            Text t = go.GetComponent<Text>();
            t.font = font; t.text = value; t.fontSize = size; t.color = color; t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

    private Button MakeButton(Transform parent, string label, Vector2 anchor, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction action, Color? color = null)
        {
            GameObject go = new GameObject("Button_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform r = go.GetComponent<RectTransform>();
            r.anchorMin = anchor; r.anchorMax = anchor; r.anchoredPosition = pos; r.sizeDelta = size;
            Image image = go.GetComponent<Image>();
            image.color = color ?? panel;
            Button b = go.GetComponent<Button>();
            b.targetGraphic = image;
            b.onClick.AddListener(action);
            Text txt = MakeText(go.transform, label, 22, Color.white, new Vector2(0.5f,0.5f), Vector2.zero, size - new Vector2(12,8));
            txt.fontStyle = FontStyle.Bold;
            return b;
        }

    private void Header(string title, string subtitle = "")
        {
            MakeText(root.transform, title, 38, gold, new Vector2(0.5f,1f), new Vector2(0,-65), new Vector2(1000,60));
            if (!string.IsNullOrEmpty(subtitle))
                MakeText(root.transform, subtitle, 18, Color.white, new Vector2(0.5f,1f), new Vector2(0,-112), new Vector2(1050,38));
        }

    private void ShowMenu()
        {
            screen = 0; Clear(); Header("МУЗЕЙНЫЙ РЕСТАВРАТОР", "Восстанови древнюю мозаику — найди подлинные фрагменты");
            MakeButton(root.transform, "ИГРАТЬ", new Vector2(.5f,.5f), new Vector2(0,105), new Vector2(300,58), ShowLevels, mint);
            MakeButton(root.transform, "ОБУЧЕНИЕ", new Vector2(.5f,.5f), new Vector2(0,35), new Vector2(300,54), () => ShowTutorial(true));
            MakeButton(root.transform, "НАСТРОЙКИ", new Vector2(.5f,.5f), new Vector2(0,-30), new Vector2(300,54), ShowSettings);
            MakeButton(root.transform, "ОБ ИГРЕ", new Vector2(.5f,.5f), new Vector2(0,-95), new Vector2(300,54), ShowAbout);
            MakeButton(root.transform, "ВЫХОД", new Vector2(.5f,.5f), new Vector2(0,-160), new Vector2(300,54), () => Application.Quit());
            MakeText(root.transform, "Управление: WASD, стрелки или соседние клетки мышью.", 15, Color.white, new Vector2(.5f,0), new Vector2(0,18), new Vector2(1000,30));
        }

    private void ShowLevels()
        {
            screen = 1; Clear(); Header("ВЫБОР УРОВНЯ", "Открытые уровни доступны для прохождения");
            for (int i=1;i<=3;i++)
            {
                int n=i;
                bool open = i<=unlocked;
                int record = SaveService.GetBestScore(i);
                string label = open
                    ? "УРОВЕНЬ " + i + "   •   РЕКОРД: " + record
                    : "УРОВЕНЬ " + i + "   •   ЗАКРЫТ";

                MakeButton(root.transform, label,
                    new Vector2(.5f,.5f), new Vector2(0,100-(i-1)*90), new Vector2(500,62),
                    () => { if(n<=unlocked) StartLevel(n); }, open ? mint : new Color(.25f,.27f,.31f));
            }
            MakeButton(root.transform, "НАЗАД", new Vector2(.5f,0), new Vector2(0,55), new Vector2(220,52), ShowMenu);
        }

    private void ShowSettings()
        {
            screen=7; Clear(); Header("НАСТРОЙКИ", "Громкость сохраняется между запусками игры");
            MakeText(root.transform,"ГРОМКОСТЬ",20,Color.white,new Vector2(.5f,.5f),new Vector2(0,55),new Vector2(300,40));
        
            GameObject sgo=new GameObject("VolumeSlider",typeof(RectTransform),typeof(Slider));
            sgo.transform.SetParent(root.transform,false);
            RectTransform sr=sgo.GetComponent<RectTransform>();
            sr.anchorMin=new Vector2(.5f,.5f); sr.anchorMax=new Vector2(.5f,.5f);
            sr.anchoredPosition=new Vector2(0,-5); sr.sizeDelta=new Vector2(420,34);

            GameObject bgObj=new GameObject("Background",typeof(RectTransform),typeof(Image));
            bgObj.transform.SetParent(sgo.transform,false);
            RectTransform bgRect=bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin=Vector2.zero; bgRect.anchorMax=Vector2.one;
            bgRect.offsetMin=Vector2.zero; bgRect.offsetMax=Vector2.zero;
            Image bgImage=bgObj.GetComponent<Image>(); bgImage.color=new Color(.25f,.29f,.37f);

            GameObject fillArea=new GameObject("Fill Area",typeof(RectTransform));
            fillArea.transform.SetParent(sgo.transform,false);
            RectTransform faRect=fillArea.GetComponent<RectTransform>();
            faRect.anchorMin=new Vector2(0,.25f); faRect.anchorMax=new Vector2(1,.75f);
            faRect.offsetMin=new Vector2(8,0); faRect.offsetMax=new Vector2(-8,0);
            GameObject fillObj=new GameObject("Fill",typeof(RectTransform),typeof(Image));
            fillObj.transform.SetParent(fillArea.transform,false);
            RectTransform fillRect=fillObj.GetComponent<RectTransform>();
            fillRect.anchorMin=Vector2.zero; fillRect.anchorMax=Vector2.one;
            fillRect.offsetMin=Vector2.zero; fillRect.offsetMax=Vector2.zero;
            Image fillImage=fillObj.GetComponent<Image>(); fillImage.color=mint;

            GameObject slideArea=new GameObject("Handle Slide Area",typeof(RectTransform));
            slideArea.transform.SetParent(sgo.transform,false);
            RectTransform saRect=slideArea.GetComponent<RectTransform>();
            saRect.anchorMin=Vector2.zero; saRect.anchorMax=Vector2.one;
            saRect.offsetMin=new Vector2(12,0); saRect.offsetMax=new Vector2(-12,0);
            GameObject handleObj=new GameObject("Handle",typeof(RectTransform),typeof(Image));
            handleObj.transform.SetParent(slideArea.transform,false);
            RectTransform handleRect=handleObj.GetComponent<RectTransform>();
            handleRect.sizeDelta=new Vector2(24,34);
            Image handleImage=handleObj.GetComponent<Image>(); handleImage.color=gold;

            volumeSlider=sgo.GetComponent<Slider>();
            volumeSlider.minValue=0; volumeSlider.maxValue=1; volumeSlider.wholeNumbers=false;
            volumeSlider.direction=Slider.Direction.LeftToRight;
            volumeSlider.fillRect=fillRect; volumeSlider.handleRect=handleRect;
            volumeSlider.targetGraphic=handleImage; volumeSlider.value=volume;
            volumeSlider.onValueChanged.AddListener(v=>{volume=v;AudioListener.volume=v;SaveService.SetVolume(v);});
            Text volumePercentText=MakeText(root.transform,Mathf.RoundToInt(volume*100)+"%",18,gold,new Vector2(.5f,.5f),new Vector2(0,-48),new Vector2(120,30));
            volumeSlider.onValueChanged.AddListener(v=>volumePercentText.text=Mathf.RoundToInt(v*100)+"%");
            MakeButton(root.transform,"НАЗАД",new Vector2(.5f,.5f),new Vector2(0,-125),new Vector2(220,54),ShowMenu);
        }

    private int tutorialStep = 0;

    private void ShowTutorial(bool allowReopen)
    {
        screen = 8;
        tutorialStep = 0;
        DrawTutorialStep();
    }

    private void DrawTutorialStep()
    {
        Clear();
        string[] titles = { "ШАГ 1 ИЗ 3 — ЦЕЛЬ", "ШАГ 2 ИЗ 3 — ДВИЖЕНИЕ", "ШАГ 3 ИЗ 3 — ОШИБКИ" };
        string[] descriptions = {
            "Ты — музейный реставратор. Найди все подлинные фрагменты мозаики, чтобы восстановить экспонат.",
            "Перемещайся на соседние клетки мышью или используй WASD и стрелки. Исследуй поле и выбирай маршрут.",
            "Подлинные фрагменты отмечены ◇, подделки — ✕. За три ошибки попытка завершится. Собирай фрагменты и набирай очки."
        };
        Header(titles[tutorialStep], "Краткое обучение — его можно открыть повторно из главного меню");
        MakeText(root.transform, descriptions[tutorialStep], 23, Color.white,
            new Vector2(.5f,.5f), new Vector2(0,20), new Vector2(850,150));
        MakeText(root.transform, "● — твой персонаж     ◇ — подлинник     ✕ — подделка",
            18, gold, new Vector2(.5f,.5f), new Vector2(0,-90), new Vector2(850,40));
        if (tutorialStep > 0)
            MakeButton(root.transform, "НАЗАД", new Vector2(.5f,.5f), new Vector2(-175,-175),
                new Vector2(190,52), () => { tutorialStep--; DrawTutorialStep(); });
        MakeButton(root.transform, tutorialStep == 2 ? "ЗАВЕРШИТЬ" : "ДАЛЕЕ",
            new Vector2(.5f,.5f), new Vector2(65,-175), new Vector2(220,52),
            () => {
                if (tutorialStep < 2) { tutorialStep++; DrawTutorialStep(); }
                else { SaveService.SetTutorialSeen(); ShowMenu(); }
            }, mint);
        MakeButton(root.transform, "ПРОПУСТИТЬ", new Vector2(.5f,.5f), new Vector2(0,-245),
            new Vector2(220,42), () => { SaveService.SetTutorialSeen(); ShowMenu(); });
    }

    private void ShowAbout()
    {
        screen = 9;
        Clear();
        Header("ОБ ИГРЕ", "Museum Restorer — учебная 2D-игра");
        MakeText(root.transform,
            "Ты работаешь реставратором музейной мозаики. Исследуй игровое поле, находи подлинные фрагменты и не принимай копии за оригиналы.\n\nВ игре три уровня сложности, система очков и сохранение рекордов.\n\nУправление: WASD, стрелки или щелчок по соседней клетке.\n\nУчебный проект. Версия 1.0.",
            20, Color.white, new Vector2(.5f,.5f), new Vector2(0,0), new Vector2(900,300));
        MakeButton(root.transform, "ОБУЧЕНИЕ", new Vector2(.5f,.5f), new Vector2(0,-180),
            new Vector2(230,52), () => ShowTutorial(true), mint);
        MakeButton(root.transform, "НАЗАД", new Vector2(.5f,.5f), new Vector2(0,-245),
            new Vector2(220,48), ShowMenu);
    }
}
