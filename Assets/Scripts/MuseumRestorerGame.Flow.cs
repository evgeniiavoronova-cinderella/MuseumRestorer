using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public partial class MuseumRestorerGame : MonoBehaviour
{

    private void Win()
        {
            int score = collected*100 - mistakes*25;
            bestScore = SaveService.SaveBestScore(level, score);
            if(level<3) unlocked=Mathf.Max(unlocked,level+1);
            SaveService.SetUnlockedLevel(unlocked);
            screen=4; Clear(); Header("УРОВЕНЬ ПРОЙДЕН!", "Ты восстановил(а) мозаику. Результат: "+score);
            MakeText(root.transform,"Лучший результат уровня: "+bestScore,22,gold,new Vector2(.5f,.5f),new Vector2(0,60),new Vector2(700,45));
            if(level<3) MakeButton(root.transform,"СЛЕДУЮЩИЙ УРОВЕНЬ",new Vector2(.5f,.5f),new Vector2(0,-25),new Vector2(360,60),()=>StartLevel(level+1),mint);
            else MakeButton(root.transform,"ЗАВЕРШИТЬ ИГРУ",new Vector2(.5f,.5f),new Vector2(0,-25),new Vector2(360,60),ShowComplete,mint);
            MakeButton(root.transform,"В МЕНЮ",new Vector2(.5f,.5f),new Vector2(0,-105),new Vector2(250,52),ShowMenu);
        }

    private void Lose()
        {
            screen=5; Clear(); Header("ПОПЫТКА НЕ УДАЛАСЬ", "Три ошибки — копии нельзя принимать за подлинники.");
            MakeText(root.transform,"Собрано фрагментов: "+collected+"/"+target,22,Color.white,new Vector2(.5f,.5f),new Vector2(0,55),new Vector2(700,45));
            MakeButton(root.transform,"ПОПРОБОВАТЬ СНОВА",new Vector2(.5f,.5f),new Vector2(0,-25),new Vector2(360,60),()=>StartLevel(level),mint);
            MakeButton(root.transform,"В МЕНЮ",new Vector2(.5f,.5f),new Vector2(0,-105),new Vector2(250,52),ShowMenu);
        }

    private void ShowComplete()
        {
            screen=6; Clear(); Header("МУЗЕЙ СПАСЁН!", "Все три зала восстановлены. Отличная работа!");
            MakeButton(root.transform,"В ГЛАВНОЕ МЕНЮ",new Vector2(.5f,.5f),new Vector2(0,0),new Vector2(330,60),ShowMenu,mint);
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
