
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ShoryoumaTaxi
{
    public partial class IllegalTaxi
    {
        [Header("Canvas UI")]
        [SerializeField] bool useCanvasHUD = false;

        [Header("画面 Panel")]
        [SerializeField] GameObject titlePanel;
        [SerializeField] GameObject stageSelectPanel;
        [SerializeField] GameObject gamePanel;
        [SerializeField] GameObject pausePanel;
        [SerializeField] GameObject resultPanel;
        [SerializeField] GameObject tutorialPanel;
        [SerializeField] GameObject bannerPanel;
        [SerializeField] GameObject bossPanel;
        [SerializeField] GameObject creditPanel;
        [SerializeField] GameObject nameChangePanel;

        [SerializeField] GameObject farePanel; //1222

        [Header("ゲーム中の Text")]
        [SerializeField] TMP_Text stageNameText;
        [SerializeField] TMP_Text fareText;
        [SerializeField] TMP_Text waterText;
        [SerializeField] TMP_Text objectiveText;
        [SerializeField] TMP_Text riderText;
        [SerializeField] TMP_Text distanceText;
        [SerializeField] TMP_Text bossHpText;

        [Header("ゲーム中の Gauge（Image Type = Filled）")]
        [SerializeField] Image fareFill;
        [SerializeField] Image waterFill;
        [SerializeField] Image bossHpFill;

        [Header("研修・バナー Text")]
        [SerializeField] TMP_Text tutorialHeaderText;
        [SerializeField] TMP_Text tutorialBodyText;
        [SerializeField] TMP_Text bannerMainText;
        [SerializeField] TMP_Text bannerSubText;

        [Header("タイトル・リザルト Text")]
        [SerializeField] TMP_Text resultStageText;
        [SerializeField] TMP_Text resultTitleText;
        [SerializeField] TMP_Text resultBodyText;
        [SerializeField] TMP_Text resultStatsText;

        [Header("タイトル画面のステージ選択ボタン")]
        [SerializeField] Button[] stageButtons = new Button[4];

        [Header("画面遷移ボタン")]
        [SerializeField] Button startButton;              
        [SerializeField] Button stageSelectBackButton;
        [SerializeField] Button companyNameButton;
        [SerializeField] Button nameChangeBackButton;
        [SerializeField] Button creditButton;
        [SerializeField] Button creditBackButton;    
        [SerializeField] Button resumeButton;
        [SerializeField] Button pauseRetryButton;
        [SerializeField] Button pauseToTitleButton;
        [SerializeField] Button nextStageButton;
        [SerializeField] Button retryButton;
        [SerializeField] Button resultToTitleButton;

        // ---- v43 で増えたもの（どれも空でよい。入れたものだけ使われる） ----
        [Header("v43：制限時間・星・社名（空でもよい）")]
        [SerializeField] Text timerText;              // 夜明けまで 2:30
        [SerializeField] TMP_Text titleCompanyText;       // ○○タクシー 地獄営業所
        [SerializeField] Text[] stageStarTexts = new Text[4];   // タイトルの各ステージの ★★☆ ベスト
        [SerializeField] Text resultStarsText;        // リザルトの ★★☆ ベスト更新！
        [SerializeField] Image bossHpTrailFill;       // 決戦：減った分が白く残るバー（bossHpFill の後ろに置く）
        [SerializeField] Image flashImage;            // 画面全体の白い閃光（全画面の白い Image、Raycast Target はオフ）
        // [SerializeField] GameObject namePanel;        // 社名を決める画面（空なら IMGUI で出す）
        [SerializeField] InputField nameInput;
        [SerializeField] Button nameOkButton, nameCancelButton;
        [SerializeField] Button titleRenameButton, pauseRenameButton, pauseRetryButton_add1207, charmRetryButton;

        [Header("社名変更欄")]
        [SerializeField] TMP_InputField companyNameInput;

        [Header("現在地メーター")]
        [SerializeField] RectTransform locationTrack;
        [SerializeField] RectTransform locationMarker;

        bool CanvasHUDActive => useCanvasHUD && titlePanel != null;

        bool canvasButtonsBound;
        bool isStageSelect;
        bool isCredit;
        // Mode nameBack;


        void OnEnable()
        {
            Debug.Log("[IllegalTaxi] OnEnable実行");

            if (canvasButtonsBound)
            {
                Debug.Log("[IllegalTaxi] ボタン登録済み");
                return;
            }

            canvasButtonsBound = true;

            Debug.Log("[IllegalTaxi] ボタン登録開始");

            // ステージ選択ボタン
            if (stageButtons != null)
            {
                for (int i = 0; i < stageButtons.Length; i++)
                {
                    int stageNo = i + 1;

                    if (stageButtons[i] == null) continue;

                    // stageButtons[i].onClick.RemoveAllListeners();1207
                    stageButtons[i].onClick.AddListener(
                        () => BeginStage(stageNo)
                    );
                }
            }

            // タイトル画面
            // Bind(startButton, OpenStageSelect);
            // Bind(stageSelectBackButton, BackToTitle);
            // Bind(companyNameButton, OpenNameMenu);
            // Bind(nameChangeBackButton, CancelCompanyName);
            // Bind(creditButton, OpenCredit);
            // Bind(creditBackButton, BackToTitle);
            

            // ゲーム・ポーズ・リザルト画面
            Bind(resumeButton, Resume);
            Bind(pauseRetryButton, Retry);
            Bind(pauseToTitleButton, ToTitle);
            Bind(nextStageButton, () => StartStage(st.no + 1));
            Bind(retryButton, Retry);
            Bind(resultToTitleButton, ToTitle);

            // V43追加ボタン
            Bind(charmRetryButton, RetryWithCharm);
            Bind(titleRenameButton, OpenName);
            Bind(pauseRenameButton, OpenName);
            // Bind(nameOkButton, () =>
            // {
            //     if (nameInput != null)
            //         nameDraft = nameInput.text;

            //     CloseName(true);
            // });
            
            // ステージ選択画面
            Bind(startButton, () =>
            {
                isStageSelect = true;
                isCredit = false;
                RefreshCanvasHUD();
            });

            Bind(stageSelectBackButton, () =>
            {
                isStageSelect = false;
                RefreshCanvasHUD();
            });

            // 社名変更
            Debug.Log("[確認] companyNameButton = " +
                (companyNameButton != null ? companyNameButton.name : "NULL"));

            Bind(companyNameButton, () =>
            {
                Debug.Log("[確認] CompanyNameButtonがクリックされた");
                OpenName();
            });

            Bind(pauseRenameButton, OpenName);

            Bind(nameOkButton, () =>
            {
                if (nameInput != null)
                    nameDraft = nameInput.text;

                CloseName(true);
            });

            // Bind(nameCancelButton, () => CloseName(false));

            // クレジット
            Bind(creditButton, OpenCredit);
            Bind(creditBackButton, CloseCredit);

            Debug.Log("[IllegalTaxi] ボタン登録完了");
        }


        static void Bind(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button != null)
                button.onClick.AddListener(action);
        }

        // 営業開始：ステージ選択画面を表示
        void OpenStageSelect()
        {
            Debug.Log("[IllegalTaxi] ステージ選択画面を開く");

            // if (titleMenuPanel != null)
            //     titleMenuPanel.SetActive(false);

            if (stageSelectPanel != null)
                stageSelectPanel.SetActive(true);
        }

        // 戻る：タイトルメニューに戻る
        void BackToTitleMenu()
        {
            Debug.Log("[IllegalTaxi] タイトル画面に戻る");

            if (stageSelectPanel != null)
                stageSelectPanel.SetActive(false);

            // if (titleMenuPanel != null)
            //     titleMenuPanel.SetActive(true);
        }
                
        void RefreshCanvasHUD()
        {
            bool isTitle = mode == Mode.Title;
            bool isPlay = mode == Mode.Play;
            bool isPause = mode == Mode.Pause;
            bool isResult = mode == Mode.Result;

            // タイトル画面とステージ選択画面を切り替える
            SetPanel(titlePanel, isTitle && !isStageSelect && !isCredit);
            SetPanel(stageSelectPanel, isTitle && isStageSelect && !isCredit);
            SetPanel(creditPanel, isTitle && isCredit);

            SetPanel(gamePanel, isPlay || isPause);
            SetPanel(pausePanel, isPause);
            SetPanel(resultPanel, isResult);

            SetPanel(gamePanel, isPlay || isPause);
            SetPanel(pausePanel, isPause);
            SetPanel(resultPanel, isResult);
            // ステージ4では運賃パネルを非表示
            SetPanel(farePanel, st != null && st.no != 4);

            // 社名変更画面
            bool isName = mode == Mode.Name;

            if (nameChangePanel != null)
            {
                if (isName && !nameChangePanel.activeSelf && nameInput != null)
                {
                    nameInput.text = nameDraft;
                }

                SetPanel(nameChangePanel, isName);
            }

            if (flashImage != null)
            {
                var fc = flashImage.color;
                fc.a = (isPlay || isPause) ? Mathf.Clamp01(hurtFlash * 2.5f) * 0.35f : 0;
                flashImage.color = fc;
            
            }

            SetText(titleCompanyText, $"{TaxiSession.CoName}タクシー 地獄営業所");

            if (stageStarTexts != null)
                for (int i = 0; i < stageStarTexts.Length && i < 4; i++)
                {
                    int s = TaxiSession.Stars(i + 1);
                    SetText(stageStarTexts[i], s > 0 ? $"{new string('★', s)}{new string('☆', 3 - s)}　ベスト {TaxiSession.Best(i + 1)}" : "まだ遊んでいない");
                }

            bool tutorialOn = isPlay && tipCur != null && st != null && st.tutorial;
            SetPanel(tutorialPanel, tutorialOn);

            bool bannerOn = (isPlay || isPause) && bannerT > 0;
            SetPanel(bannerPanel, bannerOn);

            bool bossOn = isPlay && st != null && st.boss && B != null;
            SetPanel(bossPanel, bossOn);

            if (isTitle || st == null) return;

// 現在地メーター
            if (isPlay || isPause)
            {
                RefreshLocationMeter();
            }

            // ステージ名
            SetText(stageNameText, $"STAGE {st.no}　{st.name}");

            // ステージ名
            SetText(stageNameText, $"STAGE {st.no}　{st.name}");
            // β版：制限時間はなし（Canvas の残り時間の表示は隠す）
            if (timerText != null && timerText.gameObject.activeSelf != USE_TIME) timerText.gameObject.SetActive(USE_TIME);
            if (USE_TIME) SetText(timerText, st.time > 0 && !st.boss ? $"夜明けまで {FmtTime(timeLeft)}" : "");

            // 売上
            SetText(fareText, st.boss ? $"所持金　{fare}文" : $"売上　{fare} / {st.goal}文");
            SetFill(fareFill, st.boss ? fare / (float)BOSS_PURSE : st.goal > 0 ? (float)fare / st.goal : 0);

            // 水分：β版でなくした（Canvas の水分ゲージは消すか、非表示にしておく）
            if (waterText != null && waterText.gameObject.activeSelf) waterText.gameObject.SetActive(false);
            if (waterFill != null && waterFill.gameObject.activeSelf) waterFill.gameObject.SetActive(false);

            // 現在の目的
            bool outP = phase == "out";
            int toEnd = Mathf.Max(0, Mathf.RoundToInt((END - y) / 10));
            int toHell = Mathf.Max(0, Mathf.RoundToInt((y - START) / 10));

            string objective = st.boss
                ? $"大警部を塩で祓え！　地獄の門まで あと{toHell}丈"
                : outP
                    ? (fare < st.goal
                        ? $"魂を乗せて稼げ！　目標まで あと{st.goal - fare}文"
                        : $"目標達成！　現世の門へ　あと{toEnd}丈")
                    : phase == "alarm"
                        ? "運賃をもらった！"
                        : $"大警部から逃げろ！　地獄の門まで あと{toHell}丈";

            SetText(objectiveText, objective);

            // 乗せた魂と運賃の見込み
            if (outP)
            {
                int[] count = new int[3];
                foreach (int rare in riders)
                    if (rare >= 0 && rare < count.Length) count[rare]++;

                string seat = riders.Count == 0
                    ? "まだ誰も乗っていない"
                    : $"乗客 {riders.Count}人" + (fare < st.goal ? "　届かないと門前払い" : "　目標に届いた！");

                SetText(riderText, seat);
            }
            else
            {
                SetText(riderText, "");
            }

            // 道のり
            string distance = outP
                ? $"現世の門まで あと{toEnd}丈"
                : $"地獄の門まで あと{toHell}丈";

            if (phase == "back" && !st.boss && bossM != null && bossM.root.activeSelf)
            {
                float gap = Mathf.Max(0, (bossY - y) / 10);
                distance += $"\n大警部まで {gap:0.0}丈";
                if (charm) distance += "　お守りあり";
            }

            SetText(distanceText, distance);

            // ステージ4：大警部の体力
            if (bossOn)
            {
                SetText(
                    bossHpText,
                    "大警部" +
                    (B.shield ? "（護衛が塩をはじく）" :
                    B.stunT > 0 ? "（ひるんでいる！）" : "")
                );

                SetFill(
                    bossHpFill,
                    bossHpMax > 0 ? (float)bossHp / bossHpMax : 0
                );
                SetFill(bossHpTrailFill, bossHpMax > 0 ? hpTrail / bossHpMax : 0);
            }

            // 研修の説明
            if (tutorialOn)
            {
                SetText(
                    tutorialHeaderText,
                    "運転手" +
                    (string.IsNullOrEmpty(tipCur.step) ? "" : "　" + tipCur.step)
                );

                SetText(tutorialBodyText, tipCur.html);
            }

            // バナー
            if (bannerOn)
            {
                SetText(bannerMainText, bannerMain);
                SetText(bannerSubText, bannerSub);
            }

            // リザルト
            if (isResult)
            {
                SetText(resultStageText, $"ステージ{st.no}　{st.name}");
                SetText(resultTitleText, resultTitle);
                SetText(resultBodyText, resultText);

                string stats = st.boss
                    ? $"大警部に与えた傷 {Mathf.RoundToInt((1 - bossHp / (float)bossHpMax) * 100)}%　祓った警察 {kills}体　吹っ飛ばした {rams}回"
                    : $"売上 {fare}文　目標 {st.goal}文　運んだ魂 {delivered}人　落とした運賃 {lost}文";

                SetText(resultStatsText, stats);

                if (nextStageButton != null)
                    nextStageButton.gameObject.SetActive(resultOk && st.no < 4);
                if (charmRetryButton != null)
                    charmRetryButton.gameObject.SetActive(offerCharmRetry);
                SetText(resultStarsText, resultOk ? $"{new string('★', resultStars)}{new string('☆', 3 - resultStars)}" + (resultNewBest ? "　ベスト更新！" : "") : "");
            }
        }

        static void SetPanel(GameObject panel, bool active)
        {
            if (panel != null && panel.activeSelf != active)
                panel.SetActive(active);
        }

        static void SetText(TMP_Text target, string value)
        {
            if (target != null)
                target.text = value;
        }
        static void SetText(UnityEngine.UI.Text target, string value)
        {
            if (target != null)
            target.text = value;
        }

        static void SetFill(Image target, float value)
        {
            if (target != null)
                target.fillAmount = Mathf.Clamp01(value);
        }
        void OpenCredit()
        {
            isCredit = true;
            isStageSelect = false;
            RefreshCanvasHUD();
        }

        void CloseCredit()
        {
            isCredit = false;
            RefreshCanvasHUD();
        }

        /// <summary>
        /// 現在地メーターを更新する
        /// START = 地獄の門
        /// END = 現世の門
        /// </summary>
        void RefreshLocationMeter()
        {
            if (locationTrack == null || locationMarker == null)
                return;

            // START～ENDの範囲を0～1に変換
            float rate = Mathf.InverseLerp(START, END, y);

            // メーターの高さを取得
            float height = locationTrack.rect.height;

            // 下端から上端へマーカーを移動
            float markerY = Mathf.Lerp(
                -height * 0.5f,
                height * 0.5f,
                rate
            );

            Vector2 pos = locationMarker.anchoredPosition;
            pos.y = markerY;

            locationMarker.anchoredPosition = pos;
        }
    }
}
