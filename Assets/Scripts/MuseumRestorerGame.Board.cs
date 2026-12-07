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
            collected = 0; mistakes = 0; playerController.SetCell(0);
            BuildBoard();
        }

    private void BuildBoard()
        {
            screen = 2; Clear();
            Header("УРОВЕНЬ " + level, "Подлинные фрагменты: " + target + "   |   Подделки: " + copies + "   |   Допустимо ошибок: 3");
            statusText = MakeText(root.transform, "", 20, Color.white, new Vector2(.5f,1f), new Vector2(0,-160), new Vector2(900,35));
            infoText = MakeText(root.transform, "", 18, gold, new Vector2(.5f,0), new Vector2(0,65), new Vector2(900,35));
            messageText = MakeText(root.transform, "Двигайся по полю и собирай мозаику", 16, Color.white, new Vector2(.5f,0), new Vector2(0,30), new Vector2(900,30));
            tileButtons.Clear(); tileTypes.Clear(); tileLabels = new Text[48];
            List<int> slots = new List<int>(); for(int i=1;i<48;i++) slots.Add(i);
            Shuffle(slots);
            int k=0;
            for(int i=0;i<48;i++) tileTypes.Add(0);
            for(int i=0;i<target;i++) tileTypes[slots[k++]]=1;
            for(int i=0;i<copies;i++) tileTypes[slots[k++]]=2;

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
                label.text = i==0 ? "🧑" : "·";
                label.fontSize = 22;
            }
            UpdateBoard();
            MakeButton(root.transform, "ПАУЗА", new Vector2(1f,0f), new Vector2(-105,52), new Vector2(180,48), () => ShowPause(false));
            MakeButton(root.transform, "МЕНЮ", new Vector2(0f,0f), new Vector2(105,52), new Vector2(180,48), ShowMenu);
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
                mistakes++; tileTypes[next]=0; messageText.text="Это копия! Ошибка " + mistakes + " из 3.";
                if(mistakes>=3){ Lose(); return; }
            }
            else messageText.text="Пустая клетка.";
            UpdateBoard();
        }

    private void UpdateBoard()
        {
            for(int i=0;i<48;i++)
            {
                Text t=tileLabels[i];
                if(i==playerController.CurrentCell){ t.text="●"; t.color=gold; }
                else if(tileTypes[i]==1){ t.text="◇"; t.color=mint; }
                else if(tileTypes[i]==2){ t.text="✕"; t.color=red; }
                else { t.text="·"; t.color=Color.white; }
            }
            statusText.text="Собрано: "+collected+"/"+target+"     Ошибки: "+mistakes+"/3";
            infoText.text="Подлинные фрагменты отмечены ◇, копии — ✕";
        }
}
