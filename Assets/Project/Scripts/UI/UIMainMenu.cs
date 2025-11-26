using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIMainMenu : MonoBehaviour
{
    [SerializeField] private Button playBtn;
    void Awake()
    {
        playBtn.onClick.AddListener(Play);
    }
    private void Play()
    {
        SceneManager.LoadScene(SceneType.LoadingScene.ToString());
    }
}
