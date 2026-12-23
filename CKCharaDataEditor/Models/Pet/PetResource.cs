using CKCharaDataEditor.Models.ItemAux;

namespace CKCharaDataEditor.Models.Pet
{
    public static class PetResource
    {
        public static IReadOnlyCollection<PetTalentDefine> PetTalents = 
            [
            new(0, -6263203469977964604, 2074744626089524105, "MeleeAttackSpeedMelee", "MeleeAttackSpeedBuff", "MeleeAttackSpeedIncrease", "30.0", "3.0"),
            new(1, 685757215757372367, -6950047043562175013, "RangeAttackSpeedRange", "RangeAttackSpeedBuff", "RangeAttackSpeedIncrease", "30.0", "3.0"),
            new(2, -8744650608095991181, 7313276361520989211, "CritChanceMelee", "CritChanceBuff", "CritChance", "10", "3"),
            new(3, 7324154695724644660, 8024736325342411563, "CritDamageMelee", "CritDamageBuff", "CriticalDamagePercentageIncrease", "30", "10"),
            new(4, -2795608789525252247, -8872816955769287111, "MeleeDamageMelee", "MeleeDamageBuff", "PhysicalMeleeDamageIncrease", "10.0", "3.0"),
            new(5, 7107844850321348951, 2314492864083646633, "RangeDamageRange", "RangeDamageBuff", "PhysicalRangeDamageIncrease", "10.0", "3.0"),
            new(6, 6450547889477640137, 1218283952486149848, "BossDamageMelee", "BossDamageBuff", "IncreasedDamageAgainstBosses", "15", "4"),
            new(7, -5407661571484303633, -4804727240756795912, "ChanceToDealTripleDamageMelee", "ChanceToDealTripleDamageBuff", "ChanceToDealTripleDamage", "7", "2"),
            new(8, 1627061282096164486, 1543916118174065034, "ApplyBurnMelee", "ApplyBurnBuff", "ApplyBurning", "40", "20"),
#region 一旦隠す
            //new(9, 0, 0, "", "", "", "10", "1"),
            //new(10, 0, 0, "", "", "", "10", "1"),
            //new(11, 0, 0, "", "", "", "10", "1"),
            //new(12, 0, 0, "", "", "", "10", "1"),
            //new(13, 0, 0, "", "", "", "10", "1"),
            //new(14, 0, 0, "", "", "", "10", "1"),
            //new(15, 0, 0, "", "", "", "10", "1"),
            //new(16, 0, 0, "", "", "", "10", "1"),
            //new(17, 0, 0, "", "", "", "10", "1"),
            //new(18, 0, 0, "", "", "", "10", "1"),
            //new(19, 0, 0, "", "", "", "10", "1"),
            //new(20, 0, 0, "", "", "", "10", "1"),
            //new(21, 0, 0, "", "", "", "10", "1"),
            //new(22, 0, 0, "", "", "", "10", "1"),
            //new(23, 0, 0, "", "", "", "10", "1"),
            //new(24, 0, 0, "", "", "", "10", "1"),
            //new(25, 0, 0, "", "", "", "10", "1"),
            //new(26, 0, 0, "", "", "", "10", "1"),
            //new(27, 0, 0, "", "", "", "10", "1"),
            //new(28, 0, 0, "", "", "", "10", "1"),
            //new(29, 0, 0, "", "", "", "10", "1"),
            //new(30, 0, 0, "", "", "", "10", "1"),
            //new(31, 0, 0, "", "", "", "10", "1"),
            //new(32, 0, 0, "", "", "", "10", "1"),
            //new(33, 0, 0, "", "", "", "10", "1"),
            //new(34, 0, 0, "", "", "", "10", "1"),
            //new(35, 0, 0, "", "", "", "10", "1"),
            //new(36, 0, 0, "", "", "", "10", "1"),
#endregion
        ];

