using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Match3
{
    public class Hud : MonoBehaviour
    {
        public Level level;
        public GameOver gameOver;

        public Text remainingText;
        public Text remainingSubText;

        private int _starIndex = 0;

        private void Start ()
        {
            
        }


        public void SetRemaining(int remaining) => remainingText.text = remaining.ToString();

        public void SetRemaining(string remaining) => remainingText.text = remaining;

        public void SetLevelType(LevelType type)
        {
            switch (type)
            {
                case LevelType.Moves:
                    remainingSubText.text = "moves remaining";
                    break;
                case LevelType.Obstacle:
                    remainingSubText.text = "moves remaining";
                    break;
                case LevelType.Timer:
                    remainingSubText.text = "time remaining";
                    break;
            }
        }

        //public void OnGameWin(int score)
        //{
        //    gameOver.ShowWin(score, _starIndex);
        //    if (_starIndex > PlayerPrefs.GetInt(SceneManager.GetActiveScene().name, 0))
        //    {
        //        PlayerPrefs.SetInt(SceneManager.GetActiveScene().name, _starIndex);
        //    }
        //}

       // public void OnGameLose() => gameOver.ShowLose();

        public void OnGameDone() => gameOver.ShowEnd();
    }
}
