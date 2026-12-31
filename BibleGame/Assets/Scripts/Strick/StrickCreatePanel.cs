using BibleGame;
using BibleGame.API;
using BibleGame.Data;
using BibleGame.UI;
using DebugUtils;
using DG.Tweening;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using static BibleGame.API.GetBiblesAPI;

public class StrickCreatePanel : MonoBehaviour
{
    [SerializeField] GameObject panel;

    [Header("DropDowns:")]
    [SerializeField] UIScrollDown mBibleDrop;
    [SerializeField] UIScrollDown mBookDrop;
    [SerializeField] UIScrollDown mChapterDrop;

    [Space]
    [SerializeField] UIButton oldTestBtn;
    [SerializeField] UIButton newTestBtn;

    [Space]
    [SerializeField] TMP_Text infoText;

    private void Awake()
    {
        
    }


    private void OnEnable()
    {
        Init();
    }

    private void OnDisable()
    {
         
    }

    void Init()
    {
        panel.transform.DOKill();
        panel.transform.localScale = Vector3.one * 0.65f;
        panel.gameObject.SetActive(true);

        panel.transform.DOScale(Vector3.one, 0.5f)
           .SetEase(Ease.OutBack, 1.5f)
           .SetUpdate(true);

        #region BIBLE

        GetBiblesAPI.Get((success, res) =>
        {
            PopUp.Instance.EnableLoad(false);

            if (!success)
            {
                Debug.Log("Erorr in get bible");
                return;
            }

            BibleData bibleDataOne = GetBiblesAPI.mBibleDatas[0];

            PopUp.Instance.EnableLoad(true);
            GetBiblesAPI.GetDetail((success, res) =>
            {
                if (!success)
                {
                    PopUp.Instance.EnableLoad(false);
                    Debug.LogError("Error in getting bible details");
                    return;
                }

                BibleData bibleDataTwo = GetBiblesAPI.mBibleDatas[1];

                PopUp.Instance.EnableLoad(true);
                GetBiblesAPI.GetDetail((success, res) =>
                {
                    PopUp.Instance.EnableLoad(false);

                    if (!success)
                    {
                        PopUp.Instance.EnableLoad(false);
                        Debug.LogError("Error in getting bible details");
                        return;
                    }

                    // mBibleTwo.Intialise(bibleDataTwo.bible_id, bibleDataTwo.name, this);
                    DevDebug.Log($"Bibles are loaded", DebugColor.Green);

                    List<string> bibles = new List<string>()
                {
                    bibleDataOne.name,
                    bibleDataTwo.name,
                };

                    UserData.bibleName = bibleDataOne.name;
                    UserData.bibleId = bibleDataOne.bible_id;
                    UserData.bibletype = "KJV";

                    DevDebug.Log($"Selected Bible: {bibleDataOne.name}", DebugColor.Orange);

                    TestamentInit();
                    BookInit();

                    mBibleDrop.Initialize(bibles, 0);
                    mBibleDrop.RemoveAllListeners();

                    mBibleDrop.OnSelected += (index, biblename) =>
                    {
                        DevDebug.Log($"Selected Bible: {biblename}", DebugColor.Orange);

                        UserData.bibleName = biblename;
                        UserData.bibleId = bibleDataOne.name == biblename ? bibleDataOne.bible_id : bibleDataTwo.bible_id;
                        UserData.bibletype = bibleDataOne.name == biblename ? "KJV" : "ASV";

                        TestamentInit();
                        BookInit();
                    };


                }, bibleDataTwo.bible_id);

            }, bibleDataOne.bible_id);

            //UserData.currentAge = group;
            //Actions.ChangePanelActions(CanvasType.bible);
        });

        #endregion
    }

    /// <summary>
    /// Create the testament
    /// </summary>
    void TestamentInit()
    {
        oldTestBtn.GetButton.interactable = true;
        newTestBtn.GetButton.interactable = true;

        UserData.testament = Testament.Old;
        newTestBtn.UnSelectAction();
        oldTestBtn.SelectAction();

        DevDebug.Log($"Selected Testament: {UserData.testament}", DebugColor.Magenta);

        oldTestBtn.mClickAction.RemoveAllListeners();
        oldTestBtn.mClickAction.AddListener(() =>
        {
            UserData.testament = Testament.Old;
            newTestBtn.UnSelectAction();

            DevDebug.Log($"Selected Testament: {UserData.testament}", DebugColor.Magenta);

            BookInit();
        });

        newTestBtn.mClickAction.RemoveAllListeners();
        newTestBtn.mClickAction.AddListener(() =>
        {
            UserData.testament = Testament.New;
            oldTestBtn.UnSelectAction();

            DevDebug.Log($"Selected Testament: {UserData.testament}", DebugColor.Magenta);

            BookInit();
        });
    }