        /// <summary>
        /// TalentIdに対応するBattleTypeごとのTalent名称と効果量説明文
        /// </summary>
        [Obsolete("Use TalentDescriptionDict instead")]
        public static IReadOnlyCollection<(int Id, string MeleeRangeDisplayName, string BuffDisplayName, string MeleeRangeDescription, string BuffDescription)> TalentDescriptionDict =
            new List<(int Id, string MeleeRangeDisplayName, string BuffDisplayName, string MeleeRangeDescription, string BuffDescription)>
            {
                //(0, "ジャンプ攻撃", "ダイブボム", "近接攻撃スピード+30.0%", "飼い主へのバフ:近接攻撃スピード+3.0%"),
                //(1, "ジャンプ攻撃", "群衆", "遠距離攻撃スピード+30.0%", "飼い主へのバフ:遠距離攻撃スピード+3.0%"),
                //(2, "ポインタープレイ", "鷹の精神", "クリティカルヒット確率+10%", "飼い主へのバフ:クリティカルヒット確率+3%"),
                //(3, "スキンブレイク", "白鶴拳", "クリティカルヒットダメージ+30%", "飼い主へのバフ:クリティカルヒットダメージ+10%"),
                //(4, "威嚇の逆毛", "羽の力", "物理近接ダメージ+10%", "飼い主へのバフ:物理近接ダメージ+3.0%"),
                //(5, "威嚇の逆毛", "羽の発射物", "物理遠距離ダメージ+10.0%", "飼い主へのバフ:物理遠距離ダメージ+3.0%"),
                //(6, "マウンティング", "支配本能", "ボスへの与ダメージ+15%", "飼い主へのバフ:ボスへの与ダメージ+4%"),
                //(7, "リードオフ", "三重苦", "ヒット時にダメージが3倍になる確率7%", "飼い主へのバフ:ヒット時にダメージが3倍になる確率+2%"),
                (8, "燃え盛る怒り", "フェニックス", "ヒット時に燃焼ダメージ+40", "飼い主へのバフ:ヒット時に燃焼ダメージ+20"),
                (9, "咬傷感染", "嫌な落とし物", "ヒットで敵の回復力を75%減少させる毒を与える確率+15%", "飼い主へのバフ:ヒットで敵の回復力を75%減少させる毒を与える確率+5%"),
                (10, "気絶の牙", "ネックグリップ", "近接ヒットで相手を気絶させる確率+10%", "飼い主へのバフ:近接ヒットで相手を気絶させる確率+4%"),
                (11, "ベトベトのおもちゃ", "粘液ミサイル", "相手の移動スピードを4秒間+15.0%低下させる", "飼い主へのバフ:相手の移動スピードを4秒間8.0%低下させる"),
                (12, "スピリットアニマル", "太陽の輝き", "光度+2", "飼い主へのバフ:光度+1"),
                (13, "ソウルアニマル", "月の輝き", "青色の光度+2", "飼い主へのバフ:青色の光度+1"),
                (14, "脅威の存在", "剥製術", "相手の気絶時間が+100%増加", "飼い主へのバフ:相手の気絶時間が+30%増加"),
                (15, "捕食者の標的", "気絶の一撃", "気絶している相手へのダメージ+50%", "飼い主へのバフ:気絶している相手へのダメージ+15%"),
                (16, "ズーミーズ", "バードラン", "移動スピード+30.0%", "飼い主へのバフ:移動スピード+5%"),
                (17, "ベタベロン", "コートフェザー", "ヒット時に敵がすべりやすくなる確率+15%", "飼い主へのバフ:ヒット時に敵がすべりやすくなる確率+8%"),
                (18, "空腹の牙", "インフレイト", "相手の残り体力に応じてダメージが最大+30%増加", "飼い主へのバフ:相手の残り体力に応じてダメージが最大+8%増加"),
                (19, "フレイムキャンディ", "ベローズ", "ヒット時に相手の燃焼効果を消費し即座に合計燃焼ダメージを与える確率+15%", "飼い主へのバフ:ヒット時に相手の燃焼効果を消費し即座に合計燃焼ダメージを与える確率+3%"),
                (20, "ソニッククロウ", "ソニックタロン", "+1体の敵を発射物が貫通", "飼い主へのバフ:+1体の敵を発射物が貫通"),
                (21, "未定義キー", "ウィングエスケープ", "移動不可および気絶時間減少+0%", "飼い主へのバフ:移動不可および気絶時間減少+10%"),
                (22, "エネルギータップ", "未定義キー", "ヒット時にマナを得られる確率+10%", "飼い主へのバフ:ヒット時にマナを得られる確率+1%"),
                (23, "未定義キー", "マナボウル", "+2.0マナ/毎秒", "飼い主へのバフ:+2.0マナ/毎秒"),
                (24, "未定義キー", "神秘術の野獣", "魔法ダメージ+10.0%", "飼い主へのバフ:魔法ダメージ+3.0%"),
                (25, "未定義キー", "怒れる群体", "ミニオン攻撃スピード+0.0%", "飼い主へのバフ:ミニオン攻撃スピード+12.0%"),
                (26, "局地的放射性降下物", "放射能汚染の匂い", "周辺の敵全員に20の放射線ダメージを2秒ごとに与える", "飼い主へのバフ:周辺の敵全員に0の放射線ダメージを2秒ごとに与える"),
                (27, "未定義キー", "レーザーポインター遊び", "ミニオンクリティカルヒット確率+0%", "飼い主へのバフ:ミニオンクリティカルヒット確率+3%"),
                (28, "未定義キー", "スキンブレイク", "ミニオンのクリティカルヒットダメージ+0%", "飼い主へのバフ:ミニオンのクリティカルヒットダメージ+30%"),
                (29, "未定義キー", "戦闘狂", "ミニオンダメージ+0.0%", "飼い主へのバフ:ミニオンダメージ+8.0%"),
                (30, "未定義キー", "穀潰しの威圧", "ボスへのミニオンの与ダメージ+0%", "飼い主へのバフ:ボスへのミニオンの与ダメージ+15%"),
                (31, "未定義キー", "軽量チャネリング", "ミニオンのマナ予約コスト+0%", "飼い主へのバフ:ミニオンのマナ予約コスト+15%"),
                (32, "未定義キー", "コロニーの採餌", "ミニオンのヒットでライフ+0", "飼い主へのバフ:ミニオンのヒットでライフ+9999"),
                (33, "とってこい", "未定義キー", "ペットのヒットでライフ+9999", "飼い主へのバフ:ペットのヒットでライフ+0"),
                (34, "ヘビータッチ", "未定義キー", "遠距離ヒットでのノックバック確率+10%", "飼い主へのバフ:遠距離ヒットでのノックバック確率+0%"),
                (35, "不安定な挙動", "未定義キー", "遠距離ヒットでの発射物が砕け散る確率+10%", "飼い主へのバフ:遠距離ヒットでの発射物が砕け散る確率+0%"),
                (36, "おもちゃのボール", "未定義キー", "ヒット時に飛び散る発射物の破片+1個", "飼い主へのバフ:ヒット時に飛び散る発射物の破片+0"),
            };

