using BibleGame;
using BibleGame.API;
using DebugUtils;
using DG.Tweening;
using PolyAndCode.UI;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using static BibleGame.API.LeaderBoardAPI;

public class LeaderboardPanel : MonoBehaviour, IRecyclableScrollRectDataSource,ITopLeader,ILeaderboardItem,IUserItem
{
    [Header("UI Settings:")]
    [SerializeField] UIButton backButton;

    [SerializeField] AutoScrollUI scrollUI;

    [SerializeField] List<LeaderboardData> leaderboardDataList = new List<LeaderboardData>();

    [SerializeField] GameObject mLeaderPanel;
    [SerializeField] LeaderboardItem mUserObj;

    [Header("ImageLoader:")]
    [SerializeField] ImageDownloader imageDownloader;

    [Header("Leaders")]
    [SerializeField] TopLeader firstLeader;
    [SerializeField] TopLeader secondLeader;
    [SerializeField] TopLeader thirdLeader;

    [SerializeField] UserItem mUserItem;

    [Header("UserInfo")]
    [SerializeField] UserInfoPanel infoPanel;




    private SynchronizationContext unitySyncContext;


    private void Awake()
    {
        unitySyncContext = SynchronizationContext.Current;
    }

    private void OnEnable()
    {
        // Back button → Go to Home
        backButton?.mClickAction.AddListener(() =>
        {
            AudioManager.Instance.PlayButton();
            Actions.ChangePanelActions(CanvasType.home);
        });

        leaderboardDataList.Clear();

        mLeaderPanel.transform.DOKill();
        mLeaderPanel.transform.localScale = Vector3.one * 0.65f;
        mLeaderPanel.gameObject.SetActive(true);

        mLeaderPanel.transform.DOScale(Vector3.one, 0.5f)
           .SetEase(Ease.OutBack, 1.5f)
           .SetUpdate(true);

        PopUp.Instance.EnableLoad(true);
        LeaderBoardAPI.GetData(async (success, res) =>
        {
       
            if (!success)
            {
                PopUp.Instance.EnableLoad(false);
                PopUp.Instance.ShowMessage("Error in fetching in leaderboard");
                return;
            }

            if (res.ResponseData.Count <= 0)
            {
                PopUp.Instance.EnableLoad(false);
                PopUp.Instance.ShowMessage("No users found in the ranks");
                return;
            }

            Sprite firstsprite = res.ResponseData[0].profile_pic == "0" ? null : await DownloadSpriteAsync($"{ServiceURL.imageURL}{res.ResponseData[0].profile_pic}");
            firstLeader.Init(res.ResponseData[0].user_id, res.ResponseData[0].user_name, res.ResponseData[0].score, firstsprite, this);

            Sprite secondsprite = res.ResponseData[1].profile_pic == "0" ? null : await DownloadSpriteAsync($"{ServiceURL.imageURL}{res.ResponseData[1].profile_pic}");
            secondLeader.Init(res.ResponseData[1].user_id, res.ResponseData[1].user_name, res.ResponseData[1].score, secondsprite, this);

            Sprite thirdsprite = res.ResponseData[2].profile_pic == "0" ? null : await DownloadSpriteAsync($"{ServiceURL.imageURL}{res.ResponseData[2].profile_pic}");
            thirdLeader.Init(res.ResponseData[2].user_id, res.ResponseData[2].user_name, res.ResponseData[2].score, thirdsprite, this);


            ////-------------------------------------------LeaderBoard List Response From Backend--------------------------//
            //for (int i = 0; i < res.ResponseData.Count; i++)
            //{
            //    Debug.LogWarning($"Index: {i}, Rank: {res.ResponseData[i].rank}, Name: {res.ResponseData[i].user_name}"); 
            //}

            PopUp.Instance.EnableLoad(false);

            //scrollUI.ClearData();

            ////-----------------------------------------------------------------------------------------------------------//
            for (int i = 3; i < res.ResponseData.Count; i++)
            {
                //Sprite sprite = res.ResponseData[i].profile_pic == "0" ? null : await DownloadSpriteAsync($"{ServiceURL.imageURL}{res.ResponseData[i].profile_pic}");'

                string mSpriteUrl = res.ResponseData[i].profile_pic == "0" ? "0" : $"{ServiceURL.imageURL}{res.ResponseData[i].profile_pic}";

                LeaderboardData data = new LeaderboardData(res.ResponseData[i].user_id, res.ResponseData[i].user_name, res.ResponseData[i].rank, mSpriteUrl);
                leaderboardDataList.Add(data);

                LeaderboardItem item = scrollUI.AddData(scrollUI.Content, mUserObj);
                item.Initialize(data.id, data.name, data.rank, data.pic, this);
            }


            //DevDebug.Log($"UserName :{GetProfileAPI.profilData.name}", DebugColor.Brown);

            //string profileName = GetProfileAPI.profilData?.name;


            //string mSpriteUrlUser = GetProfileAPI.profilData?.profile_pic == "0" ? null : $"{ServiceURL.imageURL}{GetProfileAPI.profilData?.profile_pic}";

            //RankUser user = res.ResponseData.Find(x =>
            //                                      x != null &&
            //                                      !string.IsNullOrEmpty(x.user_name) &&
            //                                      x.user_name.IndexOf(profileName, StringComparison.OrdinalIgnoreCase) >= 0
            //                                     );

            //if (user == null)
            //{
            //    mUserItem.Initialize(GetProfileAPI.profilData.user_id, GetProfileAPI.profilData.name,-1, mSpriteUrlUser,this);

            //    PopUp.Instance.EnableLoad(false);
            //    Invoke("Initialize", 0.3f);

            //    return;
            //}

            //DevDebug.Log($"User is present in the leaderboard  : {user.user_id}", DebugColor.Coral);
            //mUserItem.Initialize(user.user_id, user.user_name, user.rank, mSpriteUrlUser,this);

            PopUp.Instance.EnableLoad(false);
            Invoke("Initialize", 0.3f);
        });
    }


    private void OnDisable()
    {
        backButton?.mClickAction.RemoveAllListeners();
        mLeaderPanel.gameObject.SetActive(false);
    }

    private void Start()
    {
     
    }

    private void Initialize()
    {

    }

    public void ShowInfo(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return;

        infoPanel.gameObject.SetActive(true);
        infoPanel.Init(id);
    }

    #region SCROLL
    public int GetStartingIndex()
    {
        return 0;  //30
    }

    public int GetItemCount()
    {
        return leaderboardDataList.Count;
    }

    public void SetCell(ICell cell, int index)
    {
        LeaderboardItem leaderboardItem = cell as LeaderboardItem;

        string id = leaderboardDataList[index].id;
        string name = leaderboardDataList[index].name;
        int rank = leaderboardDataList[index].rank;

        leaderboardItem.Initialize(id, name, rank, leaderboardDataList[index].pic,this);
    }
    
    public void PageChanged(int index)
    {

    }

    #endregion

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

[Serializable]
public class LeaderboardData
{
    public string id;
    public string name;
    public int rank;
    public string pic;

    public LeaderboardData(string id, string name, int rank,string pic)
    {
        this.id = id;
        this.name = name;
        this.rank = rank;
        this.pic = pic;
    }
}