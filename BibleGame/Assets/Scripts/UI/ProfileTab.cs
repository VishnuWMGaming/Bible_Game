using UnityEngine;
using DG.Tweening;
using TMPro;
using BibleGame.API;


public class profileTab : MonoBehaviour
{
    [SerializeField] TMP_Text mName;
    [SerializeField] TMP_Text mChurchName;

    [Space]
    [SerializeField] TMP_Text mStreaks;
    [SerializeField] TMP_Text mScore;
    [SerializeField] TMP_Text mCoins;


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
                     int coins)
                    
    {
        mName.text = name;
        mChurchName.text = churchName;
        mStreaks.text = streaks.ToString();
        mCoins.text = coins.ToString();
        mScore.text = score.ToString();

        slideAnimation.Show();
    }

}