        public static IReadOnlyCollection<(PetType Type, AssetAddress SkinId, int Index, string Disp)> PetColorDifine =
        [
            // サブテリア
            (PetType.PetDog ,new AssetAddress() { MLow = -8587069081110598884, MHigh = 5393763594765750232 }, 0, "茶(Default)"),
            (PetType.PetDog ,new AssetAddress() { MLow = 7607923131940752547, MHigh = 8589095608472835434 }, 1,"白(Arctic)"),
            (PetType.PetDog ,new AssetAddress() { MLow = -1228227292270645984, MHigh = -2642094880755264776 }, 2,"暗灰(Ash)"),
            (PetType.PetDog ,new AssetAddress() { MLow = -8564715241238287641, MHigh = 5289403120753893993 }, 3,"黄(Blonde)"),
            (PetType.PetDog ,new AssetAddress() { MLow = 8877813142545622102, MHigh = 9062749636396714250 }, 4,"橙(Caramel)"),
            (PetType.PetDog ,new AssetAddress() { MLow = -3687280458746670952, MHigh = 9005284209692118138 }, 5,"灰(Gray)"),
            (PetType.PetDog ,new AssetAddress() { MLow = -2975637529173776303, MHigh = -2580814809507486743 }, 6,"黒(Midnight)"),
            (PetType.PetDog ,new AssetAddress() { MLow = 8945278781607193942, MHigh = -6273234778010978840 }, 7,"桃(Strawberry)"),

            // エンバーテール
            (PetType.PetCat ,new AssetAddress() { MLow = 0, MHigh = 0 }, 0, ""),
            (PetType.PetCat ,new AssetAddress() { MLow = 0, MHigh = 0 }, 0, ""),
            (PetType.PetCat ,new AssetAddress() { MLow = 0, MHigh = 0 }, 0, ""),
            (PetType.PetCat ,new AssetAddress() { MLow = 0, MHigh = 0 }, 0, ""),
            (PetType.PetCat ,new AssetAddress() { MLow = 0, MHigh = 0 }, 0, ""),
            (PetType.PetCat ,new AssetAddress() { MLow = 0, MHigh = 0 }, 0, ""),
            (PetType.PetCat ,new AssetAddress() { MLow = 0, MHigh = 0 }, 0, ""),
            (PetType.PetCat ,new AssetAddress() { MLow = 0, MHigh = 0 }, 0, ""),
            
            // オウルクス
            (PetType.PetBird ,new AssetAddress() { MLow = 0, MHigh = 0 }, 0, ""),
            
            // フェザーロップ
            (PetType.PetBunny ,new AssetAddress() { MLow = 0, MHigh = 0 }, 0, ""),
            
            // フェロモス
        ];

