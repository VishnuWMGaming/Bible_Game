using BibleGame;
using BibleGame.API;
using BibleGame.Data;
using BibleGame.Utility;
using DebugUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.Windows;
public class HomePanel : MonoBehaviour
{
    [Header("UI Settings:")]
    [SerializeField] TMP_Text userName;
    [SerializeField] TMP_Text churchName;

    [SerializeField] Button settingBtn;
    [SerializeField] Button playBtn;
    [SerializeField] Button leaderBoardBtn;
    [SerializeField] Button explorerBtn;
    [SerializeField] Button LoginBtn;
    [SerializeField] Button SignUpBtn;
    [SerializeField] Button closeButton;

    [Space]
    [SerializeField] PostImage iPic;

    [Header("ImageDownloader")]
    [SerializeField] ImageDownloader imageDownloader;

    [SerializeField] profileTab profileTab;
    [SerializeField] UISlideAnimation mGameTab;
    [SerializeField] StrickTubPanel strickTub;
    [SerializeField] UISlideAnimation mBibleTab;


    int userStreaks;
    int levelsEarned;
    int coinsEarned;


    /// <summary>
    /// Action implemented on enable
    /// </summary>
    private void OnEnable()
    {
        AppData.isGuestLogin = false;

        settingBtn?.onClick.AddListener(() => { AudioManager.Instance.PlayButton(); Actions.ChangePanelActions(CanvasType.setPanel); });

        //playBtn.interactable = false;

        AudioManager.Instance.PlayBG(AudioType.Bg);

        string token = PlayerPrefs.GetString("AuthorizationToken");
        if (string.IsNullOrEmpty(token))
        {
            userName.text = "Guest";
            churchName.text = "";

            PopUp.Instance.ShowChoice("Welcome to <b>iTreasure!</b> \n How would you like to continue?",
                                      "Login",
                                      "Continue as Guest",
                                      () =>
                                      {
                                          AudioManager.Instance.PlayButton();
                                          PopUp.Instance.redirecting_Panel.SetActive(false);
                                          Actions.ChangePanelActions(CanvasType.login);
                                      },
                                      () =>
                                      {
                                          AudioManager.Instance.PlayButton();
                                          PopUp.Instance.EnableLoad(true);

                                          LoginAPI.GuestLogin((success, res) =>
                                          {
                                              if (!success)
                                              {
                                                  PopUp.Instance.EnableLoad(false);
                                                  DevDebug.Log("Guest login failed", DebugColor.Red);
                                                  return;
                                              }

                                              AppData.guestToken = res.ResponseData.token;
                                              AppData.isGuestLogin = true;

                                              PopUp.Instance.EnableLoad(false);

                                              Actions.VersionCheck();

                                              DevDebug.Log("Guest login successful", DebugColor.Green);
                                          });
                                      }
                                     );


          
        }

        //  Leaderboard button listener
        leaderBoardBtn?.onClick.AddListener(() =>
        {
            IsUserLogedIn();
        });

        explorerBtn?.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayButton();
            Actions.ChangePanelActions(CanvasType.BibleExplorer);
        });

        LoginBtn?.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayButton();
            PopUp.Instance.redirecting_Panel.SetActive(false);
            Actions.ChangePanelActions(CanvasType.login);
        });

        SignUpBtn?.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayButton();
            PopUp.Instance.redirecting_Panel.SetActive(false);
            Actions.ChangePanelActions(CanvasType.signup);
        });

        closeButton?.onClick.AddListener(() =>
        {
            PopUp.Instance.redirecting_Panel.SetActive(false);
        });

        DevDebug.Log($"Token: {PlayerPrefs.GetString("AuthorizationToken")}",DebugColor.Indigo);
        playBtn.onClick.AddListener(OnPlayerButtonClicked); 
        
        if (PlayerPrefs.HasKey("AuthorizationToken"))
        {
            PopUp.Instance.EnableLoad(true);
            Initialise();
        }
       
    }

    private void IsUserLogedIn() // for LeaderBoard
    {
        string token = PlayerPrefs.GetString("AuthorizationToken");
        if (string.IsNullOrEmpty(token))
        {
            DevDebug.Log("You need to login First",DebugColor.Red);
            PopUp.Instance.redirecting_Panel.SetActive(true);

        

            return;
        }
        else
        {
            AudioManager.Instance.PlayButton();
            Actions.ChangePanelActions(CanvasType.leaderboard);
        }
    }

    private void OnPlayerButtonClicked()
    {
        string token = PlayerPrefs.GetString("AuthorizationToken");
        if (string.IsNullOrEmpty(token))
        {
            DevDebug.Log("You need to Login first", DebugColor.Red);
            //PopUp.Instance.redirecting_Panel.SetActive(true);


            Actions.ChangePanelActions(CanvasType.chapter);

            return;
        }
    }
    async void Initialise()
    {
        GetProfileAPI.GetProfile(async (success,res) =>
        {
            PopUp.Instance.EnableLoad(false);

            if (!success)
            {
                Debug.LogError("Unable to fetch the profile");
                PopUp.Instance.ShowMessage("Unable to fetch the profile ");
                return;
            }

            Actions.VersionCheck();

            string userName = res.ResponseData.name;
            string churchName = $"Church: {res.ResponseData.church}";

            int userStreaks = 0;
            int levelsEarned = 0;
            int coinsEarned = 0;

            Sprite pic = res.ResponseData.profile_pic == "0" ? null : await DownloadSpriteAsync($"{ServiceURL.imageURL}{res.ResponseData.profile_pic}");

            if (pic != null)
                iPic.SetRightSize(pic, true);


            UserInfoAPI.Get(async (success, res) =>
            {
                if (!success)
                {
                    Debug.LogError("Unable to fetch the user info");
                    return;
                }

                DevDebug.Log($"GameStreaks: {res.ResponseData.total_game_streak} Coins:{res.ResponseData.total_coins_earned}Levels:{res.ResponseData.levels_finished}</color>", DebugColor.Blue);

                userStreaks = res.ResponseData.total_game_streak;
                levelsEarned = res.ResponseData.levels_finished;
                coinsEarned = res.ResponseData.total_coins_earned;

            }, res.ResponseData.user_id);

            AppData.loginData = new LoginData(AppData.loginData.Email, AppData.loginData.Password, AppData.loginData.Name, res.ResponseData.church, pic);



            #region Fetching streak details


            PopUp.Instance.EnableLoad(true);
            DevDebug.Log("Fetching the streak details", DebugColor.Silver);

            StreakAPI.Get((success, res) =>
            {
                PopUp.Instance.EnableLoad(false);
                DevDebug.Log("Streak details fetched", DebugColor.Green);

                // playBtn.interactable = true;

                if (!success)
                {
                    Debug.LogError("Error in getting the streaks");
                    playBtn?.onClick.AddListener(() => Actions.ChangePanelActions(CanvasType.ageSelect));

                    return;
                }

                playBtn?.onClick.AddListener(() =>
                {
                    AudioManager.Instance.PlayButton();

                    if (res.ResponseData == null || res.ResponseData.Count <= 0)
                        Actions.ChangePanelActions(CanvasType.ageSelect);
                    else
                        Actions.ChangePanelActions(CanvasType.selectStreak);
                });

                strickTub.Init(StreakAPI.streakDatas.Count <= 0);

                profileTab.Init(userName,
                           churchName,
                           userStreaks,
                           levelsEarned,
                           coinsEarned);

                mGameTab.Show();
                mBibleTab.Show();

            });


           
            #endregion
        });
    }


  
    /// <summary>
    /// Action implemented on disable
    /// </summary>
    private void OnDisable()
    {
        settingBtn?.onClick.RemoveAllListeners();
        playBtn?.onClick.RemoveAllListeners();
        leaderBoardBtn.onClick.RemoveAllListeners();

        explorerBtn?.onClick.RemoveAllListeners();
        LoginBtn?.onClick.RemoveAllListeners();
        SignUpBtn?.onClick.RemoveAllListeners();
        closeButton.onClick.RemoveAllListeners();
    }

    private void Start()
    {
       
    }


    public async Task<Sprite> DownloadSpriteAsync(string url)
    {
        var tcs = new TaskCompletionSource<Sprite>();

        Debug.Log($"<color=cyan>Image URL: {url}</color>");

        imageDownloader.DownloadImage(url, (tex) =>
        {
            if (tex != null)
            {
                Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
                tcs.SetResult(sprite);
            }
            else
            {
                tcs.SetResult(null);
            }
        });

        return await tcs.Task;
    }
}