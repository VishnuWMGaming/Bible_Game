using BibleGame.API;
using DebugUtils;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class StrickTubPanel : MonoBehaviour, IStrick
{
    [SerializeField] UISlideAnimation iSlideAnimation;

    [Space]
    [SerializeField] GameObject mContinueGame;
    [SerializeField] GameObject mNewGame;

    [SerializeField] Strick strick;

    public void GetStreak(int index)
    {

    }

    public void Init(bool isNewUser)
    {
        iSlideAnimation.Show();

        if (isNewUser)
        {
            mContinueGame.SetActive(false);
            mNewGame.SetActive(true);

            return;
        }

        var data = StreakAPI.streakDatas[StreakAPI.streakDatas.Count - 1];

        GetBiblesAPI.GetDetail((success, res) =>
        {
            string bibleCode = res.ResponseData.data.nameLocal switch
            {
                "King James Version" => "KJV",
                "The Holy Bible, American Standard Version" => "ASV",
                _ => "NIL"
            };

            string age = data.age switch
            {
                "1" => "kindergarden",
                "2" => "Elementary",
                "3" => "Teenagers",
                _ => "Adult"
            };

            string title =
                $"<b>{bibleCode},{data.book_id}</b>\n" +
                $"<size=15>{age}\n{data.testament} Testamant</size>";

            float percentage = data.percentage;
            DevDebug.Log($"Resume \nTitle:{title} \nPercentage:{percentage} ", DebugColor.Orange);

            strick.Init(title, StreakAPI.streakDatas.Count-1, percentage, this);

        }, data.bible_id);

        mContinueGame.SetActive(true);
        mNewGame.SetActive(false);
    }
}