        [Obsolete("Use ColorDict instead")]
        public static IReadOnlyDictionary<PetType, (AssetAddress PetSkin, string DisplayColorString)> ColorDict
            = new Dictionary<PetType, (AssetAddress PetSkin, string DisplayColorString)>
        {
            //{ (PetType.PetCat,PetColor.Color_0) ,"白(Default)" },
            //{ (PetType.PetCat,PetColor.Color_1) ,"黄(Blonde)" },
            //{ (PetType.PetCat,PetColor.Color_2) ,"桃(Camel)" },
            //{ (PetType.PetCat,PetColor.Color_3) ,"橙(Citrus)" },
            //{ (PetType.PetCat,PetColor.Color_4) ,"紫(Fuschia)" },
            //{ (PetType.PetCat,PetColor.Color_5) ,"灰(Gray)" },
            //{ (PetType.PetCat,PetColor.Color_6) ,"青(Stormy)" },
            //{ (PetType.PetCat,PetColor.Color_7) ,"茶(Tan)" },
            //{ (PetType.PetBird,PetColor.Color_0) ,"緑(Default)" },
            //{ (PetType.PetBird,PetColor.Color_1) ,"橙(Amber)" },
            //{ (PetType.PetBird,PetColor.Color_2) ,"白(Ice)" },
            //{ (PetType.PetBird,PetColor.Color_3) ,"紫(Grape)" },
            //{ (PetType.PetBird,PetColor.Color_4) ,"青(Ocean)" },
            //{ (PetType.PetBird,PetColor.Color_5) ,"桃(Pink)" },
            //{ (PetType.PetBird,PetColor.Color_6) ,"灰(Stormy)" },
            //{ (PetType.PetBird,PetColor.Color_7) ,"黄(Sunny)" },
            //{ (PetType.PetBunny,PetColor.Color_0) ,"白(Dfault)" },
            //{ (PetType.PetBunny,PetColor.Color_1) ,"卵(Banana)" },
            //{ (PetType.PetBunny,PetColor.Color_2) ,"黄(Blonde)" },
            //{ (PetType.PetBunny,PetColor.Color_3) ,"灰(Johnnyh)" },
            //{ (PetType.PetBunny,PetColor.Color_4) ,"桃(Petunia)" },
            //{ (PetType.PetBunny,PetColor.Color_5) ,"黒(Slate)" },
            //{ (PetType.PetBunny,PetColor.Color_6) ,"茶(Tawny)" },
            //{ (PetType.PetBunny,PetColor.Color_7) ,"橙(Tiger)" },
            //{ (PetType.PetMoth,PetColor.Color_0) ,"白(Default)" },
            //{ (PetType.PetMoth,PetColor.Color_1) ,"灰(BlackSesame)" },
            //{ (PetType.PetMoth,PetColor.Color_2) ,"茶(Chocochip)" },
            //{ (PetType.PetMoth,PetColor.Color_3) ,"黄(Mango)" },
            //{ (PetType.PetMoth,PetColor.Color_4) ,"水色(Mint)" },
            //{ (PetType.PetMoth,PetColor.Color_5) ,"緑(Pistachio)" },
            //{ (PetType.PetMoth,PetColor.Color_6) ,"桃(Strawberry)" },
            //{ (PetType.PetMoth,PetColor.Color_7) ,"卵(Vanilla)" },
            //{ (PetType.PetTardigrade,PetColor.Color_0) ,"緑(Default)" },
            //{ (PetType.PetTardigrade,PetColor.Color_1) ,"青(Bobo)" },
            //{ (PetType.PetTardigrade,PetColor.Color_2) ,"灰(Dreamy)" },
            //{ (PetType.PetTardigrade,PetColor.Color_3) ,"白(Milkman)" },
            //{ (PetType.PetTardigrade,PetColor.Color_4) ,"赤(Pomegranate)" },
            //{ (PetType.PetTardigrade,PetColor.Color_5) ,"黒(Shadow)" },
            //{ (PetType.PetTardigrade,PetColor.Color_6) ,"橙(Tangerine)" },
            //{ (PetType.PetTardigrade,PetColor.Color_7) ,"桃(Bubblegum)" },
            //{ (PetType.PetWarlock,PetColor.Color_0) ,"灰黒(Default)" },
            //{ (PetType.PetWarlock,PetColor.Color_1) ,"黒(Black)" },
            //{ (PetType.PetWarlock,PetColor.Color_2) ,"青(Blue)" },
            //{ (PetType.PetWarlock,PetColor.Color_3) ,"茶(Brown)" },
            //{ (PetType.PetWarlock,PetColor.Color_4) ,"緑(Green)" },
            //{ (PetType.PetWarlock,PetColor.Color_5) ,"紫(Purple)" },
            //{ (PetType.PetWarlock,PetColor.Color_6) ,"赤(Red)" },
            //{ (PetType.PetWarlock,PetColor.Color_7) ,"黄(Yellow)" },
            //{ (PetType.PetFrog,PetColor.Color_0) ,"緑(Default)" },
            //{ (PetType.PetFrog,PetColor.Color_1) ,"深緑(Swanp)" },
            //{ (PetType.PetFrog,PetColor.Color_2) ,"翡翠(River)" },
            //{ (PetType.PetFrog,PetColor.Color_3) ,"青(Ocean)" },
            //{ (PetType.PetFrog,PetColor.Color_4) ,"灰(Mountain)" },
            //{ (PetType.PetFrog,PetColor.Color_5) ,"白(Beach)" },
            //{ (PetType.PetFrog,PetColor.Color_6) ,"紫(Space)" },
            //{ (PetType.PetFrog,PetColor.Color_7) ,"黄(Desert)" },
            //{ (PetType.PetMeleeCat,PetColor.Color_0) ,"桃(Default)" },
            //{ (PetType.PetMeleeCat,PetColor.Color_1) ,"青(Blue)" },
            //{ (PetType.PetMeleeCat,PetColor.Color_2) ,"黄(Yellow)" },
            //{ (PetType.PetMeleeCat,PetColor.Color_3) ,"緑(Green)" },
            //{ (PetType.PetMeleeCat,PetColor.Color_4) ,"茶(Brown)" },
            //{ (PetType.PetMeleeCat,PetColor.Color_5) ,"白(White)" },
            //{ (PetType.PetMeleeCat,PetColor.Color_6) ,"紫(Purple)" },
            //{ (PetType.PetMeleeCat,PetColor.Color_7) ,"深緑(Teal)" },
            //{ (PetType.PetSlimeBlob,PetColor.Color_0) ,"----" },
            //{ (PetType.PetSlipperySlimeBlob,PetColor.Color_0) ,"----" },
            //{ (PetType.PetPoisonSlimeBlob,PetColor.Color_0) ,"----" },
            //{ (PetType.PetLavaSlimeBlob,PetColor.Color_0) ,"----" },
            //{ (PetType.PetPrinceSlimeBlob,PetColor.Color_0) ,"----" },
            //{ (PetType.PetMagic,PetColor.Color_0) ,"薄緑(Default)" },
            //{ (PetType.PetMagic,PetColor.Color_1) ,"水(Aqua)" },
            //{ (PetType.PetMagic,PetColor.Color_2) ,"青(Blue)" },
            //{ (PetType.PetMagic,PetColor.Color_3) ,"緑(Green)" },
            //{ (PetType.PetMagic,PetColor.Color_4) ,"紫(Purple)" },
            //{ (PetType.PetMagic,PetColor.Color_5) ,"黄(Yellow)" },
            //{ (PetType.PetMagic,PetColor.Color_6) ,"白(White)" },
            //{ (PetType.PetMagic,PetColor.Color_7) ,"赤(Red)" },
            //{ (PetType.PetElectric,PetColor.Color_0) ,"灰(Default)" },
            //{ (PetType.PetElectric,PetColor.Color_1) ,"黒(Black)" },
            //{ (PetType.PetElectric,PetColor.Color_2) ,"白(White)" },
            //{ (PetType.PetElectric,PetColor.Color_3) ,"茶(Brown)" },
            //{ (PetType.PetElectric,PetColor.Color_4) ,"赤(Red)" },
            //{ (PetType.PetElectric,PetColor.Color_5) ,"青(Blue)" },
            //{ (PetType.PetElectric,PetColor.Color_6) ,"紫(Purple)" },
            //{ (PetType.PetElectric,PetColor.Color_7) ,"緑(Green)" },
            //{ (PetType.PetAzeosJr,PetColor.Color_0) ,"黄(Default)" },
            //{ (PetType.PetAzeosJr,PetColor.Color_1) ,"白金(Easter)" },
            //{ (PetType.PetAzeosJr,PetColor.Color_2) ,"緑(Green)" },
            //{ (PetType.PetAzeosJr,PetColor.Color_3) ,"白緑2(Brazileos)" },
            //{ (PetType.PetAzeosJr,PetColor.Color_4) ,"紫(Purple)" },
            //{ (PetType.PetAzeosJr,PetColor.Color_5) ,"青(FizzyPop)" },
            //{ (PetType.PetAzeosJr,PetColor.Color_6) ,"赤(Red)" },
            //{ (PetType.PetAzeosJr,PetColor.Color_7) ,"深緑(Teal)" },
            //{ (PetType.PetMomo, PetColor.Color_0) ,"黒(Default)" },
            //{ (PetType.PetDave, PetColor.Color_0) ,"黒(Default)" },
        };

