using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public partial class MuseumRestorerGame : MonoBehaviour
{
    private Canvas canvas;
        private Font font;
        private GameObject root;
        private Text statusText;
        private Text infoText;
        private Text messageText;
        private Slider volumeSlider;

        private int screen = 0; 
        private int level = 1;
        private int collected = 0;
        private int mistakes = 0;
        private int target = 5;
        private int copies = 2;
        private int unlocked = 1;
        private int bestScore = 0;
        private bool isPaused = false;
        private bool focusPause = false;
        private float volume = 0.8f;

        private readonly List<Button> tileButtons = new List<Button>();
        private readonly List<int> tileTypes = new List<int>(); 
        private PlayerController playerController;
        private BoardController boardController;
        private Text playerText;
        private Text[] tileLabels;

        private Color bg = VisualTheme.Background;
        private Color panel = VisualTheme.Panel;
        private Color gold = VisualTheme.Gold;
        private Color mint = VisualTheme.Authentic;
        private Color red = VisualTheme.Fake;

    private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            unlocked = SaveService.GetUnlockedLevel();
            volume = SaveService.GetVolume();
            AudioListener.volume = volume;
            boardController = gameObject.GetComponent<BoardController>();
            if (boardController == null)
                boardController = gameObject.AddComponent<BoardController>();

            GameObject playerObject = new GameObject("Player");
            playerObject.transform.SetParent(transform, false);
            playerController = playerObject.AddComponent<PlayerController>();

            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            CreateCanvas();
            if (SaveService.HasSeenTutorial())
                ShowMenu();
            else
                ShowTutorial(false);
        }

    private void Update()
        {
            if (screen != 2 || isPaused) return;

        
        
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
                MovePlayer(-1);
            else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
                MovePlayer(1);
            else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
                MovePlayer(-8);
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
                MovePlayer(8);

            if (Input.GetKeyDown(KeyCode.Escape)) ShowPause(false);
        }

    private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus && screen == 2 && !isPaused)
            {
                focusPause = true;
                ShowPause(true);
            }
        }
}