    /// <summary>
    /// Create the testamant
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    void BookInit()
    {
        PopUp.Instance.EnableLoad(true);
        GetBiblesAPI.GetBookList((success, res) =>
        {
            PopUp.Instance.EnableLoad(false);
            if (!success)
            {
                Debug.LogError("Error in book list !!");
                return;
            }

            Debug.Log($"<color=grey> book list count : {res.ResponseData.Count} </color>");

            AppData.bookDatas = UserData.testament switch
            {
                Testament.Old => res.ResponseData.GetRange(0, 39),
                Testament.New => res.ResponseData.GetRange(39, 27),
                _ => throw new NotImplementedException()
            };

            if (AppData.bookDatas == null)
            {
                Debug.LogError("Unable to fetch book data");
                return;
            }

            List<string> books = new List<string>();


            foreach (var book in AppData.bookDatas)
            {
                books.Add($"{book.name}");
            }

            mBookDrop.Initialize(books, 0);
            mBookDrop.RemoveAllListeners();

            UserData.bookName = AppData.bookDatas[0].name;
            UserData.bookId = AppData.bookDatas[0].id;

            DevDebug.Log($"Selected Book: {UserData.bookName}", DebugColor.Pink);
            ChapterInit();

            mBookDrop.OnSelected += (index, bookname) =>
            {
                UserData.bookName = bookname;
                UserData.bookId = AppData.bookDatas.Where(x => x.name == bookname).FirstOrDefault().id;

                DevDebug.Log($"Selected Book: {bookname} ::{UserData.bookId}", DebugColor.Pink);
                ChapterInit();
            };

        }, UserData.bibleId);
    }

    /// <summary>
    /// Select the chapter
    /// </summary>
    void ChapterInit()
    {
        PopUp.Instance.EnableLoad(true);
        ChapterAPI.Get((success, res) =>
        {
            PopUp.Instance.EnableLoad(false);

            if (!success)
            {
                Debug.LogError("Error in getting the chapters");
                return;
            }

            GameData.mChapterDatas = res.ResponseData.data;

            DevDebug.Log($"Chapters are loaded: {GameData.mChapterDatas.Count}", DebugColor.Green);

            List<string> chapters = new List<string>();

            foreach (var chapter in GameData.mChapterDatas)
            {
                chapters.Add($"Chapter {chapter.number}");
            }

            mChapterDrop.RemoveAllListeners();
            mChapterDrop.Initialize(chapters, 0);

            UserData.chapterId = GameData.mChapterDatas[0].id;
            DevDebug.Log($"Selected Chapter: {chapters[0]}", DebugColor.Salmon);
            InfoAction();

            mChapterDrop.OnSelected += (index, chaptername) =>
            {
                UserData.chapterId = GameData.mChapterDatas[index].id;
                DevDebug.Log($"Selected Chapter => {chaptername}", DebugColor.Salmon);

                InfoAction();
            };

        }, UserData.bibleId, UserData.bookId);
    }


    void InfoAction()
    {
        string number= $"{GameData.mChapterDatas.Where(x => x.id == UserData.chapterId).Select(c => c.number).FirstOrDefault()}";
        infoText.text = $"<size=18>READY TO EXPLORE</size> \n <size=12>{UserData.bibletype} {UserData.bookName} : {number}</size>";
    }

    /// <summary>
    /// Create the strick
    /// </summary>
    void CreateStrick()
    {
        int ageVal = UserData.currentAge switch
        {
            AgeGroup.kindergarden => 1,
            AgeGroup.elementary => 2,
            AgeGroup.teenagers => 3,
            AgeGroup.adult => 4,
            _ => 4
        };

        string testamentVal = UserData.testament switch
        {
            Testament.New => "New",
            Testament.Old => "Old",
            _ => "Old"
        };

        StreakRequest request = new StreakRequest()
        {
            bible_id = UserData.bibleId,
            book_id = UserData.bookId,
            age = ageVal.ToString(),
            testament = testamentVal,
        };

        PopUp.Instance.EnableLoad(true);
        StreakAPI.Create((success, res) =>
        {
            PopUp.Instance.EnableLoad(false);

            if (!success)
            {
                Debug.LogError("Error in creating the streak");
                return;
            }

            if (res.ResponseMessage == "Already streak created.")
            {
                PopUp.Instance.ShowMessage("You have already started reading this book.");
                return;
            }

            Debug.Log($"<color=green> Streak has been created: {res.ResponseData._id}</color>");

            UserData.gameid = res.ResponseData._id;
            // Actions.ChangePanelActions(CanvasType.chapter);

        }, request);
    }

}
