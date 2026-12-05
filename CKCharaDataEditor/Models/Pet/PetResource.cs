using CKCharaDataEditor.Models.ItemAux;

namespace CKCharaDataEditor.Models.Pet
{
    public static class PetResource
    {
        const string Missing = "missing";
        public const string FormatErrorMessage = "新しいPetDataBlockに対応するためには、セーブデータの書式バージョンを18以上に更新する必要があります。\n\nこのキャラをゲーム側で一度読み込んでください。";

        /// <summary>
        /// PetTalentIdに対応するBattleTypeごとのTalent名称と効果量説明文
        /// </summary>
        public static IReadOnlyCollection<PetTalentDefine> AllDefinedPetTalents = 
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
            new(9, 2248567901006535253, 712957336984366027, "ApplyPoisonMelee", "ApplyPoisonMeleeBuff", "ChanceToApplyPoisoned", "15", "5"),
            new(10, -7816892980428027853, -5478492889093025877, "ApplyStunMelee", "ApplyStunBuff", "ChanceOnMeleeHitToStun", "10", "4"),
            new(11, 7589906886831353903, -7349554998440607813, "ApplySlimeMelee", "ApplySlimeBuff", "ApplySlowedBySlime", "15.0", "8.0"),
            new(12, -3673654194400516222, 3225954499535854923, "OrangeGlowMelee", "OrangeGlowBuff", "OrangeGlow", "2", "1"),
            new(13, 4225764137698982336, 1487294283636126331, "BlueGlowMelee", "BlueGlowBuff", "BlueGlow", "2", "1"),
            new(14, 5900914456210419271, -8552211543027376743, "StunDurationMelee", "StunDurationBuff", "IncreasedAppliedStunDuration", "100", "30"),
            new(15, -8506033818382032876, -407185014375433526, "DamageIncreaseAgainstStunnedMelee", "DamageIncreaseAgainstStunnedBuff", "DamageIncreaseAgainstStunned", "50", "15"),
            new(16, 2644799080368639753, 9105912822975265384, "MovementSpeedMelee", "MovementSpeedBuff", "MovementSpeedIncrease", "30.0", "5.0"),
            new(17, 6495437386425573698, -3766109917861162581, "ApplySlipperyMelee", "ApplySlipperyBuff", "ChanceOnHitToApplySlipperyMovement", "15", "8"),
            new(18, 4072613215653003215, 3305256975664800441, "DamageBasedOnTargetRemainingHealthMelee", "DamageBasedOnTargetRemainingHealthBuff", "IncreasedDamageBasedOnTargetRemainingHealth", "30", "8"),
            new(19, -8560018132623644542, 1145552518110343528, "ChanceToConsumeBurningMelee", "ChanceToConsumeBurningBuff", "ChanceToConsumeBurning", "15", "3"),
            new(20, -5898328940756317478, -5348627157225213911, "PiercingProjectilesRange", "PiercingProjectilesBuff", "PiercingProjectiles", "1", "1"),
            new(21, -5497679387397327610, -1049211876307671718, Missing, "StunAndSnareReductionBuff", "SnareAndStunDurationReduction", "0", "10"),
            new(22, -2849582540308324263, 2363590923125378618, "ChanceToGainManaOnAttackMelee", Missing, "PetChanceToGainManaOnAttack", "10", "1"),
            new(23, 4063429500947742654, 1190218344026386250, Missing, "ManaRegenerationBuff", "IncreasedManaRegen", "2.0", "2.0"),
            new(24, 8220308759337674347, 3536689383200607163, Missing, "MagicDamageBuff", "IncreasedMagicDamagePercentage", "10.0", "3.0"),
            new(25, 7558320180160151244, 5229810814025676104, Missing, "MinionAttackSpeedBuff", "IncreasedMinionAttackSpeed", "0.0", "12.0"),
            new(26, -5745195650679374368, 5394084224658243771, "ApplyRadiationDamageMelee", "ApplyRadiationDamageBuff", "AuraApplyRadioactiveDamageOverTime", "20", "0"),
            new(27, -2282015430144468774, -8599621213344955638, Missing, "MinionCritChanceBuff", "IncreasedMinionCritChance", "0", "3"),
            new(28, 366007764819022775, -2542137796346993397, "CritDamageMelee", "CritDamageBuff", "IncreasedMinionCritDamagePercentage", "0", "30"),
            new(29, 6648634836098355441, 7508051661574355992, Missing, "MinionDamageBuff", "IncreasedMinionDamagePercentage", "0.0", "8.0"),
            new(30, 4869690473316630053, -824213267480944885, Missing, "MinionBossDamageBuff", "IncreasedMinionBossDamagePercentage", "0", "15"),
            new(31, 7819589718969384649, -8739748398440057365, Missing, "MinionReducedManaReservationBuff", "ReducedManaReservationPercentage", "0", "5"),
            new(32, -507721379043592810, -331745110523554229, Missing, "LifeToOwnerOnMinionHitBuff", "LifeOnMinionHit", "0", "9999"),
            new(33, 3320370545979885883, 3940731964553857658, "LifeToOwnerOnHitMelee", Missing, "LifeOnPetHit", "9999", "1"),
            new(34, -4421295483158424015, 2064455880612759882, "RangeHitKnockbackChanceRange", Missing, "ChanceOnRangeHitToKnockback", "10", "0"),
            new(35, 6067701345767479472, -8530424135910451398, "ChanceToShatterProjectilesRange", Missing, "ChanceToShatterProjectiles", "10", "1"),
            new(36, -1768539350804124088, -8479507131570206279, "ExtraShatteredProjectileRange", Missing, "ShatteredProjectiles", "1", "1"),
        ];

