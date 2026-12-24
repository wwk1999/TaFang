using System.Collections.Generic;
using Config;

public enum 道宝Quality
{
    None,
    混沌至宝,
    功德至宝,
    先天至宝,
    先天灵宝,
    后天法宝,
}

public enum 道宝属性Type
{
    None,
    不周山速度,
    血海速度,
    世界树速度,
    通天塔速度,
    
    战士伤害,
    控制伤害,
    射手伤害,
    法师伤害,
    暴击率,
    最终伤害,
}
public class 羁绊配置
{
    public 羁绊Type 类型 { get; set; }
    public 道宝Quality 品质 { get; set; }          // 直接使用道宝Quality
    public string 名称 { get; set; }
    public string 描述 { get; set; }
    public List<道宝Type> 所需道宝列表 { get; set; }
    public string 效果描述 { get; set; } // Key: 触发件数, Value: 效果文本
}
public enum 羁绊Type
{
    // ==================== 混沌至宝羁绊（1个）====================
    混沌归元,           // 混沌青莲 + 造化玉碟 + 混沌珠 + 开天斧

    // ==================== 先天至宝羁绊（2个）====================
    诛仙剑阵,          
    开天辟地,           

    // ==================== 功德至宝羁绊（3个）====================
    圣德光辉,           
    造化乾坤,           // 炼妖壶 + 乾坤鼎 + 玉净瓶
    菩提风火,           // 菩提妙树 + 风火轮 + 河图洛书

    // ==================== 先天灵宝羁绊（3个）====================
    天地人,         // 天书 + 地书 + 冥书
    山河七宝,           // 山河社稷图 + 七宝妙树
    弑神定海,           

    翻海断岳,           
    五行飞仙斩,         
    照落金莲,           
    紫金断岳,           
    五方照落,          
}
public enum 道宝Type
{
    None,
    山河社稷图,
    七宝妙树,
    天书,
    地书,
    弑神枪,
    冥书,
    定海神珠,
    河图洛书,
    
    翻天印,
    紫金葫芦,
    金蛟剪,
    斩仙飞刀,
    五色神光,
    宝莲灯,
    落宝金钱,
    先天五方旗,
    
    混沌青莲,
    造化玉碟,
    混沌珠,
    开天斧,
    
    盘古幡,
    混沌钟,
    诛仙剑,
    戮仙剑,
    陷仙剑,
    绝仙剑,
    乾坤鼎,
    菩提妙树,
    
