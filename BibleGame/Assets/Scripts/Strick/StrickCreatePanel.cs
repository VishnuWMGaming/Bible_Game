using BibleGame;
using BibleGame.API;
using BibleGame.Data;
using DebugUtils;
using DG.Tweening;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using static BibleGame.API.GetBiblesAPI;

public class StrickCreatePanel : MonoBehaviour
{
    [SerializeField] GameObject panel;

    [Header("DropDowns:")]
    [SerializeField] UIScrollDown mBibleDrop;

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


                    mBibleDrop.Initialize(bibles, 0);
                    mBibleDrop.RemoveAllListeners();

                    mBibleDrop.OnSelected += (index, biblename) =>
                    {
                        DevDebug.Log($"Selected Bible: {biblename}", DebugColor.Orange);
                    };


                }, bibleDataTwo.bible_id);

            }, bibleDataOne.bible_id);

            //UserData.currentAge = group;
            //Actions.ChangePanelActions(CanvasType.bible);
        });

        #endregion
    }

}
