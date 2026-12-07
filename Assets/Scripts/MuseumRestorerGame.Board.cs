using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public partial class MuseumRestorerGame : MonoBehaviour
{

    private void StartLevel(int n)
        {
            level = n;
            target = LevelData.GetAuthenticCount(n); 
            copies = LevelData.GetFakeCount(n);
            remainingTime = LevelData.GetTimeLimit(n);
            collected = 0; mistakes = 0; playerController.SetCell(0);
            BuildBoard();
            StartBackgroundMusicForLevel();
        }

    private void BuildBoard()
        {
            screen = 2; Clear();
            DrawMuseumGallery();
            Header("УРОВЕНЬ " + level, "Подлинные фрагменты: " + target + "   |   Подделки: " + copies + "   |   Допустимо ошибок: 2");
            statusText = MakeText(root.transform, "", 20, Color.white, new Vector2(.5f,1f), new Vector2(0,-160), new Vector2(650,35));
            infoText = MakeText(root.transform, "", 18, gold, new Vector2(.5f,0), new Vector2(0,65), new Vector2(900,35));
            timerText = MakeText(root.transform, "", 20, gold, new Vector2(1f,1f), new Vector2(-125,-160), new Vector2(220,35));
            messageText = MakeText(root.transform, "Двигайся по полю и собирай мозаику", 16, Color.white, new Vector2(.5f,0), new Vector2(0,30), new Vector2(900,30));
            tileButtons.Clear(); tileTypes.Clear(); tileLabels = new Text[48];
            tileIcons = new Image[48];
            // Generate a random layout only when every authentic fragment can be
            // reached from the starting cell without stepping on a fake.
            bool validLayout = false;
            for (int attempt = 0; attempt < 1000 && !validLayout; attempt++)
            {
                for (int i = 0; i < 48; i++) tileTypes.Add(0);
                List<int> slots = new List<int>();
                for (int i = 1; i < 48; i++) slots.Add(i);
                Shuffle(slots);

                int k = 0;
                for (int i = 0; i < target; i++) tileTypes[slots[k++]] = 1;
                for (int i = 0; i < copies; i++) tileTypes[slots[k++]] = 2;

                validLayout = AllAuthenticsReachableWithoutFakes();
                if (!validLayout) tileTypes.Clear();
            }
            if (!validLayout)
            {
                // Safe deterministic fallback: authentic fragments first, then fakes.
                tileTypes.Clear();
                for (int i = 0; i < 48; i++) tileTypes.Add(0);
                for (int i = 0; i < target; i++) tileTypes[i + 1] = 1;
                for (int i = 0; i < copies; i++) tileTypes[47 - i] = 2;
            }

            for(int i=0;i<48;i++)
            {
                int idx=i;
                int row=i/8, col=i%8;
                Vector2 anchor = new Vector2(.5f,.5f);
                Vector2 pos = new Vector2(-315 + col*90, 125 - row*58);
                Button b = MakeButton(root.transform, "", anchor, pos, new Vector2(76,46), () => TryStep(idx), new Color(.24f,.28f,.36f));
                tileButtons.Add(b);
                Artifact artifact = b.gameObject.AddComponent<Artifact>();
                artifact.SetType((ArtifactType)tileTypes[i]);
                if (tileTypes[i] == (int)ArtifactType.Authentic)
                    b.gameObject.name = "AuthenticArtifact_" + i;
                else if (tileTypes[i] == (int)ArtifactType.Fake)
                {
                    b.gameObject.name = "FakeArtifact_" + i;
                    b.gameObject.AddComponent<Hazard>();
                }
                else
                    b.gameObject.name = "EmptyTile_" + i;
                Text label = b.GetComponentInChildren<Text>(); tileLabels[i]=label;
                label.text = "·";
                label.fontSize = 22;

                GameObject iconObject = new GameObject("TileIcon", typeof(RectTransform), typeof(Image));
                iconObject.transform.SetParent(b.transform, false);
                RectTransform iconRect = iconObject.GetComponent<RectTransform>();
                iconRect.anchorMin = new Vector2(0.5f, 0.5f);
                iconRect.anchorMax = new Vector2(0.5f, 0.5f);
                iconRect.anchoredPosition = Vector2.zero;
                iconRect.sizeDelta = new Vector2(44, 44);
                tileIcons[i] = iconObject.GetComponent<Image>();
                tileIcons[i].raycastTarget = false;
            }
            UpdateBoard();
            MakeButton(root.transform, "ПАУЗА", new Vector2(1f,0f), new Vector2(-105,52), new Vector2(180,48), () => ShowPause(false));
            MakeButton(root.transform, "МЕНЮ", new Vector2(0f,0f), new Vector2(105,52), new Vector2(180,48), ShowMenu);
        }



    private void DrawMuseumGallery()
    {
        Image wall = root.GetComponent<Image>();
        if (wall != null) wall.color = new Color(.13f,.10f,.12f);

        // Each level changes the featured artwork in the gallery. The four frames
        // show simplified, instantly recognizable compositions inspired by classics.
        int featured = Mathf.Clamp(level - 1, 0, 2);
        AddGalleryFrame(new Vector2(-505,95), new Vector2(125,155), new Color(.62f,.45f,.20f), featured);
        AddGalleryFrame(new Vector2(505,95), new Vector2(125,155), new Color(.62f,.45f,.20f), (featured + 1) % 4);
        AddGalleryFrame(new Vector2(-505,-105), new Vector2(125,135), new Color(.62f,.45f,.20f), (featured + 2) % 4);
        AddGalleryFrame(new Vector2(505,-105), new Vector2(125,135), new Color(.62f,.45f,.20f), (featured + 3) % 4);

        AddGalleryPanel(new Vector2(0,-205), new Vector2(790,10), new Color(.42f,.29f,.17f));
        AddGalleryPanel(new Vector2(0,205), new Vector2(790,8), new Color(.42f,.29f,.17f));
    }

    private void AddGalleryFrame(Vector2 position, Vector2 size, Color frameColor, int artwork)
    {
        GameObject frame = new GameObject("MuseumPaintingFrame", typeof(RectTransform), typeof(Image));
        frame.transform.SetParent(root.transform, false);
        RectTransform fr = frame.GetComponent<RectTransform>();
        fr.anchorMin = fr.anchorMax = new Vector2(.5f,.5f);
        fr.anchoredPosition = position; fr.sizeDelta = size;
        frame.GetComponent<Image>().color = frameColor;

        GameObject art = new GameObject("FamousPaintingSketch", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
        art.transform.SetParent(frame.transform, false);
        RectTransform ar = art.GetComponent<RectTransform>();
        ar.anchorMin = new Vector2(0,0); ar.anchorMax = new Vector2(1,1);
        ar.offsetMin = new Vector2(7,7); ar.offsetMax = new Vector2(-7,-7);
        Color[] backgrounds = { new Color(.25f,.31f,.29f), new Color(.06f,.12f,.29f),
            new Color(.78f,.62f,.25f), new Color(.16f,.34f,.48f) };
        art.GetComponent<Image>().color = backgrounds[artwork];
        DrawSchematicArtwork(art.transform, artwork);
    }

    private void DrawSchematicArtwork(Transform parent, int artwork)
    {
        string[] names = { "МОНА ЛИЗА", "ЗВЁЗДНАЯ НОЧЬ", "ПОДСОЛНУХИ", "БОЛЬШАЯ ВОЛНА" };
        Color cream = new Color(.96f,.83f,.58f);
        if (artwork == 0)
        {
            // Mona Lisa: landscape, face, hair and folded green dress.
            AddPaintingShape(parent, new Vector2(0,34), new Vector2(82,38), new Color(.18f,.31f,.24f));
            AddPaintingShape(parent, new Vector2(0,-17), new Vector2(58,45), new Color(.13f,.25f,.20f));
            AddPaintingDot(parent, new Vector2(0,24), 22, cream);
            AddPaintingShape(parent, new Vector2(0,38), new Vector2(28,9), new Color(.12f,.08f,.06f));
            AddPaintingShape(parent, new Vector2(-14,25), new Vector2(8,29), new Color(.12f,.08f,.06f));
            AddPaintingShape(parent, new Vector2(14,25), new Vector2(8,29), new Color(.12f,.08f,.06f));
            AddPaintingShape(parent, new Vector2(0,10), new Vector2(2,7), new Color(.28f,.16f,.10f));
        }
        else if (artwork == 1)
        {
            // Starry Night: moon, stars, swirling sky and dark cypress.
            AddPaintingDot(parent, new Vector2(29,43), 15, new Color(1f,.83f,.35f));
            for (int i=0;i<7;i++) AddPaintingDot(parent, new Vector2(-34+(i%4)*22, 18-(i/4)*24), 6, cream);
            for (int i=0;i<4;i++) AddPaintingLine(parent, new Vector2(-30+i*18,5+i*4), new Vector2(22,5), new Color(.35f,.68f,.83f), i*22f);
            AddPaintingShape(parent, new Vector2(-27,-28), new Vector2(15,57), new Color(.04f,.10f,.18f));
            AddPaintingShape(parent, new Vector2(10,-48), new Vector2(95,18), new Color(.08f,.12f,.22f));
        }
        else if (artwork == 2)
        {
            // Sunflowers: vase and recognizable round flower heads.
            AddPaintingShape(parent, new Vector2(0,-37), new Vector2(48,34), new Color(.28f,.42f,.27f));
            AddPaintingShape(parent, new Vector2(0,-18), new Vector2(35,12), new Color(.68f,.48f,.22f));
            Vector2[] flowers = { new Vector2(-25,38), new Vector2(0,48), new Vector2(25,34), new Vector2(-13,10), new Vector2(18,9) };
            foreach (Vector2 f in flowers)
            {
                AddPaintingDot(parent, f, 18, new Color(.96f,.70f,.12f));
                AddPaintingDot(parent, f, 7, new Color(.38f,.20f,.08f));
            }
        }
        else
        {
            // Great Wave: layered blue arcs and a small rising sun.
            AddPaintingDot(parent, new Vector2(30,43), 14, new Color(.95f,.72f,.35f));
            AddPaintingLine(parent, new Vector2(-35,8), new Vector2(76,12), new Color(.17f,.55f,.72f), -10);
            AddPaintingLine(parent, new Vector2(-18,-5), new Vector2(88,10), new Color(.30f,.70f,.82f), 12);
            AddPaintingLine(parent, new Vector2(0,-22), new Vector2(105,12), new Color(.10f,.35f,.57f), -8);
            AddPaintingShape(parent, new Vector2(-22,-45), new Vector2(100,14), new Color(.86f,.76f,.55f));
            for (int i=0;i<6;i++) AddPaintingDot(parent, new Vector2(-38+i*14,12+(i%2)*7), 4, cream);
        }
        MakeText(parent, names[artwork], 8, cream, new Vector2(.5f,0f), new Vector2(0,3), new Vector2(100,15));
    }

    private void AddPaintingShape(Transform parent, Vector2 position, Vector2 size, Color color)
    {
        GameObject shape = new GameObject("PaintingBrushStroke", typeof(RectTransform), typeof(Image));
        shape.transform.SetParent(parent, false);
        RectTransform rect = shape.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f,.5f);
        rect.anchoredPosition = position; rect.sizeDelta = size;
        shape.GetComponent<Image>().color = color;
    }

    private void AddPaintingDot(Transform parent, Vector2 position, float size, Color color)
    {
        MakeText(parent, "●", Mathf.RoundToInt(size), color, new Vector2(.5f,.5f), position,
            new Vector2(size * 1.8f, size * 1.8f));
    }

    private void AddPaintingLine(Transform parent, Vector2 position, Vector2 size, Color color, float angle)
    {
        GameObject line = new GameObject("PaintingLine", typeof(RectTransform), typeof(Image));
        line.transform.SetParent(parent, false);
        RectTransform rect = line.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f,.5f);
        rect.anchoredPosition = position; rect.sizeDelta = size; rect.localRotation = Quaternion.Euler(0,0,angle);
        line.GetComponent<Image>().color = color;
    }

    private void AddGalleryPanel(Vector2 position, Vector2 size, Color color)
    {
        GameObject panelObject = new GameObject("MuseumWallTrim", typeof(RectTransform), typeof(Image));
        panelObject.transform.SetParent(root.transform, false);
        RectTransform rect = panelObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f,.5f);
        rect.anchoredPosition = position; rect.sizeDelta = size;
        panelObject.GetComponent<Image>().color = color;
    }

    private bool AllAuthenticsReachableWithoutFakes()
    {
        bool[] visited = new bool[48];
        Queue<int> queue = new Queue<int>();
        visited[0] = true;
        queue.Enqueue(0);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            int row = current / 8;
            int col = current % 8;

            for (int rowOffset = -1; rowOffset <= 1; rowOffset++)
            for (int colOffset = -1; colOffset <= 1; colOffset++)
            {
                if (rowOffset == 0 && colOffset == 0) continue;
                int nextRow = row + rowOffset;
                int nextCol = col + colOffset;
                if (nextRow < 0 || nextRow >= 6 || nextCol < 0 || nextCol >= 8) continue;

                int next = nextRow * 8 + nextCol;
                if (visited[next] || tileTypes[next] == 2) continue;
                visited[next] = true;
                queue.Enqueue(next);
            }
        }

        for (int i = 0; i < 48; i++)
            if (tileTypes[i] == 1 && !visited[i]) return false;
        return true;
    }

    private void Shuffle(List<int> list)
        {
            for(int i=list.Count-1;i>0;i--){ int j=Random.Range(0,i+1); int t=list[i]; list[i]=list[j]; list[j]=t; }
        }

    private void TryStep(int index)
        {
            if (screen != 2 || isPaused) return;
            if (index < 0 || index >= 48) return;

            int currentCell = playerController.CurrentCell;
            if (!boardController.IsAdjacent(currentCell, index))
            {
                messageText.text = "Нажми на одну из соседних клеток.";
                return;
            }

            MoveTo(index);
        }

    private void MovePlayer(int delta)
    {
        if (delta == 0) return;

        int currentCell = playerController.CurrentCell;
        int next = currentCell + delta;
        if (!boardController.IsValidMove(currentCell, next)) return;

        MoveTo(next);
    }

    private void MoveTo(int next)
        {
            playerController.SetCell(next);
            int type=tileTypes[next];
            if(type==1)
            {
                collected++; tileTypes[next]=0; messageText.text="Подлинный фрагмент найден!";
                if(collected>=target){ Win(); return; }
            }
            else if(type==2)
            {
                mistakes++; tileTypes[next]=0; messageText.text="Это копия! Ошибка " + mistakes + " из 3 — третья завершит игру.";
                if(mistakes>=3){ Lose(); return; }
            }
            else messageText.text="Пустая клетка.";
            UpdateBoard();
        }

    private void UpdateBoard()
    {
        for (int i = 0; i < 48; i++)
        {
            Text label = tileLabels[i];
            Image icon = tileIcons[i];
            if (i == playerController.CurrentCell)
            {
                label.text = "";
                icon.enabled = true;
                icon.sprite = characterGenderIndex == 1 ? RuntimeIconFactory.GirlPlayer : RuntimeIconFactory.Player;
                icon.color = characterColors[characterColorIndex];
            }
            else if (tileTypes[i] == 1)
            {
                label.text = "";
                icon.enabled = true;
                icon.sprite = RuntimeIconFactory.AuthenticPiece;
                icon.color = mint;
            }
            else if (tileTypes[i] == 2)
            {
                label.text = "";
                icon.enabled = true;
                icon.sprite = RuntimeIconFactory.FakePiece;
                icon.color = red;
            }
            else
            {
                icon.enabled = false;
                label.text = "·";
                label.color = Color.white;
            }
        }

        statusText.text = "Собрано: " + collected + "/" + target + "     Ошибки: " + mistakes + "/2";
        infoText.text = "Зелёный фрагмент — подлинник; красный контур — копия";
        UpdateTimerText();
    }

    private void UpdateTimerText()
    {
        if (timerText == null) return;
        int seconds = Mathf.CeilToInt(Mathf.Max(0f, remainingTime));
        timerText.text = "ВРЕМЯ: " + (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        timerText.color = seconds <= 20 ? red : gold;
    }
}