    玲珑塔,
    炼妖壶,
    女娲石,
    轩辕剑,
    玉净瓶,
    照妖镜,
    风火轮,
    如意金箍棒,
}
public class 道宝Config
{
    public static float Get道宝总修炼速度()
    {
        float value = 0;
        foreach (var item in 道宝品质Dic)
        {
            switch (item.Value)
            {
                case 道宝Quality.后天法宝:
                    value+=PlayerData.S.道宝LevelDic[item.Key]*单件升级奖励Dic[0];
                    break;
                case 道宝Quality.先天灵宝:
                    value+=PlayerData.S.道宝LevelDic[item.Key]*单件升级奖励Dic[1];
                    break;
                case 道宝Quality.功德至宝:
                    value+=PlayerData.S.道宝LevelDic[item.Key]*单件升级奖励Dic[2];
                    break;
                case 道宝Quality.先天至宝:
                    value+=PlayerData.S.道宝LevelDic[item.Key]*单件升级奖励Dic[3];
                    break;
                case 道宝Quality.混沌至宝:
                    value+=PlayerData.S.道宝LevelDic[item.Key]*单件升级奖励Dic[4];
                    break;
            }
        }

        return value;
    }
    public static List<float> 单件升级奖励Dic = new List<float>() {0.5f,1,2,4,10 };
    private static readonly Dictionary<道宝Type, 语言Key> 道宝Info多语言原文 = new Dictionary<道宝Type, 语言Key>()
    {
        { 道宝Type.None, new 语言Key(){ 简体中文="无", 繁体中文="無", 英文="None", 日文="なし", 韩文="없음", 泰文="ไม่มี" } },
        { 道宝Type.山河社稷图, new 语言Key(){ 简体中文="内含山川河流，可困锁万物生灵，演化真实世界，变化无穷。", 繁体中文="內含山川河流，可困鎖萬物生靈，演化真實世界，變化無窮。", 英文="Contains mountains and rivers, can imprison all living beings, and evolve into a real world with endless transformations.", 日文="山川河川を内蔵し、万物の生霊を閉じ込め、真実の世界を化生する。変化は無窮。", 韩文="산과 강을 품고 있으며 만물 생령을 가두고 진실한 세계를 연출할 수 있는 무한한 변화의 보물", 泰文="ภายในมีภูเขาและแม่น้ำ สามารถกักขังสรรพสัตว์และแปรเป็นภพแห่งความจริงได้อย่างไม่มีที่สิ้นสุด" } },
        { 道宝Type.七宝妙树, new 语言Key(){ 简体中文="准提道人证道至宝，七色神光无物不刷，可落尽天下法宝。", 繁体中文="準提道人證道至寶，七色神光無物不刷，可落盡天下法寶。", 英文="Zhunti Daoist's enlightenment treasure; its seven-colored divine light can sweep away anything and disarm all magical treasures under heaven.", 日文="准提道人の証道至寶。七色の神光はあらゆるものを払い、天下の法宝をことごとく落とす。", 韩文="준제도인의 증도지보. 칠색 신광은 닿지 못하는 것이 없으며 천하의 모든 법보를 떨어뜨릴 수 있다", 泰文="สมบัติแห่งการบรรลุธรรมของจุนทิ แสงเทพเจ็ดสีกวาดได้ทุกสิ่งและทำให้สมบัติเวททั้งปวงร่วงหล่น" } },
        { 道宝Type.天书, new 语言Key(){ 简体中文="即封神榜，可敕封天地神祇，定三界神位秩序，掌天庭运转。", 繁体中文="即封神榜，可敕封天地神祇，定三界神位秩序，掌天庭運轉。", 英文="The Investiture of the Gods; confers divine titles, establishes the order of the Three Realms, and governs the Heavenly Court.", 日文="すなわち封神榜。天地の神祇を封じ、三界の神位の秩序を定め、天庭の運行を司る。", 韩文="봉신방으로, 천지 신기를 칙봉하고 삼계 신위의 질서를 정하며 천정의 운행을 관장한다", 泰文="คือหอประกาศเทพ ประทานตำแหน่งเทพแห่งฟ้าดิน กำหนดระเบียบสามภพ และควบคุมการดำเนินของแดนสวรรค์" } },
        { 道宝Type.地书, new 语言Key(){ 简体中文="大地胎膜所化，可掌山河地脉，防御无双，立于大地便不败。", 繁体中文="大地胎膜所化，可掌山河地脈，防禦無雙，立於大地便不敗。", 英文="Formed from the membrane of the earth; commands mountains and ley lines, grants unmatched defense, and is invincible while upon the earth.", 日文="大地の胎膜から化生し、山河と地脈を司る。防御は無双で、大地に立つ限り不敗。", 韩文="대지의 태막이 변하여 이루어졌으며 산하와 지맥을 관장한다. 방어가 무쌍하고 대지 위에 서면 패하지 않는다", 泰文="เกิดจากเยื่อหุ้มแผ่นดิน ควบคุมภูเขาและเส้นพลังบาดาล ป้องกันไร้เทียมทาน และไร้พ่ายเมื่อยืนบนพื้นดิน" } },
        { 道宝Type.弑神枪, new 语言Key(){ 简体中文="洪荒凶煞第一杀器，专克神魔金仙，锋芒过处神魂俱灭。", 繁体中文="洪荒兇煞第一殺器，專剋神魔金仙，鋒芒過處神魂俱滅。", 英文="The foremost killing weapon of Primordial Chaos, bane of gods, demons, and golden immortals; its edge annihilates souls.", 日文="洪荒第一の凶悪な殺器。神魔や金仙を専ら克ち、その切っ先が過ぎれば神魂も消滅する。", 韩文="홍황 제일의 흉살 병기로 신마와 금선을 극복하며, 창날이 지나는 곳의 신혼을 모두 소멸시킨다", 泰文="อาวุธสังหารอันดับหนึ่งแห่งหุนดุน ต้านเทพปีศาจและเซียนทอง คมหอกผ่านไปวิญญาณย่อมดับสูญ" } },
        { 道宝Type.冥书, new 语言Key(){ 简体中文="即生死簿，掌幽冥众生寿元生死，断六道轮回因果报应。", 繁体中文="即生死簿，掌幽冥眾生壽元生死，斷六道輪迴因果報應。", 英文="The Book of Life and Death; governs mortal lifespans in the netherworld and judges karma through the Six Paths of Reincarnation.", 日文="すなわち生死簿。幽冥の衆生の寿命と生死を司り、六道輪廻の因果応報を断ずる。", 韩文="생사부로, 유명 중생의 수명과 생사를 관장하고 육도윤회의 인과응보를 판단한다", 泰文="คือบัญชีชีวิตและความตาย กำหนดอายุไขของสัตว์ยมโลกและตัดสินกรรมในหกภพ" } },
        { 道宝Type.定海神珠, new 语言Key(){ 简体中文="可定四海之水，化为二十四诸天世界，珠光一照群魔伏。", 繁体中文="可定四海之水，化為二十四諸天世界，珠光一照群魔伏。", 英文="Calms the four seas and forms the Twenty-Four Celestial Realms; demons submit beneath its radiant light.", 日文="四海の水を鎮め、二十四诸天の世界を化生する。珠光が照らせば群魔も屈服する。", 韩文="사해의 물을 진정시키고 이십사제천 세계로 변하며, 주광이 비추면 마물들이 굴복한다", 泰文="สงบน้ำทั้งสี่มหาสมุทรและแปรเป็นยี่สิบสี่สวรรค์ รัศมีไข่มุกทำให้เหล่ามารยอมจำนน" } },
        { 道宝Type.河图洛书, new 语言Key(){ 简体中文="伏羲推演天机之宝，包罗星象地理，万物变化尽在其中。", 繁体中文="伏羲推演天機之寶，包羅星象地理，萬物變化盡在其中。", 英文="Fuxi's treasure for divining heavenly secrets, encompassing astronomy, geography, and every transformation of all things.", 日文="伏羲が天机を推演した宝。星象と地理を包み、万物の変化をすべて内包する。", 韩文="복희가 천기를 추연한 보물로 성상과 지리를 아우르며 만물의 변화가 모두 담겨 있다", 泰文="สมบัติของฝูซีสำหรับคำนวณลิขิตสวรรค์ ครอบคลุมดาราศาสตร์ ภูมิศาสตร์ และการเปลี่ยนแปลงของสรรพสิ่ง" } },
        { 道宝Type.翻天印, new 语言Key(){ 简体中文="元始天尊以半截不周山所炼，一击之下山崩地裂，势不可挡。", 繁体中文="元始天尊以半截不周山所煉，一擊之下山崩地裂，勢不可擋。", 英文="Refined by Yuanshi Tianzun from half of Mount Buzhou; one strike shatters mountains and rends the earth with unstoppable force.", 日文="元始天尊が不周山の半分で錬成。一撃で山は崩れ地は裂け、その勢いは誰にも止められない。", 韩文="원시천존이 부주산의 절반으로 제련했다. 일격에 산이 무너지고 땅이 갈라지며 그 기세를 막을 수 없다", 泰文="หยวนซื่อเทียนจุนหลอมจากภูผู่โจวครึ่งลูก หนึ่งตราฟาดภูเขาแตกแผ่นดินแยก ไร้สิ่งใดต้าน" } },
        { 道宝Type.紫金葫芦, new 语言Key(){ 简体中文="太上老君盛丹之物，呼名应声即收，任你神通广大也难逃。", 繁体中文="太上老君盛丹之物，呼名應聲即收，任你神通廣大也難逃。", 英文="Taishang Laojun's elixir vessel; call a name and it draws in whoever answers, leaving no escape despite their powers.", 日文="太上老君の丹薬入れ。名を呼び応えた者を吸い込み、どれほど神通があっても逃れられない。", 韩文="태상노군의 단약 그릇. 이름을 부르고 대답하면 빨려 들어가며 아무리 신통해도 벗어날 수 없다", 泰文="ภาชนะใส่ยาของไท่ซ่างเหล่าจวิน เรียกชื่อแล้วผู้ตอบจะถูกดูดเข้าไป ต่อให้มีวิทยายุทธ์ก็หนีไม่พ้น" } },
        { 道宝Type.金蛟剪, new 语言Key(){ 简体中文="两条金蛟所化，剪断世间一切法器，锋芒锐利无可匹敌。", 繁体中文="兩條金蛟所化，剪斷世間一切法器，鋒芒銳利無可匹敵。", 英文="Formed from two golden flood dragons; cuts through any weapon in existence with peerless sharpness.", 日文="二匹の金蛟が化生した宝。世のあらゆる法器を切り断ち、その鋭さは並ぶ者がない。", 韩文="두 마리 금교가 변한 보물로 세상 모든 법기를 잘라내며 그 날카로움은 필적할 자가 없다", 泰文="แปรจากมังกรเจียวทองสองตัว ตัดขาดเครื่องวิเศษทุกชนิด คมกริบไร้ผู้เทียบ" } },
        { 道宝Type.斩仙飞刀, new 语言Key(){ 简体中文="陆压道君压箱至宝，斩仙杀佛只需一声，出手必中毫无虚发。", 繁体中文="陸壓道君壓箱至寶，斬仙殺佛只需一聲，出手必中毫無虛發。", 英文="Daoist Luya's ultimate treasure; one command slays immortals and Buddhas, and every throw strikes without fail.", 日文="陸圧道君の切り札。一声で仙も仏も斬り、放てば必ず的中して外さない。", 韩文="육압도군의 최후의 보물. 한 번 명령하면 선불을 베고, 던지면 반드시 명중한다", 泰文="สมบัติลับของลู่ยา คำสั่งเดียวสังหารเซียนและพระพุทธ โยนครั้งใดย่อมโดนไม่มีพลาด" } },
        { 道宝Type.五色神光, new 语言Key(){ 简体中文="孔宣本命神通，五行之内无物不刷，圣人之下一刷即擒。", 繁体中文="孔宣本命神通，五行之內無物不刷，聖人之下一刷即擒。", 英文="Kong Xuan's innate divine ability; sweeps away anything within the Five Elements and captures all below sainthood.", 日文="孔宣の本命神通。五行内のあらゆるものを払い、聖人未満なら一掃で捕らえる。", 韩文="공선의 본명 신통. 오행 안의 모든 것을 쓸어내고 성인 미만은 한 번에 사로잡는다", 泰文="วิชาเทพประจำชาติของคงเสวียน กวาดทุกสิ่งในห้าธาตุ และจับผู้ที่ยังไม่เป็นเซียนสูงสุดได้ในคราเดียว" } },
        { 道宝Type.宝莲灯, new 语言Key(){ 简体中文="女娲娘娘赐予三圣母，圣光护体辟万邪，明灯照处妖魔退散。", 繁体中文="女媧娘娘賜予三聖母，聖光護體辟萬邪，明燈照處妖魔退散。", 英文="Gifted by Nüwa to the Third Holy Mother; its holy light repels evil and scatters demons wherever it shines.", 日文="女媧娘娘が三聖母に授けた宝。聖光は万邪を退け、灯の光に妖魔は散り逃げる。", 韩文="여와가 삼성모에게 하사한 보물. 성광이 사악함을 물리치고 등불이 비추는 곳의 요마를 흩어지게 한다", 泰文="หนี่วาประทานแด่เซิ่งหมู่องค์สาม แสงศักดิ์สิทธิ์ป้องกันและขจรมาร โคมส่องไปยุทธ์ปีศาจย่อมสลาย" } },
        { 道宝Type.落宝金钱, new 语言Key(){ 简体中文="先天灵宝，专落天下法宝兵器，任凭至宝遇之亦坠地失灵。", 繁体中文="先天靈寶，專落天下法寶兵器，任憑至寶遇之亦墜地失靈。", 英文="An innate spirit treasure that knocks down magical weapons; even supreme treasures fall powerless before it.", 日文="先天霊宝。天下の法宝や兵器を落とし、至寶でさえ地に落ちて力を失う。", 韩文="천하의 법보와 병기를 떨어뜨리는 선천령보로, 지보라도 만나면 땅에 떨어져 효력을 잃는다", 泰文="สมบัติวิญญาณล่วงกำเนิดที่ทำให้อาวุธเวทร่วงหล่น แม้สมบัติสูงสุดก็ตกดินและสูญพลัง" } },
        { 道宝Type.先天五方旗, new 语言Key(){ 简体中文="青黄赤白黑五旗镇守五方，攻防兼备，布阵可定洪荒地水火风。", 繁体中文="青黃赤白黑五旗鎮守五方，攻防兼備，布陣可定洪荒地水火風。", 英文="Five banners of azure, yellow, red, white, and black guard the five directions; equally suited to attack and defense, their formation stabilizes earth, water, fire, and wind.", 日文="青黄赤白黒の五旗が五方を鎮守。攻守に優れ、陣を敷けば洪荒の地水火風を鎮める。", 韩文="청황적백흑 오기가 오방을 진수하며 공수를 겸비하고, 진을 치면 홍황의 지수화풍을 안정시킨다", 泰文="ธงเขียว เหลือง แดง ขาว ดำ ปกป้องห้าทิศ ทั้งรุกและรับ จัดค่ายได้สงบธาตุดินน้ำไฟลมแห่งหุนดุน" } },
        { 道宝Type.混沌青莲, new 语言Key(){ 简体中文="创世之初第一莲，孕育盘古大神，万莲之祖，混沌本源所化。", 繁体中文="創世之初第一蓮，孕育盤古大神，萬蓮之祖，混沌本源所化。", 英文="The first lotus at creation and progenitor of all lotuses, born from the origin of chaos and bearing the great god Pangu.", 日文="創世の最初の蓮にして盤古大神を孕んだ万蓮の祖。混沌の本源から化生した。", 韩文="창세 초기의 첫 연꽃이자 반고대신을 품은 만연의 조상으로 혼돈의 본원에서 변화했다", 泰文="บัวดอกแรกแห่งการสร้างโลกและบรรพบุรุษของบัวทั้งปวง ก่อกำเนิดจากต้นกำเนิดหุนดุนและให้กำเนิดเทพผันกู่" } },
        { 道宝Type.造化玉碟, new 语言Key(){ 简体中文="鸿钧道祖执掌之物，蕴含天地造化玄机，主掌天道法则运行。", 繁体中文="鴻鈞道祖執掌之物，蘊含天地造化玄機，主掌天道法則運行。", 英文="Held by Dao Ancestor Hongjun; contains the mysteries of creation and governs the laws of the Heavenly Dao.", 日文="鴻鈞道祖の所持する宝。天地造化の玄妙を秘め、天道法則の運行を司る。", 韩文="홍균도조가 지닌 보물로 천지 조화의 오묘함을 담고 천도 법칙의 운행을 주관한다", 泰文="สมบัติของปฐมบรรพชนหงจวิ้น บรรจุความลับแห่งการก่อกำเนิดฟ้าดินและควบคุมกฎแห่งเต๋าสวรรค์" } },
        { 道宝Type.混沌珠, new 语言Key(){ 简体中文="内含完整混沌世界，可定地水火风，重开天地，自成宇宙乾坤。", 繁体中文="內含完整混沌世界，可定地水火風，重開天地，自成宇宙乾坤。", 英文="Contains a complete chaotic world; stabilizes earth, water, fire, and wind, and can recreate heaven and earth as a universe of its own.", 日文="完全な混沌世界を内蔵し、地水火風を鎮めて天地を再開し、独自の宇宙乾坤を成す。", 韩文="완전한 혼돈 세계를 품고 지수화풍을 안정시키며 천지를 다시 열고 스스로 우주를 이룬다", 泰文="ภายในมีภพหุนดุนสมบูรณ์ สงบดินน้ำไฟลม สร้างฟ้าดินใหม่ และเป็นเอกจักรวาลของตนเอง" } },
        { 道宝Type.开天斧, new 语言Key(){ 简体中文="盘古开天辟地之神器，一斧破开混沌鸿蒙，奠定洪荒根基。", 繁体中文="盤古開天闢地之神器，一斧破開混沌鴻蒙，奠定洪荒根基。", 英文="Pangu's divine axe that split heaven and earth, breaking through primordial chaos and laying the foundation of the Great Wilderness.", 日文="盤古が開天闢地に用いた神器。一斧で混沌鴻蒙を切り開き、洪荒の基盤を築いた。", 韩文="반고가 개천벽지에 사용한 신기로, 한 번의 도끼질로 혼돈홍몽을 가르고 홍황의 근간을 세웠다", 泰文="ขวานเทพที่ผันกู่ใช้แยกฟ้าดิน ผ่าความว่างเปล่าหุนดุนและวางรากฐานแดนหงหวง" } },
        { 道宝Type.盘古幡, new 语言Key(){ 简体中文="盘古三宝之一，撕裂混沌开天辟地，攻击至宝威震洪荒万古。", 繁体中文="盤古三寶之一，撕裂混沌開天闢地，攻擊至寶威震洪荒萬古。", 英文="One of Pangu's Three Treasures; tears chaos to create heaven and earth, its supreme offensive might shaking the ages.", 日文="盤古三宝の一つ。混沌を裂いて開天闢地を成す攻撃至寶で、その威は万古の洪荒を震わせる。", 韩文="반고삼보 중 하나로 혼돈을 찢고 천지를 개벽하는 공격지보이며 그 위력은 홍황만고를 뒤흔든다", 泰文="หนึ่งในสามสมบัติผันกู่ ฉีกหุนดุนสร้างฟ้าดิน พลังโจมตีสูงสุดสั่นสะเทือนหงหวงตลอดกาล" } },
        { 道宝Type.混沌钟, new 语言Key(){ 简体中文="东皇太一伴生至宝，镇压鸿蒙逆转时空，钟声响彻三十三天。", 繁体中文="東皇太一伴生至寶，鎮壓鴻蒙逆轉時空，鐘聲響徹三十三天。", 英文="Eastern Emperor Taiyi's companion treasure; suppresses primordial chaos, reverses time and space, and resounds through the Thirty-Three Heavens.", 日文="東皇太一の伴生至寶。鴻蒙を鎮圧し時空を逆転させ、鐘の音は三十三天に響き渡る。", 韩文="동황태일의 반생지보로 홍몽을 진압하고 시공을 역전시키며 종소리가 삼십삼천에 울려 퍼진다", 泰文="สมบัติคู่กำเนิดของจักรพรรดิไท่อี้ ปราบหุนดุนและย้อนกาลอวกาศ เสียงระฆังดังไปทั่วสามสิบสามชั้นฟ้า" } },
        { 道宝Type.诛仙剑, new 语言Key(){ 简体中文="诛仙四剑之首，非四圣不可破，杀伐凶威冠绝洪荒第一剑。", 繁体中文="誅仙四劍之首，非四聖不可破，殺伐兇威冠絕洪荒第一劍。", 英文="Leader of the Four Immortal-Execution Swords, unbreakable except by four sages; its murderous might ranks first in the Great Wilderness.", 日文="誅仙四剣の筆頭。四聖でなければ破れず、殺伐の凶威は洪荒随一の剣。", 韩文="주선사검의 으뜸으로 네 성인이 아니면 깰 수 없으며, 살벌한 흉위는 홍황 제일의 검이다", 泰文="ดาบหลักในสี่ดาบประหารเซียน มีเพียงสี่เซียนศักดิ์สิทธิ์จึงทำลายได้ พลังสังหารเป็นที่สุดแห่งหงหวง" } },
        { 道宝Type.戮仙剑, new 语言Key(){ 简体中文="诛仙四剑之一，杀意凛然剑气凌霄，斩仙屠魔只在瞬息之间。", 繁体中文="誅仙四劍之一，殺意凜然劍氣凌霄，斬仙屠魔只在瞬息之間。", 英文="One of the Four Immortal-Execution Swords; its chilling killing intent and soaring sword aura slay immortals and demons in an instant.", 日文="誅仙四剣の一つ。殺意は凛冽、剣気は霄に凌ぎ、仙を斬り魔を屠るのも瞬時。", 韩文="주선사검 중 하나로 살의가 서늘하고 검기가 하늘을 찌르며, 선과 마를 순식간에 베어 죽인다", 泰文="หนึ่งในสี่ดาบประหารเซียน เจตนาสังหารเย็นเยือก กระบี่พุ่งทะลุนภา ฆ่าเซียนมารในพริบตา" } },
        { 道宝Type.陷仙剑, new 语言Key(){ 简体中文="诛仙四剑之一，剑光所过陷落众生，入剑阵者神魂皆坠无间。", 繁体中文="誅仙四劍之一，劍光所過陷落眾生，入劍陣者神魂皆墜無間。", 英文="One of the Four Immortal-Execution Swords; its light ensnares all beings, casting the souls of those entering its formation into endless hell.", 日文="誅仙四剣の一つ。剣光が過ぎれば衆生を陥落させ、剣陣に入った者の神魂は無間に堕ちる。", 韩文="주선사검 중 하나로 검광이 지나는 곳의 중생을 함락시키고, 검진에 들어온 자의 신혼을 무간에 떨어뜨린다", 泰文="หนึ่งในสี่ดาบประหารเซียน แสงดาบทำให้สรรพสัตว์จมดิ่ง ผู้เข้าค่ายดาบจะตกนรกไร้ที่สิ้นสุด" } },
        { 道宝Type.绝仙剑, new 语言Key(){ 简体中文="诛仙四剑之一，绝灭一切生机，霸道剑气横扫九天十地。", 繁体中文="誅仙四劍之一，絕滅一切生機，霸道劍氣橫掃九天十地。", 英文="One of the Four Immortal-Execution Swords; extinguishes all life, its domineering aura sweeping across the Nine Heavens and Ten Lands.", 日文="誅仙四剣の一つ。あらゆる生機を絶滅させ、覇道の剣気は九天十地を薙ぎ払う。", 韩文="주선사검 중 하나로 모든 생기를 절멸시키며 패도적인 검기가 구천십지를 휩쓴다", 泰文="หนึ่งในสี่ดาบประหารเซียน ดับชีวิตทั้งปวง กระบี่ปฐพีเกรี้ยวกราดกวาดเก้าชั้นฟ้าสิบแผ่นดิน" } },
        { 道宝Type.乾坤鼎, new 语言Key(){ 简体中文="可炼化万物返本归元，定鼎一方天地乾坤，造化无穷妙用。", 繁体中文="可煉化萬物返本歸元，定鼎一方天地乾坤，造化無窮妙用。", 英文="Refines all things back to their origin and stabilizes a realm of heaven and earth, possessing boundless creative powers.", 日文="万物を錬化して本源へ帰し、一方の天地乾坤を安定させる。造化の妙は無窮。", 韩文="만물을 제련하여 본원으로 되돌리고 한쪽 천지건곤을 안정시키며 조화의 신비한 힘이 무궁하다", 泰文="หลอมสรรพสิ่งคืนสู่ต้นกำเนิดและสงบฟ้าดินเฉียนคุน พลังสร้างสรรค์ไร้ขอบเขต" } },
        { 道宝Type.菩提妙树, new 语言Key(){ 简体中文="准提道人悟道之树，静心明性万法不侵，一叶一菩提皆大道。", 繁体中文="準提道人悟道之樹，靜心明性萬法不侵，一葉一菩提皆大道。", 英文="Zhunti Daoist's tree of enlightenment; calms the mind and repels all spells, with the Great Dao within every bodhi leaf.", 日文="准提道人の悟道の樹。心を静め性を明らかにし万法を侵さず、一葉一菩提すべてに大道がある。", 韩文="준제도인의 오도수. 마음을 고요히 하고 만법을 물리치며, 보리 잎 하나하나에 대도가 깃들어 있다", 泰文="ต้นโพธิ์แห่งการตรัสรู้ของจุนทิ สงบจิตและต้านทุกวิชา ทุกใบโพธิ์ล้วนมีมหาเต๋า" } },
        { 道宝Type.玲珑塔, new 语言Key(){ 简体中文="托塔天王李靖掌中至宝，层层镇压妖魔邪祟，威势如山不可撼。", 繁体中文="托塔天王李靖掌中至寶，層層鎮壓妖魔邪祟，威勢如山不可撼。", 英文="Pagoda King Li Jing's treasure; every level suppresses demons and evil spirits with mountain-like, unshakable might.", 日文="托塔天王李靖の掌中至寶。層ごとに妖魔邪祟を鎮圧し、その威は山のごとく揺るがない。", 韩文="탑탑천왕 이정의 장중지보로 층마다 요마와 사귀를 진압하며 산처럼 흔들리지 않는 위세를 지닌다", 泰文="สมบัติในมือหลี่จิงราชาแบกเจดีย์ แต่ละชั้นปราบปีศาจมาร พลังมั่นคงดุจภูเขา" } },
        { 道宝Type.炼妖壶, new 语言Key(){ 简体中文="壶中自成天地，炼化万妖返本归元，妖族闻之无不胆寒。", 繁体中文="壺中自成天地，煉化萬妖返本歸元，妖族聞之無不膽寒。", 英文="Contains a world of its own, refining myriad demons back to their origin; all demonkind tremble at its name.", 日文="壺の中に天地を成し、万妖を錬化して本源へ帰す。妖族はその名を聞くだけで慄く。", 韩文="호 속에 천지를 이루고 만요를 제련하여 본원으로 되돌리며, 요족은 이름만 들어도 두려워한다", 泰文="ภายในหม้อมีฟ้าดินของตน หลอมปีศาจนับหมื่นคืนสู่ต้นกำเนิด เผ่าปีศาจได้ยินชื่อย่อมหวาดกลัว" } },
        { 道宝Type.女娲石, new 语言Key(){ 简体中文="女娲补天所遗五彩灵石，可起死回生，灵性通天蕴含造化玄奇。", 繁体中文="女媧補天所遺五彩靈石，可起死回生，靈性通天蘊含造化玄奇。", 英文="A five-colored spirit stone left from Nüwa mending the sky; can revive the dead and contains miraculous creative power.", 日文="女媧が天を補った際に残した五彩の霊石。死者を蘇らせ、造化の玄奇を秘める。", 韩文="여와가 하늘을 보수하고 남긴 오채 영석으로 죽은 자를 살리고 조화의 신비를 품고 있다", 泰文="ศิลาวิญญาณห้าสีที่หนี่วาทิ้งไว้จากการซ่อมฟ้า ชุบชีวิตคนตายและบรรจุพลังสร้างสรรค์อัศจรรย์" } },
        { 道宝Type.轩辕剑, new 语言Key(){ 简体中文="黄帝斩蚩尤之圣道神兵，人皇之剑，正气浩然斩尽天下妖邪。", 繁体中文="黃帝斬蚩尤之聖道神兵，人皇之劍，正氣浩然斬盡天下妖邪。", 英文="The sacred weapon with which the Yellow Emperor slew Chiyou; the Human Sovereign's sword, righteous and capable of eradicating all evil.", 日文="黄帝が蚩尤を斬った聖道の神兵にして人皇の剣。浩然の正気で天下の妖邪を斬り尽くす。", 韩文="황제가 치우를 벤 성도신병이자 인황의 검으로, 정기가 넘쳐 천하의 요사를 모두 벤다", 泰文="อาวุธเทพศักดิ์สิทธิ์ที่จักรพรรดิเหลืองใช้สังหารชือโหยว ดาบจักรพรรดิมนุษย์ ผ่าอธรรมทั้งปวงด้วยพลังชอบธรรม" } },
        { 道宝Type.玉净瓶, new 语言Key(){ 简体中文="观音大士持之普渡众生，甘露一滴起死回生，净水洒处万物复苏。", 繁体中文="觀音大士持之普渡眾生，甘露一滴起死回生，淨水灑處萬物復甦。", 英文="Held by Guanyin to save all beings; one drop of dew revives the dead, and its pure water restores all life.", 日文="観音大士が衆生救済に持つ宝。甘露一滴で死者を蘇らせ、浄水が注がれれば万物が甦る。", 韩文="관음대사가 중생을 제도할 때 지니는 보물로 감로 한 방울이면 죽은 자를 살리고 정수가 뿌려지면 만물이 소생한다", 泰文="กวนอิมใช้โปรดสัตว์ น้ำอมฤตหนึ่งหยดชุบชีวิตคนตาย และน้ำบริสุทธิ์ที่สาดทำให้สรรพชีวิตฟื้นคืน" } },
        { 道宝Type.照妖镜, new 语言Key(){ 简体中文="可照破一切妖魔原形，任你变化万千亦难遁形，明察秋毫之末。", 繁体中文="可照破一切妖魔原形，任你變化萬千亦難遁形，明察秋毫之末。", 英文="Reveals the true form of every demon; no transformation can escape its scrutiny, down to the finest detail.", 日文="あらゆる妖魔の正体を照らし出す。どれほど変化しても隠れられず、秋毫の末まで明察する。", 韩文="모든 요마의 본모습을 드러내며 아무리 변해도 숨을 수 없고 가장 작은 것까지 살핀다", 泰文="ส่องเปิดร่างจริงของปีศาจทุกชนิด ต่อให้แปลงกายก็หนีไม่พ้น และมองเห็นแม้รายละเอียดเล็กที่สุด" } },
        { 道宝Type.风火轮, new 语言Key(){ 简体中文="哪吒足下灵宝，脚踏风火日行万里，飞腾九天灵动非凡至极。", 繁体中文="哪吒足下靈寶，腳踏風火日行萬里，飛騰九天靈動非凡至極。", 英文="Nezha's spirit treasures beneath his feet; riding wind and fire, they travel vast distances and soar through the Nine Heavens.", 日文="哪吒の足下の霊宝。風火を踏み一日に万里を行き、九天を飛翔する。", 韩文="나타가 발밑에 신는 영보로 풍화를 밟고 하루에 만 리를 가며 구천을 자유롭게 날아다닌다", 泰文="สมบัติวิญญาณใต้ฝ่าเท้านาจา เหยียบลมไฟเดินทางหมื่นลี้ต่อวัน และโบยบินผ่านเก้าชั้นฟ้า" } },
        { 道宝Type.如意金箍棒, new 语言Key(){ 简体中文="大禹定海神针，可大可小随心如意，齐天大圣横扫九天之兵。", 繁体中文="大禹定海神針，可大可小隨心如意，齊天大聖橫掃九天之兵。", 英文="Yu the Great's Sea-Calming Needle; changes size at will and became the Monkey King's weapon for sweeping the Nine Heavens.", 日文="大禹の定海神針。大小自在で、斉天大聖が九天を薙ぎ払った兵器。", 韩文="대우의 정해신침으로 크고 작아짐이 자유로우며, 제천대성이 구천을 휩쓸 때 사용한 병기다", 泰文="เข็มสงบทะเลของต้าอวี่ ขยายหดได้ตามใจ และเป็นอาวุธของเทพวานรผู้เทียบสวรรค์กวาดเก้าชั้นฟ้า" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<道宝Type, string>> 多语言道宝Info缓存
        = new Dictionary<语言Type, Dictionary<道宝Type, string>>();

    /// <summary>道宝介绍：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<道宝Type, string> 多语言道宝InfoDic
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 道宝InfoDic;
            if (!多语言道宝Info缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<道宝Type, string>();
                foreach (var kv in 道宝InfoDic)
                    dict[kv.Key] = 道宝Info多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言道宝Info缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<道宝Type, string> 道宝InfoDic = new Dictionary<道宝Type, string>()
    {
        { 道宝Type.None, "无" },
        { 道宝Type.山河社稷图, "内含山川河流，可困锁万物生灵，演化真实世界，变化无穷。" },
        { 道宝Type.七宝妙树, "准提道人证道至宝，七色神光无物不刷，可落尽天下法宝。" },
        { 道宝Type.天书, "即封神榜，可敕封天地神祇，定三界神位秩序，掌天庭运转。" },
        { 道宝Type.地书, "大地胎膜所化，可掌山河地脉，防御无双，立于大地便不败。" },
        { 道宝Type.弑神枪, "洪荒凶煞第一杀器，专克神魔金仙，锋芒过处神魂俱灭。" },
        { 道宝Type.冥书, "即生死簿，掌幽冥众生寿元生死，断六道轮回因果报应。" },
        { 道宝Type.定海神珠, "可定四海之水，化为二十四诸天世界，珠光一照群魔伏。" },
        { 道宝Type.河图洛书, "伏羲推演天机之宝，包罗星象地理，万物变化尽在其中。" },
    
        { 道宝Type.翻天印, "元始天尊以半截不周山所炼，一击之下山崩地裂，势不可挡。" },
        { 道宝Type.紫金葫芦, "太上老君盛丹之物，呼名应声即收，任你神通广大也难逃。" },
        { 道宝Type.金蛟剪, "两条金蛟所化，剪断世间一切法器，锋芒锐利无可匹敌。" },
        { 道宝Type.斩仙飞刀, "陆压道君压箱至宝，斩仙杀佛只需一声，出手必中毫无虚发。" },
        { 道宝Type.五色神光, "孔宣本命神通，五行之内无物不刷，圣人之下一刷即擒。" },
        { 道宝Type.宝莲灯, "女娲娘娘赐予三圣母，圣光护体辟万邪，明灯照处妖魔退散。" },
        { 道宝Type.落宝金钱, "先天灵宝，专落天下法宝兵器，任凭至宝遇之亦坠地失灵。" },
        { 道宝Type.先天五方旗, "青黄赤白黑五旗镇守五方，攻防兼备，布阵可定洪荒地水火风。" },
    
        { 道宝Type.混沌青莲, "创世之初第一莲，孕育盘古大神，万莲之祖，混沌本源所化。" },
        { 道宝Type.造化玉碟, "鸿钧道祖执掌之物，蕴含天地造化玄机，主掌天道法则运行。" },
        { 道宝Type.混沌珠, "内含完整混沌世界，可定地水火风，重开天地，自成宇宙乾坤。" },
        { 道宝Type.开天斧, "盘古开天辟地之神器，一斧破开混沌鸿蒙，奠定洪荒根基。" },
    
        { 道宝Type.盘古幡, "盘古三宝之一，撕裂混沌开天辟地，攻击至宝威震洪荒万古。" },
        { 道宝Type.混沌钟, "东皇太一伴生至宝，镇压鸿蒙逆转时空，钟声响彻三十三天。" },
        { 道宝Type.诛仙剑, "诛仙四剑之首，非四圣不可破，杀伐凶威冠绝洪荒第一剑。" },
        { 道宝Type.戮仙剑, "诛仙四剑之一，杀意凛然剑气凌霄，斩仙屠魔只在瞬息之间。" },
        { 道宝Type.陷仙剑, "诛仙四剑之一，剑光所过陷落众生，入剑阵者神魂皆坠无间。" },
        { 道宝Type.绝仙剑, "诛仙四剑之一，绝灭一切生机，霸道剑气横扫九天十地。" },
        { 道宝Type.乾坤鼎, "可炼化万物返本归元，定鼎一方天地乾坤，造化无穷妙用。" },
        { 道宝Type.菩提妙树, "准提道人悟道之树，静心明性万法不侵，一叶一菩提皆大道。" },
    
        { 道宝Type.玲珑塔, "托塔天王李靖掌中至宝，层层镇压妖魔邪祟，威势如山不可撼。" },
        { 道宝Type.炼妖壶, "壶中自成天地，炼化万妖返本归元，妖族闻之无不胆寒。" },
        { 道宝Type.女娲石, "女娲补天所遗五彩灵石，可起死回生，灵性通天蕴含造化玄奇。" },
        { 道宝Type.轩辕剑, "黄帝斩蚩尤之圣道神兵，人皇之剑，正气浩然斩尽天下妖邪。" },
        { 道宝Type.玉净瓶, "观音大士持之普渡众生，甘露一滴起死回生，净水洒处万物复苏。" },
        { 道宝Type.照妖镜, "可照破一切妖魔原形，任你变化万千亦难遁形，明察秋毫之末。" },
        { 道宝Type.风火轮, "哪吒足下灵宝，脚踏风火日行万里，飞腾九天灵动非凡至极。" },
        { 道宝Type.如意金箍棒, "大禹定海神针，可大可小随心如意，齐天大圣横扫九天之兵。" },
    };
    public static float 羁绊黑暗伤害增幅 => Get羁绊Level(羁绊Type.翻海断岳) * 2;
    public static float 羁绊火焰伤害增幅 => Get羁绊Level(羁绊Type.五方照落) * 2;
    public static float 羁绊雷电伤害增幅 => Get羁绊Level(羁绊Type.照落金莲) * 2;
    public static float 羁绊物理伤害增幅 => Get羁绊Level(羁绊Type.五行飞仙斩) * 2;
    public static float 羁绊冰霜伤害增幅 => Get羁绊Level(羁绊Type.紫金断岳) * 2;
    
    public static float 羁绊法师伤害增幅 => Get羁绊Level(羁绊Type.天地人) * 2;
    public static float 羁绊战士伤害增幅 => Get羁绊Level(羁绊Type.弑神定海) * 2;
    public static float 羁绊射手伤害增幅 => Get羁绊Level(羁绊Type.山河七宝) * 2;
    
    public static float 羁绊暴击率 => Get羁绊Level(羁绊Type.造化乾坤) * 1;
    public static float 羁绊伤害减免 => Get羁绊Level(羁绊Type.圣德光辉) * 2;
    public static float 羁绊最终伤害 => Get羁绊Level(羁绊Type.菩提风火) * 2;
    
    public static float 羁绊灵气 => Get羁绊Level(羁绊Type.开天辟地) * 10;
    public static float 羁绊功德 => Get羁绊Level(羁绊Type.诛仙剑阵) * 1;
    
    public static float 羁绊寻宝速度=> Get羁绊Level(羁绊Type.混沌归元) * 1;

    private static readonly Dictionary<羁绊Type, 语言Key> 羁绊名多语言原文 = new Dictionary<羁绊Type, 语言Key>()
    {
        { 羁绊Type.翻海断岳, new 语言Key(){ 简体中文="翻海断岳", 繁体中文="翻海斷嶽", 英文="Sea-Overturning Mountain Breaker", 日文="翻海断岳", 韩文="번해단악", 泰文="พลิกทะเลตัดภู" } },
        { 羁绊Type.五行飞仙斩, new 语言Key(){ 简体中文="五行飞仙斩", 繁体中文="五行飛仙斬", 英文="Five Elements Flying Immortal Slash", 日文="五行飛仙斬", 韩文="오행비선참", 泰文="ฟันเซียนห้าธาตุ" } },
        { 羁绊Type.照落金莲, new 语言Key(){ 简体中文="照落金莲", 繁体中文="照落金蓮", 英文="Radiant Golden Lotus", 日文="照落金蓮", 韩文="조락금련", 泰文="บัวทองสาดส่อง" } },
        { 羁绊Type.紫金断岳, new 语言Key(){ 简体中文="紫金断岳", 繁体中文="紫金斷嶽", 英文="Purple-Gold Mountain Breaker", 日文="紫金断岳", 韩文="자금단악", 泰文="ทองม่วงตัดภู" } },
        { 羁绊Type.五方照落, new 语言Key(){ 简体中文="五方照落", 繁体中文="五方照落", 英文="Five-Direction Radiance", 日文="五方照落", 韩文="오방조락", 泰文="ห้าทิศสาดส่อง" } },
        { 羁绊Type.天地人, new 语言Key(){ 简体中文="天地人三书", 繁体中文="天地人三書", 英文="Three Books of Heaven, Earth, and Humanity", 日文="天地人三書", 韩文="천지인삼서", 泰文="สามคัมภีร์ฟ้าดินมนุษย์" } },
        { 羁绊Type.山河七宝, new 语言Key(){ 简体中文="山河七宝", 繁体中文="山河七寶", 英文="Seven Treasures of Mountains and Rivers", 日文="山河七宝", 韩文="산하칠보", 泰文="เจ็ดสมบัติภูผาสายน้ำ" } },
        { 羁绊Type.弑神定海, new 语言Key(){ 简体中文="弑神定海", 繁体中文="弒神定海", 英文="God-Slaying Sea Calming", 日文="弑神定海", 韩文="시신정해", 泰文="สังหารเทพสงบทะเล" } },
        { 羁绊Type.圣德光辉, new 语言Key(){ 简体中文="圣德光辉", 繁体中文="聖德光輝", 英文="Radiance of Sacred Virtue", 日文="聖徳光輝", 韩文="성덕광휘", 泰文="รัศมีคุณธรรมศักดิ์สิทธิ์" } },
        { 羁绊Type.造化乾坤, new 语言Key(){ 简体中文="造化乾坤", 繁体中文="造化乾坤", 英文="Creation of Heaven and Earth", 日文="造化乾坤", 韩文="조화건곤", 泰文="ก่อกำเนิดเฉียนคุน" } },
        { 羁绊Type.菩提风火, new 语言Key(){ 简体中文="菩提风火", 繁体中文="菩提風火", 英文="Bodhi Wind and Fire", 日文="菩提風火", 韩文="보리풍화", 泰文="โพธิ์ลมและไฟ" } },
        { 羁绊Type.诛仙剑阵, new 语言Key(){ 简体中文="诛仙剑阵", 繁体中文="誅仙劍陣", 英文="Immortal-Execution Sword Formation", 日文="誅仙剣陣", 韩文="주선검진", 泰文="ค่ายดาบประหารเซียน" } },
        { 羁绊Type.开天辟地, new 语言Key(){ 简体中文="开天辟地", 繁体中文="開天闢地", 英文="Splitting Heaven and Earth", 日文="開天闢地", 韩文="개천벽지", 泰文="แยกฟ้าสร้างดิน" } },
        { 羁绊Type.混沌归元, new 语言Key(){ 简体中文="混沌归元", 繁体中文="混沌歸元", 英文="Chaos Returning to Origin", 日文="混沌帰元", 韩文="혼돈귀원", 泰文="หุนดุนคืนต้นกำเนิด" } },
    };

    private static readonly Dictionary<羁绊Type, 语言Key> 羁绊介绍多语言原文 = new Dictionary<羁绊Type, 语言Key>()
    {
        { 羁绊Type.翻海断岳, new 语言Key(){ 简体中文="翻天印动山河碎，金蛟剪落因果断，五方旗镇气运长。", 繁体中文="翻天印動山河碎，金蛟剪落因果斷，五方旗鎮氣運長。", 英文="The Heaven-Overturning Seal shatters mountains and rivers, the Golden Flood-Dragon Scissors sever karma, and the Five-Direction Banners preserve fortune.", 日文="翻天印が山河を砕き、金蛟剪が因果を断ち、五方旗が気運を長く鎮める。", 韩文="번천인이 산하를 부수고 금교전이 인과를 끊으며 오방기가 기운을 오래 진수한다", 泰文="ตราพลิกฟ้าทำลายภูผาสายน้ำ กรรไกรมังกรเจียวทองตัดกรรม และธงห้าทิศปกป้องโชคชะตายั่งยืน" } },
        { 羁绊Type.五行飞仙斩, new 语言Key(){ 简体中文="五色神光刷万法，斩仙飞刀取首级，紫金葫芦纳乾坤。", 繁体中文="五色神光刷萬法，斬仙飛刀取首級，紫金葫蘆納乾坤。", 英文="Five-Colored Divine Light sweeps all magic, the Immortal-Slaying Flying Knife takes heads, and the Purple-Gold Gourd contains heaven and earth.", 日文="五色神光が万法を払い、斬仙飛刀が首級を取り、紫金瓢箪が乾坤を収める。", 韩文="오색신광이 만법을 쓸고 참선비도가 목을 베며 자금호로가 건곤을 담는다", 泰文="แสงเทพห้าสีกวาดทุกวิชา มีดบินสังหารเซียนเก็บศีรษะ และน้ำเต้าทองม่วงกักเฉียนคุน" } },
        { 羁绊Type.照落金莲, new 语言Key(){ 简体中文="宝莲灯照破三千迷障，落宝金钱落尽万般法宝，照妖镜显诸邪原形。", 繁体中文="寶蓮燈照破三千迷障，落寶金錢落盡萬般法寶，照妖鏡顯諸邪原形。", 英文="The Lotus Lantern dispels countless illusions, the Treasure-Felling Golden Coin disarms all treasures, and the Demon-Revealing Mirror exposes evil forms.", 日文="宝蓮灯が三千の迷いを照らし破り、落宝金銭が万般の法宝を落とし、照妖鏡が諸邪の正体を現す。", 韩文="연꽃 등불이 삼천의 미혹을 걷어내고 낙보금전이 만반의 법보를 떨어뜨리며 조요경이 사악한 존재의 본모습을 드러낸다", 泰文="โคมบัวอัญมณีสลายภาพลวงนับพัน เหรียญทองปลดสมบัติทั้งปวง และกระจกส่องปีศาจเปิดร่างจริงแห่งมาร" } },
        { 羁绊Type.紫金断岳, new 语言Key(){ 简体中文="紫金葫芦吞天纳地，金蛟剪断因果轮回，金箍棒横扫十万天兵。", 繁体中文="紫金葫蘆吞天納地，金蛟剪斷因果輪迴，金箍棒橫掃十萬天兵。", 英文="The Purple-Gold Gourd swallows heaven and earth, the Golden Flood-Dragon Scissors sever reincarnation, and the Golden-Hooped Staff routs a hundred thousand heavenly soldiers.", 日文="紫金瓢箪が天地を呑み込み、金蛟剪が因果輪廻を断ち、金箍棒が十万の天兵を薙ぎ払う。", 韩文="자금호로가 천지를 삼키고 금교전이 인과윤회를 끊으며 금고봉이 십만 천병을 휩쓴다", 泰文="น้ำเต้าทองม่วงกลืนฟ้าดิน กรรไกรมังกรเจียวทองตัดกรรมและเวียนว่ายตายเกิด และกระบองห่วงทองกวาดทัพสวรรค์แสนนาย" } },
        { 羁绊Type.五方照落, new 语言Key(){ 简体中文="五方旗镇守气运，照妖镜洞察诸邪，翻天印碎山河万岳。", 繁体中文="五方旗鎮守氣運，照妖鏡洞察諸邪，翻天印碎山河萬嶽。", 英文="The Five-Direction Banners guard fortune, the Demon-Revealing Mirror sees through evil, and the Heaven-Overturning Seal shatters countless mountains.", 日文="五方旗が気運を鎮守し、照妖鏡が諸邪を見通し、翻天印が山河万岳を砕く。", 韩文="오방기가 기운을 진수하고 조요경이 사악함을 꿰뚫으며 번천인이 산하와 만악을 부순다", 泰文="ธงห้าทิศปกป้องโชคชะตา กระจกส่องปีศาจทะลุทุกมาร และตราพลิกฟ้าทำลายภูผาสายน้ำนับหมื่น" } },
        { 羁绊Type.天地人, new 语言Key(){ 简体中文="天书封神定天规，地书镇岳安地脉，冥书度鬼判轮回。", 繁体中文="天書封神定天規，地書鎮嶽安地脈，冥書度鬼判輪迴。", 英文="The Heavenly Book appoints gods and sets heavenly law, the Earthly Book stabilizes mountains and ley lines, and the Netherworld Book guides ghosts and judges reincarnation.", 日文="天書が神を封じ天規を定め、地書が岳を鎮め地脈を安んじ、冥書が鬼を導き輪廻を裁く。", 韩文="천서가 신을 봉하고 천규를 정하며 지서가 산악과 지맥을 안정시키고 명서가 귀신을 인도하고 윤회를 판단한다", 泰文="คัมภีร์สวรรค์แต่งตั้งเทพและกำหนดกฎฟ้า คัมภีร์แผ่นดินสงบภูเขาเส้นพลัง และคัมภีร์ยมโลกนำวิญญาณตัดสินเวียนว่ายตายเกิด" } },
        { 羁绊Type.山河七宝, new 语言Key(){ 简体中文="山河社稷图藏万象，七宝妙树刷尽诸天法。", 繁体中文="山河社稷圖藏萬象，七寶妙樹刷盡諸天法。", 英文="The Map of Mountains, Rivers, and the Realm holds all phenomena, while the Seven-Treasure Wondrous Tree sweeps away the magic of every heaven.", 日文="山河社稷図に万象を蔵し、七宝妙樹が诸天の法を払い尽くす。", 韩文="산하사직도가 만상을 품고 칠보의 신목이 모든 하늘의 법을 쓸어낸다", 泰文="แผนที่ภูผาสายน้ำและแผ่นดินกักปรากฏการณ์ทั้งปวง และต้นอัศจรรย์เจ็ดสมบัติกวาดวิชาแห่งทุกชั้นฟ้า" } },
        { 羁绊Type.弑神定海, new 语言Key(){ 简体中文="弑神枪出鬼神惊，定海珠落四海平。", 繁体中文="弑神槍出鬼神驚，定海珠落四海平。", 英文="The God-Slaying Spear terrifies gods and ghosts, and the Sea-Calming Divine Pearl pacifies the four seas.", 日文="弑神槍が出れば鬼神も驚き、定海珠が落ちれば四海は平らぐ。", 韩文="시신창이 나타나면 귀신도 놀라고 정해신주가 떨어지면 사해가 평온해진다", 泰文="หอกสังหารเทพปรากฏ เทพมารต้องสะพรึง และไข่มุกเทพปราบทะเลทำให้สี่มหาสมุทรสงบ" } },
        { 羁绊Type.圣德光辉, new 语言Key(){ 简体中文="玲珑塔镇八方气运，轩辕剑斩九幽邪魔，女娲石补天地残缺。", 繁体中文="玲瓏塔鎮八方氣運，軒轅劍斬九幽邪魔，女媧石補天地殘缺。", 英文="The Linglong Pagoda stabilizes fortune in all directions, the Xuanyuan Sword slays demons of the Nine Netherworlds, and the Nüwa Stone mends heaven and earth.", 日文="玲瓏塔が八方の気運を鎮め、軒轅剣が九幽の邪魔を斬り、女媧石が天地の欠損を補う。", 韩文="영롱탑이 팔방의 기운을 진압하고 헌원검이 구유의 사마를 베며 여와석이 천지의 결손을 보충한다", 泰文="เจดีย์หลิงหลงสงบโชคชะตาทั้งแปดทิศ ดาบเสวียนหยวนสังหารมารเก้ายมโลก และศิลาหนี่วาซ่อมแซมฟ้าดินที่บกพร่อง" } },
        { 羁绊Type.造化乾坤, new 语言Key(){ 简体中文="炼妖壶收尽天下妖，乾坤鼎炼化万物灵，玉净瓶甘露济苍生。", 繁体中文="煉妖壺收盡天下妖，乾坤鼎煉化萬物靈，玉淨瓶甘露濟蒼生。", 英文="The Demon-Refining Pot captures every demon, the Qiankun Cauldron refines all spirits, and the Jade Purification Vase's dew saves all beings.", 日文="錬妖壺が天下の妖を収め尽くし、乾坤鼎が万物の霊を錬化し、玉浄瓶の甘露が蒼生を済度する。", 韩文="연요호가 천하의 요괴를 모두 거두고 건곤정이 만물의 영을 제련하며 옥정병의 감로가 중생을 구제한다", 泰文="หม้อหลอมปีศาจรวบปีศาจทั้งปวง หม้อเฉียนคุนหลอมวิญญาณสรรพสิ่ง และน้ำอมฤตแจกันหยกบริสุทธิ์โปรดสัตว์" } },
        { 羁绊Type.菩提风火, new 语言Key(){ 简体中文="菩提妙树悟大道，风火轮转踏九霄，河图洛书演天机。", 繁体中文="菩提妙樹悟大道，風火輪轉踏九霄，河圖洛書演天機。", 英文="The Bodhi Wondrous Tree reveals the Great Dao, the Wind Fire Wheels tread the Nine Heavens, and the River Chart and Luo Book divine heavenly secrets.", 日文="菩提妙樹で大道を悟り、風火輪が九霄を踏み、河図洛書が天机を演じる。", 韩文="보리묘수로 대도를 깨닫고 풍화륜이 구소를 밟으며 하도낙서가 천기를 연출한다", 泰文="ต้นโพธิ์อัศจรรย์เปิดเผยมหาเต๋า ล้อลมและไฟเหยียบเก้าชั้นฟ้า และแผนภาพเหอคัมภีร์ลั่วคำนวณลิขิตสวรรค์" } },
        { 羁绊Type.诛仙剑阵, new 语言Key(){ 简体中文="诛戮陷绝四剑横，非圣难破此阵门。剑气纵横三万里，一剑光寒十九洲。", 繁体中文="誅戮陷絕四劍橫，非聖難破此陣門。劍氣縱橫三萬里，一劍光寒十九洲。", 英文="The Four Swords of Execution, Slaughter, Entrapment, and Severance bar the way; none below sainthood can break this formation. Sword aura spans thirty thousand li, one chilling flash reaching nineteen continents.", 日文="誅戮陥絶の四剣が横たわり、聖人でなければこの陣門は破れない。剣気は三万里に縦横し、一剣の寒光は十九洲を震わせる。", 韩文="주륙함절 사검이 가로놓이고 성인이 아니면 이 진문을 깨기 어렵다. 검기는 삼만 리를 종횡하고 한 검의 냉광은 십구주를 얼린다", 泰文="สี่ดาบประหาร สังหาร ดัก และตัดขาดขวางทาง ผู้ไม่ใช่เซียนศักดิ์สิทธิ์ทำลายค่ายไม่ได้ กระบี่ปกคลุมสามหมื่นลี้ แสงเย็นดาบเดียวสั่นสะเทือนสิบเก้าทวีป" } },
        { 羁绊Type.开天辟地, new 语言Key(){ 简体中文="盘古幡摇动地水火风，混沌钟鸣镇洪荒万界。", 繁体中文="盤古幡搖動地水火風，混沌鐘鳴鎮洪荒萬界。", 英文="The Pangu Banner shakes earth, water, fire, and wind; the Chaos Bell resounds to suppress countless worlds of the Great Wilderness.", 日文="盤古幡が地水火風を揺るがし、混沌鐘が鳴って洪荒万界を鎮める。", 韩文="반고번이 지수화풍을 흔들고 혼돈종이 울려 홍황의 만계를 진압한다", 泰文="ธงผันกู่สั่นดินน้ำไฟลม และระฆังหุนดุนดังปราบหมื่นภพแห่งหงหวง" } },
        { 羁绊Type.混沌归元, new 语言Key(){ 简体中文="混沌青莲绽造化，玉碟天机演玄黄。混沌珠内藏宇宙，开天斧出定洪荒。", 繁体中文="混沌青蓮綻造化，玉碟天機演玄黃。混沌珠內藏宇宙，開天斧出定洪荒。", 英文="The Chaos Azure Lotus blooms with creation, the Jade Disc reveals heavenly mysteries, the Chaos Pearl holds a universe, and the Heaven-Splitting Axe stabilizes the Great Wilderness.", 日文="混沌青蓮に造化が咲き、玉碟が天机と玄黄を演じる。混沌珠に宇宙を蔵し、開天斧が出て洪荒を定める。", 韩文="혼돈청련에 조화가 피어나고 옥첩이 천기와 현황을 연출한다. 혼돈주 속에 우주를 품고 개천부가 나와 홍황을 안정시킨다", 泰文="บัวเขียวหุนดุนบานด้วยพลังก่อกำเนิด แผ่นหยกคำนวณลิขิตสวรรค์ ไข่มุกหุนดุนกักจักรวาล และขวานเปิดฟ้าสงบแดนหงหวง" } },
    };

    public static string Get多语言羁绊名(羁绊Type 羁绊Type)
    {
        if (PlayerData.S.当前语言 != 语言Type.简体中文 && 羁绊名多语言原文.TryGetValue(羁绊Type, out var key))
            return 取多语言(key);
        return 羁绊配置[羁绊Type].名称;
    }
    public static string Get多语言羁绊介绍(羁绊Type 羁绊Type)
    {
        if (PlayerData.S.当前语言 != 语言Type.简体中文 && 羁绊介绍多语言原文.TryGetValue(羁绊Type, out var key))
            return 取多语言(key);
        return 羁绊配置[羁绊Type].描述;
    }
    private static readonly Dictionary<羁绊Type, 语言Key> 羁绊效果描述多语言原文 = new Dictionary<羁绊Type, 语言Key>()
    {
        { 羁绊Type.翻海断岳, new 语言Key(){ 简体中文="每级提供3%的黑暗伤害增幅", 繁体中文="每級提供3%的黑暗傷害增幅", 英文="Provides a 3% dark damage bonus per level", 日文="レベルごとに闇ダメージ+3%", 韩文="레벨당 어둠 데미지 3% 증가", 泰文="เพิ่มความเสียหายความมืด 3% ต่อเลเวล" } },
        { 羁绊Type.五行飞仙斩, new 语言Key(){ 简体中文="每级提供3%的物理伤害增幅", 繁体中文="每級提供3%的物理傷害增幅", 英文="Provides a 3% physical damage bonus per level", 日文="レベルごとに物理ダメージ+3%", 韩文="레벨당 물리 데미지 3% 증가", 泰文="เพิ่มความเสียหายกายภาพ 3% ต่อเลเวล" } },
        { 羁绊Type.照落金莲, new 语言Key(){ 简体中文="每级提供3%的雷霆伤害增幅", 繁体中文="每級提供3%的雷霆傷害增幅", 英文="Provides a 3% lightning damage bonus per level", 日文="レベルごとに雷ダメージ+3%", 韩文="레벨당 번개 데미지 3% 증가", 泰文="เพิ่มความเสียหายสายฟ้า 3% ต่อเลเวล" } },
        { 羁绊Type.紫金断岳, new 语言Key(){ 简体中文="每级提供3%的冰霜伤害增幅", 繁体中文="每級提供3%的冰霜傷害增幅", 英文="Provides a 3% frost damage bonus per level", 日文="レベルごとに氷ダメージ+3%", 韩文="레벨당 냉기 데미지 3% 증가", 泰文="เพิ่มความเสียหายน้ำแข็ง 3% ต่อเลเวล" } },
        { 羁绊Type.五方照落, new 语言Key(){ 简体中文="每级提供3%的火焰伤害增幅", 繁体中文="每級提供3%的火焰傷害增幅", 英文="Provides a 3% fire damage bonus per level", 日文="レベルごとに炎ダメージ+3%", 韩文="레벨당 화염 데미지 3% 증가", 泰文="เพิ่มความเสียหายไฟ 3% ต่อเลเวล" } },
        { 羁绊Type.天地人, new 语言Key(){ 简体中文="每级提供3%法师伤害增幅", 繁体中文="每級提供3%法師傷害增幅", 英文="Provides a 3% mage damage bonus per level", 日文="レベルごとに魔導士ダメージ+3%", 韩文="레벨당 마법사 데미지 3% 증가", 泰文="เพิ่มความเสียหายจอมเวท 3% ต่อเลเวล" } },
        { 羁绊Type.山河七宝, new 语言Key(){ 简体中文="每级提供3%射手伤害增幅", 繁体中文="每級提供3%射手傷害增幅", 英文="Provides a 3% archer damage bonus per level", 日文="レベルごとに射手ダメージ+3%", 韩文="레벨당 사수 데미지 3% 증가", 泰文="เพิ่มความเสียหายนักธนู 3% ต่อเลเวล" } },
        { 羁绊Type.弑神定海, new 语言Key(){ 简体中文="每级提供3%战士伤害增幅", 繁体中文="每級提供3%戰士傷害增幅", 英文="Provides a 3% warrior damage bonus per level", 日文="レベルごとに戦士ダメージ+3%", 韩文="레벨당 전사 데미지 3% 증가", 泰文="เพิ่มความเสียหายนักรบ 3% ต่อเลเวล" } },
        { 羁绊Type.圣德光辉, new 语言Key(){ 简体中文="每级提供3%城墙伤害减免", 繁体中文="每級提供3%城牆傷害減免", 英文="Provides 3% wall damage reduction per level", 日文="レベルごとに城壁のダメージ軽減+3%", 韩文="레벨당 성벽 피해 감소 3% 증가", 泰文="เพิ่มการลดความเสียหายของกำแพง 3% ต่อเลเวล" } },
        { 羁绊Type.造化乾坤, new 语言Key(){ 简体中文="每级提供3%暴击率", 繁体中文="每級提供3%暴擊率", 英文="Provides 3% critical hit chance per level", 日文="レベルごとに会心発生率+3%", 韩文="레벨당 치명타 확률 3% 증가", 泰文="เพิ่มอัตราคริติคอล 3% ต่อเลเวล" } },
        { 羁绊Type.菩提风火, new 语言Key(){ 简体中文="每级提供3%最终伤害增幅", 繁体中文="每級提供3%最終傷害增幅", 英文="Provides a 3% final damage bonus per level", 日文="レベルごとに最終ダメージ+3%", 韩文="레벨당 최종 데미지 3% 증가", 泰文="เพิ่มความเสียหายสุดท้าย 3% ต่อเลเวล" } },
        { 羁绊Type.诛仙剑阵, new 语言Key(){ 简体中文="每级增加主线关卡5%功德数量", 繁体中文="每級增加主線關卡5%功德數量", 英文="Increases merit gained in main stages by 5% per level", 日文="レベルごとにメインステージの功徳獲得量+5%", 韩文="레벨당 메인 스테이지 공덕 획득량 5% 증가", 泰文="เพิ่มจำนวนคุณงามที่ได้จากด่านหลัก 5% ต่อเลเวล" } },
        { 羁绊Type.开天辟地, new 语言Key(){ 简体中文="每级增加10%跟脚", 繁体中文="每級增加主線關卡5%靈氣數量", 英文="Increases spiritual energy gained in main stages by 5% per level", 日文="レベルごとにメインステージの霊気獲得量+5%", 韩文="레벨당 메인 스테이지 영기 획득량 5% 증가", 泰文="เพิ่มจำนวนพลังวิญญาณที่ได้จากด่านหลัก 5% ต่อเลเวล" } },
        { 羁绊Type.混沌归元, new 语言Key(){ 简体中文="每级增加秘境关卡5%寻宝速度", 繁体中文="每級增加秘境關卡5%尋寶速度", 英文="Increases treasure-hunting speed in secret realms by 5% per level", 日文="レベルごとに秘境ステージの宝物探索速度+5%", 韩文="레벨당 비경 스테이지 아이템 탐색 속도 5% 증가", 泰文="เพิ่มความเร็วค้นหาสมบัติในด่านดินแดนลับ 5% ต่อเลเวล" } },
    };

    public static string Get多语言羁绊效果描述(羁绊Type 羁绊Type)
    {
        if (PlayerData.S.当前语言 != 语言Type.简体中文 && 羁绊效果描述多语言原文.TryGetValue(羁绊Type, out var key))
            return 取多语言(key);
        return 羁绊配置[羁绊Type].效果描述;
    }
     public static Dictionary<羁绊Type, 羁绊配置> 羁绊配置 = new Dictionary<羁绊Type, 羁绊配置>()
    {
         {
            羁绊Type.翻海断岳, new 羁绊配置
            {
                类型 = 羁绊Type.翻海断岳,
                品质 = 道宝Quality.后天法宝,
                名称 = "翻海断岳",
                描述 = "翻天印动山河碎，金蛟剪落因果断，五方旗镇气运长。",
                所需道宝列表 = new List<道宝Type>
                {
                    道宝Type.翻天印,
                    道宝Type.金蛟剪,
                    道宝Type.先天五方旗,
                },
                效果描述 = "每级提供3%的黑暗伤害增幅"
            }
        },
        {
            羁绊Type.五行飞仙斩, new 羁绊配置
            {
                类型 = 羁绊Type.五行飞仙斩,
                品质 = 道宝Quality.后天法宝,
                名称 = "五行飞仙斩",
                描述 = "五色神光刷万法，斩仙飞刀取首级，紫金葫芦纳乾坤。",
                所需道宝列表 = new List<道宝Type>
                {
                    道宝Type.斩仙飞刀,
                    道宝Type.五色神光,
                    道宝Type.紫金葫芦,
                },
                效果描述 = "每级提供3%的物理伤害增幅"
            }
        },
        {
            羁绊Type.照落金莲, new 羁绊配置
            {
                类型 = 羁绊Type.照落金莲,
                品质 = 道宝Quality.后天法宝,
                名称 = "照落金莲",
                描述 = "宝莲灯照破三千迷障，落宝金钱落尽万般法宝，照妖镜显诸邪原形。",
                所需道宝列表 = new List<道宝Type>
                {
                    道宝Type.宝莲灯,
                    道宝Type.落宝金钱,
                    道宝Type.照妖镜,
                },
                效果描述 = "每级提供3%的雷霆伤害增幅"
            }
        },
        {
            羁绊Type.紫金断岳, new 羁绊配置
            {
                类型 = 羁绊Type.紫金断岳,
                品质 = 道宝Quality.后天法宝,
                名称 = "紫金断岳",
                描述 = "紫金葫芦吞天纳地，金蛟剪断因果轮回，金箍棒横扫十万天兵。",
                所需道宝列表 = new List<道宝Type>
                {
                    道宝Type.紫金葫芦,
                    道宝Type.金蛟剪,
                    道宝Type.如意金箍棒,
                },
                效果描述 = "每级提供3%的冰霜伤害增幅"
            }
        },
        {
            羁绊Type.五方照落, new 羁绊配置
            {
                类型 = 羁绊Type.五方照落,
                品质 = 道宝Quality.后天法宝,
                名称 = "五方照落",
                描述 = "五方旗镇守气运，照妖镜洞察诸邪，翻天印碎山河万岳。",
                所需道宝列表 = new List<道宝Type>
                {
                    道宝Type.先天五方旗,
                    道宝Type.照妖镜,
                    道宝Type.翻天印,
                },
                效果描述 = "每级提供3%的火焰伤害增幅"
            }
        },
        
        // ==================== 先天灵宝级 ====================
        {
            羁绊Type.天地人, new 羁绊配置
            {
                类型 = 羁绊Type.天地人,
                品质 = 道宝Quality.先天灵宝,
                名称 = "天地人三书",
                描述 = "天书封神定天规，地书镇岳安地脉，冥书度鬼判轮回。",
                所需道宝列表 = new List<道宝Type>
                {
                    道宝Type.天书,
                    道宝Type.地书,
                    道宝Type.冥书,
                },
                效果描述 = "每级提供3%法师伤害增幅"
            }
        },
        {
            羁绊Type.山河七宝, new 羁绊配置
            {
                类型 = 羁绊Type.山河七宝,
                品质 = 道宝Quality.先天灵宝,
                名称 = "山河七宝",
                描述 = "山河社稷图藏万象，七宝妙树刷尽诸天法。",
                所需道宝列表 = new List<道宝Type>
                {
                    道宝Type.山河社稷图,
                    道宝Type.七宝妙树,
                },
                效果描述 = "每级提供3%射手伤害增幅"
            }
        },
        {
            羁绊Type.弑神定海, new 羁绊配置
            {
                类型 = 羁绊Type.弑神定海,
                品质 = 道宝Quality.先天灵宝,
                名称 = "弑神定海",
                描述 = "弑神枪出鬼神惊，定海珠落四海平。",
                所需道宝列表 = new List<道宝Type>
                {
                    道宝Type.弑神枪,
                    道宝Type.定海神珠,
                },
                效果描述 = "每级提供3%战士伤害增幅"
            }
        },
        
        // ==================== 功德级 ====================
        {
            羁绊Type.圣德光辉, new 羁绊配置
            {
                类型 = 羁绊Type.圣德光辉,
                品质 = 道宝Quality.功德至宝,
                名称 = "圣德光辉",
                描述 = "玲珑塔镇八方气运，轩辕剑斩九幽邪魔，女娲石补天地残缺。",
                所需道宝列表 = new List<道宝Type>
                {
                    道宝Type.玲珑塔,
                    道宝Type.轩辕剑,
                    道宝Type.女娲石,
                },
                效果描述 = "每级提供3%城墙伤害减免"
            }
        },
        {
            羁绊Type.造化乾坤, new 羁绊配置
            {
                类型 = 羁绊Type.造化乾坤,
                品质 = 道宝Quality.功德至宝,
                名称 = "造化乾坤",
                描述 = "炼妖壶收尽天下妖，乾坤鼎炼化万物灵，玉净瓶甘露济苍生。",
                所需道宝列表 = new List<道宝Type>
                {
                    道宝Type.炼妖壶,
                    道宝Type.乾坤鼎,
                    道宝Type.玉净瓶,
                },
                效果描述 = "每级提供3%暴击率"
            }
        },
        {
            羁绊Type.菩提风火, new 羁绊配置
            {
                类型 = 羁绊Type.菩提风火,
                品质 = 道宝Quality.功德至宝,
                名称 = "菩提风火",
                描述 = "菩提妙树悟大道，风火轮转踏九霄，河图洛书演天机。",
                所需道宝列表 = new List<道宝Type>
                {
                    道宝Type.菩提妙树,
                    道宝Type.风火轮,
                    道宝Type.河图洛书,
                },
                效果描述 = "每级提供3%最终伤害增幅"
            }
        },
        
        // ==================== 先天级 ====================
        {
            羁绊Type.诛仙剑阵, new 羁绊配置
            {
                类型 = 羁绊Type.诛仙剑阵,
                品质 = 道宝Quality.先天至宝,
                名称 = "诛仙剑阵",
                描述 = "诛戮陷绝四剑横，非圣难破此阵门。剑气纵横三万里，一剑光寒十九洲。",
                所需道宝列表 = new List<道宝Type>
                {
                    道宝Type.诛仙剑,
                    道宝Type.戮仙剑,
                    道宝Type.陷仙剑,
                    道宝Type.绝仙剑,
                },
                效果描述 = "每级增加主线关卡5%功德数量"
            }
        },
        {
            羁绊Type.开天辟地, new 羁绊配置
            {
                类型 = 羁绊Type.开天辟地,
                品质 = 道宝Quality.先天至宝,
                名称 = "开天辟地",
                描述 = "盘古幡摇动地水火风，混沌钟鸣镇洪荒万界。",
                所需道宝列表 = new List<道宝Type>
                {
                    道宝Type.盘古幡,
                    道宝Type.混沌钟,
                },
                效果描述 = "每级增加10%跟脚"
            }
        },
        // ==================== 混沌级 ====================
        {
            羁绊Type.混沌归元, new 羁绊配置
            {
                类型 = 羁绊Type.混沌归元,
                品质 = 道宝Quality.混沌至宝,
                名称 = "混沌归元",
                描述 = "混沌青莲绽造化，玉碟天机演玄黄。混沌珠内藏宇宙，开天斧出定洪荒。",
                所需道宝列表 = new List<道宝Type>
                {
                    道宝Type.混沌青莲,
                    道宝Type.造化玉碟,
                    道宝Type.混沌珠,
                    道宝Type.开天斧,
                },
                效果描述 = "每级增加秘境关卡5%寻宝速度"
            }
        },
    };
    private static string 取多语言(语言Key key)
    {
        if (key == null) return "";
        switch (PlayerData.S.当前语言)
        {
            case 语言Type.繁体中文: return key.繁体中文;
            case 语言Type.英文: return key.英文;
            case 语言Type.日文: return key.日文;
            case 语言Type.韩文: return key.韩文;
            case 语言Type.泰文: return key.泰文;
            default: return key.简体中文;
        }
    }

    private static readonly Dictionary<道宝Quality, 语言Key> 道宝QualityName多语言原文 = new Dictionary<道宝Quality, 语言Key>()
    {
        { 道宝Quality.混沌至宝, new 语言Key(){ 简体中文="混沌至宝", 繁体中文="混沌至寶", 英文="Chaos Supreme Treasure", 日文="混沌至寶", 韩文="혼돈지보", 泰文="สมบัติสูงสุดหุนดุน" } },
        { 道宝Quality.先天至宝, new 语言Key(){ 简体中文="先天至宝", 繁体中文="先天至寶", 英文="Innate Supreme Treasure", 日文="先天至寶", 韩文="선천지보", 泰文="สมบัติสูงสุดล่วงกำเนิด" } },
        { 道宝Quality.功德至宝, new 语言Key(){ 简体中文="功德至宝", 繁体中文="功德至寶", 英文="Merit Supreme Treasure", 日文="功徳至寶", 韩文="공덕지보", 泰文="สมบัติสูงสุดคุณงาม" } },
        { 道宝Quality.先天灵宝, new 语言Key(){ 简体中文="先天灵宝", 繁体中文="先天靈寶", 英文="Innate Spirit Treasure", 日文="先天霊宝", 韩文="선천령보", 泰文="สมบัติวิญญาณล่วงกำเนิด" } },
        { 道宝Quality.后天法宝, new 语言Key(){ 简体中文="后天法宝", 繁体中文="後天法寶", 英文="Acquired Magic Treasure", 日文="後天法宝", 韩文="후천법보", 泰文="สมบัติเวทภายหลังกำเนิด" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<道宝Quality, string>> 多语言道宝QualityName缓存
        = new Dictionary<语言Type, Dictionary<道宝Quality, string>>();

    /// <summary>道宝品质名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<道宝Quality, string> 多语言道宝QualityNameDic
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 道宝QualityNameDic;
            if (!多语言道宝QualityName缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<道宝Quality, string>();
                foreach (var kv in 道宝QualityNameDic)
                    dict[kv.Key] = 道宝QualityName多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言道宝QualityName缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<道宝Quality, string> 道宝QualityNameDic = new Dictionary<道宝Quality, string>()
    {
        { 道宝Quality.混沌至宝 ,"混沌至宝"},
        { 道宝Quality.先天至宝 ,"先天至宝"},
        { 道宝Quality.功德至宝 ,"功德至宝"},
        { 道宝Quality.先天灵宝 ,"先天灵宝"},
        { 道宝Quality.后天法宝 ,"后天法宝"},
    };
    public static int Get羁绊Level(羁绊Type type)
    {
        int value = int.MaxValue;
        foreach (var item in 道宝Config.羁绊配置[type].所需道宝列表)
        {
            if (PlayerData.S.道宝LevelDic[item] < value)
            {
                value = PlayerData.S.道宝LevelDic[item];
            }
        }

        return value;
    }

    /// <summary>羁绊每级真实生效的百分比，与上方「羁绊XX增幅」系列属性保持一致。</summary>
    public static float Get羁绊每级数值(羁绊Type type)
    {
        return type switch
        {
            羁绊Type.混沌归元 => 1,   // 羁绊寻宝速度
            羁绊Type.诛仙剑阵 => 1,   // 羁绊功德
            羁绊Type.开天辟地 => 10,  // 羁绊灵气
            羁绊Type.圣德光辉 => 2,   // 羁绊伤害减免
            羁绊Type.造化乾坤 => 1,   // 羁绊暴击率
            羁绊Type.菩提风火 => 2,   // 羁绊最终伤害
            _ => 2,                   // 其余均为 level * 2
        };
    }

    /// <summary>羁绊每级效果对应的属性名多语言 Key。</summary>
    public static int Get羁绊属性Key(羁绊Type type)
    {
        return type switch
        {
            羁绊Type.混沌归元 => 724,   // 寻宝速度
            羁绊Type.诛仙剑阵 => 723,   // 功德增幅
            羁绊Type.开天辟地 => 722,   // 灵气增幅
            羁绊Type.圣德光辉 => 709,   // 伤害减免
            羁绊Type.造化乾坤 => 289,   // 暴击率
            羁绊Type.菩提风火 => 293,   // 最终伤害
            羁绊Type.天地人 => 720,     // 法师伤害增幅
            羁绊Type.山河七宝 => 719,   // 射手伤害增幅
            羁绊Type.弑神定海 => 718,   // 战士伤害增幅
            羁绊Type.翻海断岳 => 714,   // 黑暗伤害增幅
            羁绊Type.五行飞仙斩 => 710, // 物理伤害增幅
            羁绊Type.照落金莲 => 713,   // 雷电伤害增幅
            羁绊Type.紫金断岳 => 712,   // 冰霜伤害增幅
            _ => 711,                   // 火焰伤害增幅
        };
    }

    /// <summary>羁绊当前生效的总加成 = 羁绊等级 x 每级数值。</summary>
    public static float Get羁绊当前加成(羁绊Type type)
    {
        return Get羁绊Level(type) * Get羁绊每级数值(type);
    }

    /// <summary>羁绊是否已激活：所需道宝全部解锁。</summary>
    public static bool 羁绊已激活(羁绊Type type, out int 已解锁数)
    {
        已解锁数 = 0;
        var list = 羁绊配置[type].所需道宝列表;
        foreach (var item in list)
        {
            if (PlayerData.S.道宝LevelDic[item] > 0) 已解锁数++;
        }
        return 已解锁数 == list.Count;
    }

    public static Dictionary<道宝Quality, QualityType> 道宝QualityToQuality = new Dictionary<道宝Quality, QualityType>()
    {
        { 道宝Quality.混沌至宝 ,QualityType.荒品},
        { 道宝Quality.先天至宝 ,QualityType.洪品},
        { 道宝Quality.功德至宝 ,QualityType.宙品},
        { 道宝Quality.先天灵宝 ,QualityType.宇品},
        { 道宝Quality.后天法宝 ,QualityType.天品},
    };
    
    public static Dictionary< QualityType,道宝Quality> QualityTo道宝Quality = new Dictionary<QualityType,道宝Quality>()
    {
        { QualityType.荒品,道宝Quality.混沌至宝 },
        { QualityType.洪品,道宝Quality.先天至宝},
        {  QualityType.宙品,道宝Quality.功德至宝},
        {  QualityType.宇品,道宝Quality.先天灵宝},
        {  QualityType.天品,道宝Quality.后天法宝},
    };
    private static readonly Dictionary<道宝Type, 语言Key> 道宝Name多语言原文 = new Dictionary<道宝Type, 语言Key>()
    {
        { 道宝Type.混沌青莲, new 语言Key(){ 简体中文="混沌青莲", 繁体中文="混沌青蓮", 英文="Chaos Azure Lotus", 日文="混沌青蓮", 韩文="혼돈청련", 泰文="บัวเขียวหุนดุน" } },
        { 道宝Type.造化玉碟, new 语言Key(){ 简体中文="造化玉碟", 繁体中文="造化玉碟", 英文="Jade Disc of Creation", 日文="造化玉碟", 韩文="조화옥첩", 泰文="แผ่นหยกแห่งการก่อกำเนิด" } },
        { 道宝Type.混沌珠, new 语言Key(){ 简体中文="混沌珠", 繁体中文="混沌珠", 英文="Chaos Pearl", 日文="混沌珠", 韩文="혼돈주", 泰文="ไข่มุกหุนดุน" } },
        { 道宝Type.开天斧, new 语言Key(){ 简体中文="开天斧", 繁体中文="開天斧", 英文="Heaven-Splitting Axe", 日文="開天斧", 韩文="개천부", 泰文="ขวานเปิดฟ้า" } },
        { 道宝Type.盘古幡, new 语言Key(){ 简体中文="盘古幡", 繁体中文="盤古幡", 英文="Pangu Banner", 日文="盤古幡", 韩文="반고번", 泰文="ธงผันกู่" } },
        { 道宝Type.混沌钟, new 语言Key(){ 简体中文="混沌钟", 繁体中文="混沌鐘", 英文="Chaos Bell", 日文="混沌鐘", 韩文="혼돈종", 泰文="ระฆังหุนดุน" } },
        { 道宝Type.诛仙剑, new 语言Key(){ 简体中文="诛仙剑", 繁体中文="誅仙劍", 英文="Immortal-Execution Sword", 日文="誅仙剣", 韩文="주선검", 泰文="ดาบประหารเซียน" } },
        { 道宝Type.戮仙剑, new 语言Key(){ 简体中文="戮仙剑", 繁体中文="戮仙劍", 英文="Immortal-Slaughter Sword", 日文="戮仙剣", 韩文="육선검", 泰文="ดาบสังหารเซียน" } },
        { 道宝Type.陷仙剑, new 语言Key(){ 简体中文="陷仙剑", 繁体中文="陷仙劍", 英文="Immortal-Trapping Sword", 日文="陥仙剣", 韩文="함선검", 泰文="ดาบดักเซียน" } },
        { 道宝Type.绝仙剑, new 语言Key(){ 简体中文="绝仙剑", 繁体中文="絕仙劍", 英文="Immortal-Severing Sword", 日文="絶仙剣", 韩文="절선검", 泰文="ดาบตัดขาดเซียน" } },
        { 道宝Type.玲珑塔, new 语言Key(){ 简体中文="玲珑塔", 繁体中文="玲瓏塔", 英文="Linglong Pagoda", 日文="玲瓏塔", 韩文="영롱탑", 泰文="เจดีย์หลิงหลง" } },
        { 道宝Type.轩辕剑, new 语言Key(){ 简体中文="轩辕剑", 繁体中文="軒轅劍", 英文="Xuanyuan Sword", 日文="軒轅剣", 韩文="헌원검", 泰文="ดาบเสวียนหยวน" } },
        { 道宝Type.女娲石, new 语言Key(){ 简体中文="女娲石", 繁体中文="女媧石", 英文="Nüwa Stone", 日文="女媧石", 韩文="여와석", 泰文="ศิลาหนี่วา" } },
        { 道宝Type.炼妖壶, new 语言Key(){ 简体中文="炼妖壶", 繁体中文="煉妖壺", 英文="Demon-Refining Pot", 日文="錬妖壺", 韩文="연요호", 泰文="หม้อหลอมปีศาจ" } },
        { 道宝Type.玉净瓶, new 语言Key(){ 简体中文="玉净瓶", 繁体中文="玉淨瓶", 英文="Jade Purification Vase", 日文="玉浄瓶", 韩文="옥정병", 泰文="แจกันหยกบริสุทธิ์" } },
        { 道宝Type.乾坤鼎, new 语言Key(){ 简体中文="乾坤鼎", 繁体中文="乾坤鼎", 英文="Qiankun Cauldron", 日文="乾坤鼎", 韩文="건곤정", 泰文="หม้อเฉียนคุน" } },
        { 道宝Type.菩提妙树, new 语言Key(){ 简体中文="菩提妙树", 繁体中文="菩提妙樹", 英文="Bodhi Wondrous Tree", 日文="菩提妙樹", 韩文="보리묘수", 泰文="ต้นโพธิ์อัศจรรย์" } },
        { 道宝Type.风火轮, new 语言Key(){ 简体中文="风火轮", 繁体中文="風火輪", 英文="Wind Fire Wheels", 日文="風火輪", 韩文="풍화륜", 泰文="ล้อลมและไฟ" } },
        { 道宝Type.山河社稷图, new 语言Key(){ 简体中文="山河社稷图", 繁体中文="山河社稷圖", 英文="Map of Mountains, Rivers, and the Realm", 日文="山河社稷図", 韩文="산하사직도", 泰文="แผนที่ภูผาสายน้ำและแผ่นดิน" } },
        { 道宝Type.七宝妙树, new 语言Key(){ 简体中文="七宝妙树", 繁体中文="七寶妙樹", 英文="Seven-Treasure Wondrous Tree", 日文="七宝妙樹", 韩文="칠보묘수", 泰文="ต้นอัศจรรย์เจ็ดสมบัติ" } },
        { 道宝Type.天书, new 语言Key(){ 简体中文="天书", 繁体中文="天書", 英文="Heavenly Book", 日文="天書", 韩文="천서", 泰文="คัมภีร์สวรรค์" } },
        { 道宝Type.地书, new 语言Key(){ 简体中文="地书", 繁体中文="地書", 英文="Earthly Book", 日文="地書", 韩文="지서", 泰文="คัมภีร์แผ่นดิน" } },
        { 道宝Type.冥书, new 语言Key(){ 简体中文="冥书", 繁体中文="冥書", 英文="Netherworld Book", 日文="冥書", 韩文="명서", 泰文="คัมภีร์ยมโลก" } },
        { 道宝Type.弑神枪, new 语言Key(){ 简体中文="弑神枪", 繁体中文="弑神槍", 英文="God-Slaying Spear", 日文="弑神槍", 韩文="시신창", 泰文="หอกสังหารเทพ" } },
        { 道宝Type.定海神珠, new 语言Key(){ 简体中文="定海神珠", 繁体中文="定海神珠", 英文="Sea-Calming Divine Pearl", 日文="定海神珠", 韩文="정해신주", 泰文="ไข่มุกเทพปราบทะเล" } },
        { 道宝Type.河图洛书, new 语言Key(){ 简体中文="河图洛书", 繁体中文="河圖洛書", 英文="River Chart and Luo Book", 日文="河図洛書", 韩文="하도낙서", 泰文="แผนภาพเหอและคัมภีร์ลั่ว" } },
        { 道宝Type.翻天印, new 语言Key(){ 简体中文="翻天印", 繁体中文="翻天印", 英文="Heaven-Overturning Seal", 日文="翻天印", 韩文="번천인", 泰文="ตราพลิกฟ้า" } },
        { 道宝Type.紫金葫芦, new 语言Key(){ 简体中文="紫金葫芦", 繁体中文="紫金葫蘆", 英文="Purple-Gold Gourd", 日文="紫金瓢箪", 韩文="자금호로", 泰文="น้ำเต้าทองม่วง" } },
        { 道宝Type.金蛟剪, new 语言Key(){ 简体中文="金蛟剪", 繁体中文="金蛟剪", 英文="Golden Flood-Dragon Scissors", 日文="金蛟剪", 韩文="금교전", 泰文="กรรไกรมังกรเจียวทอง" } },
        { 道宝Type.斩仙飞刀, new 语言Key(){ 简体中文="斩仙飞刀", 繁体中文="斬仙飛刀", 英文="Immortal-Slaying Flying Knife", 日文="斬仙飛刀", 韩文="참선비도", 泰文="มีดบินสังหารเซียน" } },
        { 道宝Type.五色神光, new 语言Key(){ 简体中文="五色神光", 繁体中文="五色神光", 英文="Five-Colored Divine Light", 日文="五色神光", 韩文="오색신광", 泰文="แสงเทพห้าสี" } },
        { 道宝Type.宝莲灯, new 语言Key(){ 简体中文="宝莲灯", 繁体中文="寶蓮燈", 英文="Lotus Lantern", 日文="宝蓮灯", 韩文="보련등", 泰文="โคมบัวอัญมณี" } },
        { 道宝Type.落宝金钱, new 语言Key(){ 简体中文="落宝金钱", 繁体中文="落寶金錢", 英文="Treasure-Felling Golden Coin", 日文="落宝金銭", 韩文="낙보금전", 泰文="เหรียญทองปลดสมบัติ" } },
        { 道宝Type.先天五方旗, new 语言Key(){ 简体中文="先天五方旗", 繁体中文="先天五方旗", 英文="Innate Five-Direction Banner", 日文="先天五方旗", 韩文="선천오방기", 泰文="ธงห้าทิศล่วงกำเนิด" } },
        { 道宝Type.照妖镜, new 语言Key(){ 简体中文="照妖镜", 繁体中文="照妖鏡", 英文="Demon-Revealing Mirror", 日文="照妖鏡", 韩文="조요경", 泰文="กระจกส่องปีศาจ" } },
        { 道宝Type.如意金箍棒, new 语言Key(){ 简体中文="如意金箍棒", 繁体中文="如意金箍棒", 英文="Ruyi Golden-Hooped Staff", 日文="如意金箍棒", 韩文="여의금고봉", 泰文="กระบองห่วงทองหยูอี้" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<道宝Type, string>> 多语言道宝Name缓存
        = new Dictionary<语言Type, Dictionary<道宝Type, string>>();

    /// <summary>道宝名称：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<道宝Type, string> 多语言道宝NameDic
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 道宝NameDic;
            if (!多语言道宝Name缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<道宝Type, string>();
                foreach (var kv in 道宝NameDic)
                    dict[kv.Key] = 道宝Name多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言道宝Name缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<道宝Type, string> 道宝NameDic = new Dictionary<道宝Type, string>()
    {
        // ==================== 混沌至宝（4个）====================
        { 道宝Type.混沌青莲, "混沌青莲" },
        { 道宝Type.造化玉碟, "造化玉碟" },
        { 道宝Type.混沌珠, "混沌珠" },
        { 道宝Type.开天斧, "开天斧" },

        // ==================== 先天至宝（6个）====================
        { 道宝Type.盘古幡, "盘古幡" },
        { 道宝Type.混沌钟, "混沌钟" },
        { 道宝Type.诛仙剑, "诛仙剑" },
        { 道宝Type.戮仙剑, "戮仙剑" },
        { 道宝Type.陷仙剑, "陷仙剑" },
        { 道宝Type.绝仙剑, "绝仙剑" },

        // ==================== 功德至宝（8个）====================
        { 道宝Type.玲珑塔, "玲珑塔" },
        { 道宝Type.轩辕剑, "轩辕剑" },
        { 道宝Type.女娲石, "女娲石" },
        { 道宝Type.炼妖壶, "炼妖壶" },
        { 道宝Type.玉净瓶, "玉净瓶" },
        { 道宝Type.乾坤鼎, "乾坤鼎" },
        { 道宝Type.菩提妙树, "菩提妙树" },
        { 道宝Type.风火轮, "风火轮" },

        // ==================== 先天灵宝（8个）====================
        { 道宝Type.山河社稷图, "山河社稷图" },
        { 道宝Type.七宝妙树, "七宝妙树" },
        { 道宝Type.天书, "天书" },
        { 道宝Type.地书, "地书" },
        { 道宝Type.冥书, "冥书" },
        { 道宝Type.弑神枪, "弑神枪" },
        { 道宝Type.定海神珠, "定海神珠" },
        { 道宝Type.河图洛书, "河图洛书" },

        // ==================== 后天法宝（10个）====================
        { 道宝Type.翻天印, "翻天印" },
        { 道宝Type.紫金葫芦, "紫金葫芦" },
        { 道宝Type.金蛟剪, "金蛟剪" },
        { 道宝Type.斩仙飞刀, "斩仙飞刀" },
        { 道宝Type.五色神光, "五色神光" },
        { 道宝Type.宝莲灯, "宝莲灯" },
        { 道宝Type.落宝金钱, "落宝金钱" },
        { 道宝Type.先天五方旗, "先天五方旗" },
        { 道宝Type.照妖镜, "照妖镜" },
        { 道宝Type.如意金箍棒, "如意金箍棒" },
    };
    public static Dictionary<道宝Quality, List<道宝Type>> 道宝品质列表 = new Dictionary<道宝Quality, List<道宝Type>>()
    {
        // ==================== 混沌至宝（4个）====================
        {
            道宝Quality.混沌至宝, new List<道宝Type>()
            {
                道宝Type.混沌青莲,
                道宝Type.造化玉碟,
                道宝Type.混沌珠,
                道宝Type.开天斧,
            }
        },

        // ==================== 先天至宝（6个）====================
        {
            道宝Quality.先天至宝, new List<道宝Type>()
            {
                道宝Type.盘古幡,
                道宝Type.混沌钟,
                道宝Type.诛仙剑,
                道宝Type.戮仙剑,
                道宝Type.陷仙剑,
                道宝Type.绝仙剑,
            }
        },

        // ==================== 功德至宝（8个）====================
        {
            道宝Quality.功德至宝, new List<道宝Type>()
            {
                道宝Type.玲珑塔,
                道宝Type.轩辕剑,
                道宝Type.女娲石,
                道宝Type.炼妖壶,
                道宝Type.玉净瓶,
                道宝Type.乾坤鼎,
                道宝Type.菩提妙树,
                道宝Type.风火轮,
            }
        },

        // ==================== 先天灵宝（8个）====================
        {
            道宝Quality.先天灵宝, new List<道宝Type>()
            {
                道宝Type.山河社稷图,
                道宝Type.七宝妙树,
                道宝Type.天书,
                道宝Type.地书,
                道宝Type.冥书,
                道宝Type.弑神枪,
                道宝Type.定海神珠,
                道宝Type.河图洛书,
            }
        },

        // ==================== 后天法宝（10个）====================
        {
            道宝Quality.后天法宝, new List<道宝Type>()
            {
                道宝Type.翻天印,
                道宝Type.紫金葫芦,
                道宝Type.金蛟剪,
                道宝Type.斩仙飞刀,
                道宝Type.五色神光,
                道宝Type.宝莲灯,
                道宝Type.落宝金钱,
                道宝Type.先天五方旗,
                道宝Type.照妖镜,
                道宝Type.如意金箍棒,
            }
        },
    };
    public static Dictionary<道宝Type, 道宝Quality> 道宝品质Dic = new Dictionary<道宝Type, 道宝Quality>()
    {
        // ==================== 混沌至宝（4个）====================
        { 道宝Type.混沌青莲, 道宝Quality.混沌至宝 },
        { 道宝Type.造化玉碟, 道宝Quality.混沌至宝 },
        { 道宝Type.混沌珠,   道宝Quality.混沌至宝 },
        { 道宝Type.开天斧,   道宝Quality.混沌至宝 },

        // ==================== 先天至宝（6个）====================
        { 道宝Type.盘古幡,   道宝Quality.先天至宝 },
        { 道宝Type.混沌钟,   道宝Quality.先天至宝 },
        { 道宝Type.诛仙剑,   道宝Quality.先天至宝 },
        { 道宝Type.戮仙剑,   道宝Quality.先天至宝 },
        { 道宝Type.陷仙剑,   道宝Quality.先天至宝 },
        { 道宝Type.绝仙剑,   道宝Quality.先天至宝 },

        { 道宝Type.玲珑塔,   道宝Quality.功德至宝 },
        { 道宝Type.轩辕剑,   道宝Quality.功德至宝 },
        { 道宝Type.女娲石,   道宝Quality.功德至宝 },
        { 道宝Type.炼妖壶,   道宝Quality.功德至宝 },
        { 道宝Type.玉净瓶,   道宝Quality.功德至宝 },
        { 道宝Type.乾坤鼎,   道宝Quality.功德至宝 },   // 补天功德，归入功德至宝
        { 道宝Type.菩提妙树, 道宝Quality.功德至宝 },   // 准提证道，有功德加持
        { 道宝Type.风火轮,   道宝Quality.功德至宝 },   // 哪吒功绩所化

        { 道宝Type.山河社稷图, 道宝Quality.先天灵宝 },
        { 道宝Type.七宝妙树,   道宝Quality.先天灵宝 },
        { 道宝Type.天书,       道宝Quality.先天灵宝 },
        { 道宝Type.地书,       道宝Quality.先天灵宝 },
        { 道宝Type.冥书,       道宝Quality.先天灵宝 },
        { 道宝Type.弑神枪,     道宝Quality.先天灵宝 },
        { 道宝Type.定海神珠,   道宝Quality.先天灵宝 },
        { 道宝Type.河图洛书,   道宝Quality.先天灵宝 },

        { 道宝Type.翻天印,     道宝Quality.后天法宝 },
        { 道宝Type.紫金葫芦,   道宝Quality.后天法宝 },
        { 道宝Type.金蛟剪,     道宝Quality.后天法宝 },
        { 道宝Type.斩仙飞刀,   道宝Quality.后天法宝 },
        { 道宝Type.五色神光,   道宝Quality.后天法宝 },
        { 道宝Type.宝莲灯,     道宝Quality.后天法宝 },
        { 道宝Type.落宝金钱,   道宝Quality.后天法宝 },
        { 道宝Type.先天五方旗, 道宝Quality.后天法宝 },
        { 道宝Type.照妖镜,     道宝Quality.后天法宝 },
        { 道宝Type.如意金箍棒, 道宝Quality.后天法宝 },
    };
}