        public static IReadOnlyCollection<(PetType Type, AssetAddress SkinId, int Index, string Disp)> PetColorDifine =
        [
            #region サブテリア
            (PetType.PetDog ,new AssetAddress() { MLow = -8587069081110598884, MHigh = 5393763594765750232 }, 0, "茶(Default)"),
            (PetType.PetDog ,new AssetAddress() { MLow = 7607923131940752547, MHigh = 8589095608472835434 }, 1,"白(Arctic)"),
            (PetType.PetDog ,new AssetAddress() { MLow = -1228227292270645984, MHigh = -2642094880755264776 }, 2,"暗灰(Ash)"),
            (PetType.PetDog ,new AssetAddress() { MLow = -8564715241238287641, MHigh = 5289403120753893993 }, 3,"黄(Blonde)"),
            (PetType.PetDog ,new AssetAddress() { MLow = 8877813142545622102, MHigh = 9062749636396714250 }, 4,"橙(Caramel)"),
            (PetType.PetDog ,new AssetAddress() { MLow = -3687280458746670952, MHigh = 9005284209692118138 }, 5,"灰(Gray)"),
            (PetType.PetDog ,new AssetAddress() { MLow = -2975637529173776303, MHigh = -2580814809507486743 }, 6,"黒(Midnight)"),
            (PetType.PetDog ,new AssetAddress() { MLow = 8945278781607193942, MHigh = -6273234778010978840 }, 7,"桃(Strawberry)"),
            #endregion

            #region エンバーテール
            (PetType.PetCat ,new AssetAddress() { MLow = 8449975292796626199, MHigh = 889576947822481851 }, 0, "白(Default)"),
            (PetType.PetCat ,new AssetAddress() { MLow = 415550313074678540, MHigh = -7535021270171402023 }, 1, "黄(Blonde)"),
            (PetType.PetCat ,new AssetAddress() { MLow = -1444449616088773734, MHigh = -3873088009600124037 }, 2, "桃(Camel)"),
            (PetType.PetCat ,new AssetAddress() { MLow = 3392520364627671897, MHigh = 8605414370984494907 }, 3, "橙(Citrus)"),
            (PetType.PetCat ,new AssetAddress() { MLow = -4619511479059564841, MHigh = 7531091369933163977 }, 4, "紫(Fuschia)"),
            (PetType.PetCat ,new AssetAddress() { MLow = 8868792720456981630, MHigh = -1562003502310431575 }, 5, "灰(Gray)"),
            (PetType.PetCat ,new AssetAddress() { MLow = -512111537803630625, MHigh = -2463065812062274646 }, 6, "青(Stormy)"),
            (PetType.PetCat ,new AssetAddress() { MLow = -1295632844039126139, MHigh = 1228731783591056154 }, 7, "茶(Tan)"),
            #endregion
            
            #region オウルクス
            (PetType.PetBird ,new AssetAddress() { MLow = 7017747801293370013, MHigh = -2337529698087204294 }, 0, "緑(Default)"),
            (PetType.PetBird ,new AssetAddress() { MLow = -4682486728275282745, MHigh = -3423699653195308902 }, 1, "橙(Amber)"),
            (PetType.PetBird ,new AssetAddress() { MLow = 3523212665371184226, MHigh = 5413442580489111963 }, 2, "白(Ice)"),
            (PetType.PetBird ,new AssetAddress() { MLow = 4964323874830929791, MHigh = 4525265837161662633 }, 3, "紫(Grape)"),
            (PetType.PetBird ,new AssetAddress() { MLow = 9188598733983844808, MHigh = 4033687380228676283 }, 4, "青(Ocean)"),
            (PetType.PetBird ,new AssetAddress() { MLow = 528135326973786700, MHigh = 6722820739144257449 }, 5, "桃(Pink)"),
            (PetType.PetBird ,new AssetAddress() { MLow = 7621229138159878512, MHigh = -3506207160116978647 }, 6, "灰(Stormy)"),
            (PetType.PetBird ,new AssetAddress() { MLow = -4020466701491637359, MHigh = -6410354857811875495 }, 7, "黄(Sunny)"),
            #endregion

            #region フェザーロップ
            (PetType.PetBunny ,new AssetAddress() { MLow = -363656659733731149, MHigh = -6973736887651548760 }, 0, "白(Dfault)"),
            (PetType.PetBunny ,new AssetAddress() { MLow = -2025450201955673562, MHigh = 5311630989970773035 }, 1, "卵(Banana)"),
            (PetType.PetBunny ,new AssetAddress() { MLow = 4968642556951517809, MHigh = -8384218844526677511 }, 2, "黄(Blonde)"),
            (PetType.PetBunny ,new AssetAddress() { MLow = 3437506377720546464, MHigh = -8972517906056075190 }, 3, "灰(Johnnyh)"),
            (PetType.PetBunny ,new AssetAddress() { MLow = -2218933239667775849, MHigh = -5290412908796823175 }, 4, "桃(Petunia)"),
            (PetType.PetBunny ,new AssetAddress() { MLow = 1771243404416778760, MHigh = -2238674935850828373 }, 5, "黒(Slate)"),
            (PetType.PetBunny ,new AssetAddress() { MLow = -485133361907665861, MHigh = -4214603767049056629 }, 6, "茶(Tawny)"),
            (PetType.PetBunny ,new AssetAddress() { MLow = 2365657252188754624, MHigh = -3033631935485308518 }, 7, "橙(Tiger)"),
            #endregion

            #region フェロモス
            (PetType.PetMoth ,new AssetAddress() { MLow = 1919822670699910187, MHigh = 3375281212593693691 }, 0, "白(Default)"),
            (PetType.PetMoth ,new AssetAddress() { MLow = -8199752907183402818, MHigh = 2383336233072330680 }, 1, "灰(BlackSesame)"),
            (PetType.PetMoth ,new AssetAddress() { MLow = -5146358496694192605, MHigh = -7029455095199084007 }, 2, "茶(Chocochip)"),
            (PetType.PetMoth ,new AssetAddress() { MLow = -7231527061110671173, MHigh = -492636380938162246 }, 3, "黄(Mango)"),
            (PetType.PetMoth ,new AssetAddress() { MLow = -2475742553558514506, MHigh = -7485304529846204568 }, 4, "水色(Mint)"),
            (PetType.PetMoth ,new AssetAddress() { MLow = -6542350231026336277, MHigh = 7218180874756797883 }, 5, "緑(Pistachio)"),
            (PetType.PetMoth ,new AssetAddress() { MLow = 4973372834859867193, MHigh = 2983070715698945610 }, 6, "桃(Strawberry)"),
            (PetType.PetMoth ,new AssetAddress() { MLow = -5961433478353990192, MHigh = -3190444410499632774 }, 7, "卵(Vanilla)"),
            #endregion

            #region クマモコムシ
            (PetType.PetTardigrade ,new AssetAddress() { MLow = -3121727690156658, MHigh = -362122343374604726 }, 0, "緑(Default)"),
            (PetType.PetTardigrade ,new AssetAddress() { MLow = -5925565021047502970, MHigh = -7259309651166553174 }, 1, "青(Bobo)"),
            (PetType.PetTardigrade ,new AssetAddress() { MLow = -5339875606814477433, MHigh = 25216183753922139 }, 2, "灰(Dreamy)"),
            (PetType.PetTardigrade ,new AssetAddress() { MLow = 8278999966043870947, MHigh = -121691054473055702 }, 3, "白(Milkman)"),
            (PetType.PetTardigrade ,new AssetAddress() { MLow = 5964029381870350582, MHigh = 48985838886597065 }, 4, "赤(Pomegranate)"),
            (PetType.PetTardigrade ,new AssetAddress() { MLow = -1088554942050435330, MHigh = 4141578981768666216 }, 5, "黒(Shadow)"),
            (PetType.PetTardigrade ,new AssetAddress() { MLow = -147448812927872738, MHigh = -2615627882406384312 }, 6, "橙(Tangerine)"),
            (PetType.PetTardigrade ,new AssetAddress() { MLow = -2264125022012703812, MHigh = -8825080740200101141 }, 7, "桃(Bubblegum)"),
            #endregion

            #region ブキミミン
            (PetType.PetWarlock ,new AssetAddress() { MLow = 4793008819114556421, MHigh = 2987834983412685720 }, 0, "灰黒(Default)"),
            (PetType.PetWarlock ,new AssetAddress() { MLow = 812009081845482794, MHigh = -5711657105697533016 }, 1, "黒(Black)"),
            (PetType.PetWarlock ,new AssetAddress() { MLow = -1313847701982207999, MHigh = -8235044942345232695 }, 2, "青(Blue)"),
            (PetType.PetWarlock ,new AssetAddress() { MLow = 2045950157783449218, MHigh = -947262087416164678 }, 3, "茶(Brown)"),
            (PetType.PetWarlock ,new AssetAddress() { MLow = -2574724458469510420, MHigh = -4242194837827793256 }, 4, "緑(Green)"),
            (PetType.PetWarlock ,new AssetAddress() { MLow = -6988372007329289355, MHigh = -383016981763746360 }, 5, "紫(Purple)"),
            (PetType.PetWarlock ,new AssetAddress() { MLow = 7972578779857142210, MHigh = 754287808153006539 }, 6, "赤(Red)"),
            (PetType.PetWarlock ,new AssetAddress() { MLow = -2881101124012063430, MHigh = -8971939806290711734 }, 7, "黄(Yellow)"),
            #endregion

            #region ピョコホップ
            (PetType.PetFrog ,new AssetAddress() { MLow = -3398953432762959529, MHigh = 7313276361520989211 }, 0, "緑(Default)"),
            (PetType.PetFrog ,new AssetAddress() { MLow = -4434846371585205290, MHigh = -7530111771502391477 }, 1, "深緑(Swanp)"),
            (PetType.PetFrog ,new AssetAddress() { MLow = 9103069761567243437, MHigh = -6885721080079883109 }, 2, "翡翠(River)"),
            (PetType.PetFrog ,new AssetAddress() { MLow = 920123800375791700, MHigh = 2247865782443131592 }, 3, "青(Ocean)"),
            (PetType.PetFrog ,new AssetAddress() { MLow = -264314642210559823, MHigh = -2732727757814992934 }, 4, "灰(Mountain)"),
            (PetType.PetFrog ,new AssetAddress() { MLow = 5828828886663528785, MHigh = -19246437224503174 }, 5, "白(Beach)"),
            (PetType.PetFrog ,new AssetAddress() { MLow = -6736258625475074763, MHigh = -7592449037965682775 }, 6, "紫(Space)"),
            (PetType.PetFrog ,new AssetAddress() { MLow = 5851494614095082363, MHigh = 5539350813871344378 }, 7, "黄(Desert)"),
            #endregion

            #region ツッパニャン
            (PetType.PetMeleeCat ,new AssetAddress() { MLow = 4162510823928674140, MHigh = -4758311644822570918 }, 0, "桃(Default)"),
            (PetType.PetMeleeCat ,new AssetAddress() { MLow = 2343085333577514539, MHigh = -922878240584667880 }, 1, "青(Blue)"),
            (PetType.PetMeleeCat ,new AssetAddress() { MLow = 7670970051936541070, MHigh = 3925911663041481609 }, 2, "黄(Yellow)"),
            (PetType.PetMeleeCat ,new AssetAddress() { MLow = 1311916351987702553, MHigh = 8560993476013916187 }, 3, "緑(Green)"),
            (PetType.PetMeleeCat ,new AssetAddress() { MLow = 3311551708965089792, MHigh = 3945295007735759050 }, 4, "茶(Brown)"),
            (PetType.PetMeleeCat ,new AssetAddress() { MLow = 8832925264503412173, MHigh = 8895890098928037176 }, 5, "白(White)"),
            (PetType.PetMeleeCat ,new AssetAddress() { MLow = 3622094672329138368, MHigh = -4161675075409462088 }, 6, "紫(Purple)"),
            (PetType.PetMeleeCat ,new AssetAddress() { MLow = -8911496472450068696, MHigh = 3898500411358331675 }, 7, "深緑(Teal)"),
            #endregion

            #region 神秘術のシンビオート
            (PetType.PetMagic ,new AssetAddress() { MLow = -8690585258743259507, MHigh = -7690826491957586294 }, 0, "薄緑(Default)"),
            (PetType.PetMagic ,new AssetAddress() { MLow = 2275642872055272735, MHigh = -4721385126041230231 }, 1, "水(Aqua)"),
            (PetType.PetMagic ,new AssetAddress() { MLow = 7396288394259149586, MHigh = -2859401420626001703 }, 2, "青(Blue)"),
            (PetType.PetMagic ,new AssetAddress() { MLow = -2655719767100185099, MHigh = 8911163676050611770 }, 3, "緑(Green)"),
            (PetType.PetMagic ,new AssetAddress() { MLow = -4353575964393979794, MHigh = 7696071738085320971 }, 4, "紫(Purple)"),
            (PetType.PetMagic ,new AssetAddress() { MLow = 2433193885947252579, MHigh = -8564909784188027750 }, 5, "黄(Yellow)"),
            (PetType.PetMagic ,new AssetAddress() { MLow = 9161701156757501227, MHigh = -5425753395407811271 }, 6, "白(White)"),
            (PetType.PetMagic ,new AssetAddress() { MLow = -124859806463404400, MHigh = 88135623729552395 }, 7, "赤(Red)"),
            #endregion

            #region 電子ペット
            (PetType.PetElectric ,new AssetAddress() { MLow = 3928313457995934545, MHigh = -3084639875831633653 }, 0, "灰(Default)"),
            (PetType.PetElectric ,new AssetAddress() { MLow = -4745523753327853606, MHigh = 626042535008856456 }, 1, "黒(Black)"),
            (PetType.PetElectric ,new AssetAddress() { MLow = 7711351425414052570, MHigh = -8034010324844008216 }, 2, "白(White)"),
            (PetType.PetElectric ,new AssetAddress() { MLow = 6725196926016801483, MHigh = 8447682857907306633 }, 3, "茶(Brown)"),
            (PetType.PetElectric ,new AssetAddress() { MLow = -440004933844550315, MHigh = -1730323136886937751 }, 4, "赤(Red)"),
            (PetType.PetElectric ,new AssetAddress() { MLow = 5558780418964695943, MHigh = -5021405646580292165 }, 5, "青(Blue)"),
            (PetType.PetElectric ,new AssetAddress() { MLow = 4991305095139878132, MHigh = -333185191153595941 }, 6, "紫(Purple)"),
            (PetType.PetElectric ,new AssetAddress() { MLow = -3579220644127328367, MHigh = 3202342763518406665 }, 7, "緑(Green)"),
            #endregion

            #region アゼオスJr
            (PetType.PetAzeosJr ,new AssetAddress() { MLow = 9094133067515804182, MHigh = -78744518412271701 }, 0, "黄(Default)"),
            (PetType.PetAzeosJr ,new AssetAddress() { MLow = -8456559808929447913, MHigh = 5505637022024703722 }, 1, "白金(Easter)"),
            (PetType.PetAzeosJr ,new AssetAddress() { MLow = 4513934774168188913, MHigh = 7616480112376676808 }, 2, "緑(Green)"),
            (PetType.PetAzeosJr ,new AssetAddress() { MLow = -6047190257012571369, MHigh = -3935887968593148120 }, 3, "白緑2(Brazileos)"),
            (PetType.PetAzeosJr ,new AssetAddress() { MLow = 3549966319751899240, MHigh = -5839674161937731431 }, 4, "紫(Purple)"),
            (PetType.PetAzeosJr ,new AssetAddress() { MLow = -4141998323077471074, MHigh = 3500924678976966648 }, 5, "青(FizzyPop)"),
            (PetType.PetAzeosJr ,new AssetAddress() { MLow = 1415357465883413096, MHigh = 1812402981425722025 }, 6, "赤(Red)"),
            (PetType.PetAzeosJr ,new AssetAddress() { MLow = -2471117240411710484, MHigh = -9017443068718692645 }, 7, "深緑(Teal)"),
            #endregion

            #region 色なし
            (PetType.PetSlimeBlob ,new AssetAddress() { MLow = -205886653296041298, MHigh = -9019992960986918216 }, 0, "----"),
            (PetType.PetSlipperySlimeBlob ,new AssetAddress() { MLow = 4545273093719138647, MHigh = -8095558997537038758 }, 0, "----"),
            (PetType.PetPoisonSlimeBlob ,new AssetAddress() { MLow = -440103729271465484, MHigh = -2746457613326436263 }, 0, "----"),
            (PetType.PetLavaSlimeBlob ,new AssetAddress() { MLow = -494118627205319240, MHigh = -5613307843569106069 }, 0, "----"),
            (PetType.PetPrinceSlimeBlob ,new AssetAddress() { MLow = -2691779300646008350, MHigh = -7914684226118194999 }, 0, "----"),
            (PetType.PetMomo ,new AssetAddress() { MLow = -5056308230795805681, MHigh = 5102811457807820937 }, 0, "----"),
            (PetType.PetDave ,new AssetAddress() { MLow = 0, MHigh = 0 }, 0, "----"),   // デイヴは0,0で合ってる
            #endregion
        ];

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
