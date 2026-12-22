using BibleGame.API;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;


public class profileTab : MonoBehaviour
{
    [SerializeField] TMP_Text mName;
    [SerializeField] TMP_Text mChurchName;

    [Space]
    [SerializeField] TMP_Text mStreaks;
    [SerializeField] TMP_Text mScore;
    [SerializeField] TMP_Text mCoins;


    [Space]
    [SerializeField] PostImage iPic;

    [Space]
    [SerializeField] UISlideAnimation slideAnimation;

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        
    }

    public void Init(string name,
                     string churchName,
                     int streaks,
                     int score,
                     int coins,
                     Sprite pic)
                    
    {
        mName.text = name;
        mChurchName.text = churchName;
        mStreaks.text = streaks.ToString();
        mCoins.text = coins.ToString();
        mScore.text = score.ToString();

        if(pic != null)
        iPic.SetRightSize(pic, true);

        slideAnimation.Show();
    }

}