        public static IReadOnlyDictionary<PetType, PetBattleType> BattleType
            = new Dictionary<PetType, PetBattleType>
            {
                { PetType.PetDog, PetBattleType.Melee},
                { PetType.PetCat, PetBattleType.Range},
                { PetType.PetBird, PetBattleType.Buff},
                { PetType.PetSlimeBlob, PetBattleType.Melee},
                { PetType.PetBunny, PetBattleType.Range},
                { PetType.PetSlipperySlimeBlob, PetBattleType.Melee},
                { PetType.PetPoisonSlimeBlob, PetBattleType.Melee},
                { PetType.PetLavaSlimeBlob, PetBattleType.Melee},
                { PetType.PetPrinceSlimeBlob, PetBattleType.Melee},
                { PetType.PetMoth, PetBattleType.Buff},
                { PetType.PetTardigrade, PetBattleType.Melee},
                { PetType.PetMagic, PetBattleType.Buff},
                { PetType.PetElectric, PetBattleType.Melee},
                { PetType.PetWarlock, PetBattleType.Buff},
                { PetType.PetFrog, PetBattleType.Range},
                { PetType.PetMeleeCat, PetBattleType.Melee},
                { PetType.PetAzeosJr, PetBattleType.Range},
                { PetType.PetMomo, PetBattleType.Melee},
                { PetType.PetDave, PetBattleType.Range},
            };

        public static readonly List<PetTalent> DefaultTalents = Enumerable.Repeat(PetTalent.Default, 9).ToList();

        public static readonly List<AuxPrefab> DefaultPetPrefabs =
            [
            new AuxPrefab(AuxHash.ItemNameGroupHash, [new AuxStableType(AuxHash.ItemNameHash, [string.Empty])]),
            new AuxPrefab(AuxHash.PetGroupHash, [
                new AuxStableType(AuxHash.PetColorNewHash, [@"{""skinID"":{""m_low"":-8587069081110598884,""m_high"":5393763594765750232}}"]),
                new AuxStableType(AuxHash.PetTalentsNewHash, DefaultTalents.Select(t => t.ToJsonString()))])
            ];
        public static readonly ItemAuxData DefaultPetAuxData = new(0, new AuxPrefabManager(DefaultPetPrefabs));
    }
}
