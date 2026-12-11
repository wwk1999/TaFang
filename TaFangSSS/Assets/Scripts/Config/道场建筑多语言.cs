using System.Collections.Generic;
using Config;

/// <summary>道场建筑多语言：建筑名与建筑简介，均按当前语言即时返回；简中直接返回原表。</summary>
public partial class 道场Config
{
    // ================= 建筑名 =================
    private static readonly Dictionary<建筑Type, 语言Key> 道场建筑名多语言原文 = new Dictionary<建筑Type, 语言Key>()
    {
        { 建筑Type.功德碑, new 语言Key(){ 简体中文="功德碑", 繁体中文="功德碑", 英文="Merit Stele", 日文="功徳碑", 韩文="공덕비", 泰文="ศิลาบุญ" } },
        { 建筑Type.玄铁洞, new 语言Key(){ 简体中文="玄铁洞", 繁体中文="玄鐵洞", 英文="Mystic Iron Cave", 日文="玄鉄洞", 韩文="현철동", 泰文="ถ้ำเหล็กวิเศษ" } },
        { 建筑Type.矿场, new 语言Key(){ 简体中文="矿场", 繁体中文="礦場", 英文="Ore Mine", 日文="鉱山", 韩文="광산", 泰文="เหมืองแร่" } },
        { 建筑Type.炼丹室, new 语言Key(){ 简体中文="炼丹室", 繁体中文="煉丹室", 英文="Alchemy Room", 日文="錬丹室", 韩文="연단실", 泰文="ห้องปรุงยา" } },
        { 建筑Type.炼器室, new 语言Key(){ 简体中文="炼器室", 繁体中文="煉器室", 英文="Forge Room", 日文="錬器室", 韩文="연기실", 泰文="ห้องหลอม" } },
        { 建筑Type.坊市, new 语言Key(){ 简体中文="坊市", 繁体中文="坊市", 英文="Market", 日文="坊市", 韩文="방시", 泰文="ตลาด" } },
        { 建筑Type.灵兽坊, new 语言Key(){ 简体中文="灵兽坊", 繁体中文="靈獸坊", 英文="Spirit Beast Hall", 日文="霊獣坊", 韩文="영수방", 泰文="โรงสัตว์วิญญาณ" } },
        { 建筑Type.地脉, new 语言Key(){ 简体中文="地脉", 繁体中文="地脈", 英文="Leyline", 日文="地脈", 韩文="지맥", 泰文="เส้นพลัง" } },
        { 建筑Type.聚贤阁, new 语言Key(){ 简体中文="聚贤阁", 繁体中文="聚賢閣", 英文="Hall of Worthies", 日文="聚賢閣", 韩文="취현각", 泰文="หอชุมปราชญ์" } },
        { 建筑Type.领主府, new 语言Key(){ 简体中文="领主府", 繁体中文="領主府", 英文="Lord Manor", 日文="領主府", 韩文="영주부", 泰文="จวนเจ้าเมือง" } },
        { 建筑Type.灵植园, new 语言Key(){ 简体中文="灵植园", 繁体中文="靈植園", 英文="Spirit Garden", 日文="霊植園", 韩文="영식원", 泰文="สวนวิญญาณ" } },
        { 建筑Type.仙女阁, new 语言Key(){ 简体中文="仙女阁", 繁体中文="仙女閣", 英文="Fairy Pavilion", 日文="仙女閣", 韩文="선녀각", 泰文="หอนางฟ้า" } },
    };

    /// <summary>建筑名：按当前语言即时返回，简中回退原实现。</summary>
    public static string Get多语言道场建筑名(建筑Type 建筑type)
    {
        if (PlayerData.S.当前语言 != 语言Type.简体中文
            && 道场建筑名多语言原文.TryGetValue(建筑type, out var key) && key != null)
            return 取多语言(key);
        return Get道场建筑名(建筑type);
    }

    // ================= 建筑简介 =================
    private static readonly Dictionary<建筑Type, 语言Key> 建筑info多语言原文 = new Dictionary<建筑Type, 语言Key>()
    {
        { 建筑Type.矿场, new 语言Key(){
            简体中文="坐落于洪荒地脉之上的天然矿场，蕴藏着丰富的矿石资源，由灵脉滋养，源源不断产出各类矿石，是建筑筑造的重要资源来源。",
            繁体中文="坐落於洪荒地脈之上的天然礦場，蘊藏著豐富的礦石資源，由靈脈滋養，源源不斷產出各類礦石，是建築築造的重要資源來源。",
            英文="A natural mine atop the primeval ley lines, rich in ore nurtured by spirit veins, endlessly yielding ores—a key resource source for construction.",
            日文="洪荒の地脈に座す天然鉱山。霊脈に養われ、鉱石を絶えず産出し、建造の要となる資源地。",
            韩文="홍황의 지맥 위에 자리한 천연 광산으로, 영맥의 기운을 받아 끊임없이 광석을 산출하는 건설의 핵심 자원지.",
            泰文="เหมืองธรรมชาติบนเส้นพลังปฐมกาล อุดมด้วยแร่ที่หล่อเลี้ยงด้วยสายวิญญาณ ผลิตแร่ไม่ขาดสาย เป็นแหล่งทรัพยากรสำคัญของการก่อสร้าง" } },
        { 建筑Type.地脉, new 语言Key(){
            简体中文="汇聚洪荒大地灵石的脉络节点，地脉之力在此流转不息，可为周边建筑提供源源不断的灵石滋养，是领地发展的根基所在。",
            繁体中文="匯聚洪荒大地靈石的脈絡節點，地脈之力在此流轉不息，可為周邊建築提供源源不斷的靈石滋養，是領地發展的根基所在。",
            英文="A node where the primeval earth's spirit stones converge; leyline power flows unceasing here, nourishing nearby buildings with spirit stones—the very foundation of territory growth.",
            日文="洪荒の大地の霊石が集う脈の結節点。地脈の力が絶えず流れ、周囲の建造物に霊石を供給する領地発展の根基。",
            韩文="홍황 대지의 영석이 모이는 지맥의 결절점으로, 지맥의 힘이 끊임없이 흘러 주변 건물에 영석을 공급하는 영지 발전의 근간.",
            泰文="จุดบรรจบของหินวิญญาณแห่งผืนปฐพี พลังเส้นพลังไหลเวียนไม่หยุด หล่อเลี้ยงอาคารรอบข้างด้วยหินวิญญาณ เป็นรากฐานการเติบโตของดินแดน" } },
        { 建筑Type.玄铁洞, new 语言Key(){
            简体中文="深藏于山腹之中的玄铁矿洞，洞中玄铁坚逾金石，历经地火淬炼，是锻造神兵利器与坚固建筑的珍贵材料产地。",
            繁体中文="深藏於山腹之中的玄鐵礦洞，洞中玄鐵堅逾金石，歷經地火淬鍊，是鍛造神兵利器與堅固建築的珍貴材料產地。",
            英文="A mystic iron cave deep in the mountains; its ore is harder than gold and stone, tempered by earthfire—a precious source for forging divine weapons and sturdy structures.",
            日文="山腹深くに眠る玄鉄の洞窟。玄鉄は金石より硬く、地火に鍛えられ、神兵や堅牢な建造物を鍛える貴重な材料の産地。",
            韩文="산속 깊은 곳에 숨은 현철 동굴. 현철은 금석보다 단단하고 지화에 단련되어 신병과 견고한 구조물을 만드는 귀중한 재료의 산지.",
            泰文="ถ้ำเหล็กวิเศษลึกกลางภูเขา แร่เหล็กแข็งยิ่งกว่าทองและศิลา หลอมด้วยไฟใต้ดิน เป็นแหล่งวัตถุดิบล้ำค่าสำหรับตีอาวุธเทวะและสิ่งก่อสร้างแข็งแกร่ง" } },
        { 建筑Type.功德碑, new 语言Key(){
            简体中文="铭刻领地功德与先贤事迹的石碑，受天地气运庇佑，可凝聚人心、积攒功德，为领主府邸带来气运加持。",
            繁体中文="銘刻領地功德與先賢事蹟的石碑，受天地氣運庇佑，可凝聚人心、積攢功德，為領主府邸帶來氣運加持。",
            英文="A stele inscribed with the territory's merits and sages' deeds, blessed by heaven and earth; it gathers hearts and merit, bringing fortune to the lord's manor.",
            日文="領地の功徳と先賢の事績を刻む石碑。天地の気運に守られ、人心を集め功徳を積み、領主の館に気運の加護をもたらす。",
            韩文="영지의 공덕과 선현의 업적을 새긴 비석으로, 천지의 기운에 보호받아 인심을 모으고 공덕을 쌓아 영주 저택에 기운의 가호를 준다.",
            泰文="ศิลาจารึกคุณงามความดีและวีรกรรมของปราชญ์แห่งดินแดน ได้รับพรจากฟ้าดิน รวมใจผู้คนและสั่งสมบุญ ส่งพลังมงคลแก่จวนเจ้าเมือง" } },
        { 建筑Type.聚贤阁, new 语言Key(){
            简体中文="广纳天下英才的楼阁，贤能之士在此汇聚论道，可提升领地的人才储备与谋略之术，是招贤纳士的重要场所。",
            繁体中文="廣納天下英才的樓閣，賢能之士在此匯聚論道，可提升領地的人才儲備與謀略之術，是招賢納士的重要場所。",
            英文="A pavilion gathering talents from across the land; the wise convene here to discuss the Dao, boosting the territory's talent pool and strategy—a key place for recruiting the able.",
            日文="天下の英才を集める楼閣。賢者がここに集い道を論じ、領地の人材と謀略を高める、人材招致の要所。",
            韩文="천하의 인재를 모으는 누각으로, 현자들이 모여 도를 논하며 영지의 인재와 모략을 높이는 인재 초빙의 요충지.",
            泰文="หอที่รวบรวมผู้มีความสามารถจากทั่วหล้า ผู้ปราดเปรื่องชุมนุมกันสนทนาธรรม เพิ่มพูนบุคลากรและกลยุทธ์ของดินแดน เป็นสถานที่สำคัญในการเชิญผู้เก่งกาจ" } },
        { 建筑Type.炼丹室, new 语言Key(){
            简体中文="以灵脉地火为引的炼丹之所，可炼制各类增进修为、疗伤续命的丹药，是修士提升实力的核心建筑。",
            繁体中文="以靈脈地火為引的煉丹之所，可煉製各類增進修為、療傷續命的丹藥，是修士提升實力的核心建築。",
            英文="An alchemy hall drawing on leyline earthfire, refining pills that boost cultivation and heal wounds—a core building for cultivators to grow stronger.",
            日文="霊脈の地火を引く錬丹所。修練を高め傷を癒す丹薬を錬成でき、修者が実力を高める中核の建造物。",
            韩文="지맥의 지화를 끌어오는 연단소로, 수련을 높이고 상처를 치유하는 단약을 제련하는, 수련자가 실력을 키우는 핵심 건물.",
            泰文="ห้องปรุงยาที่ดึงไฟใต้ดินจากเส้นพลัง ปรุงยาบำรุงการฝึกฝนและรักษาบาดแผล เป็นอาคารหลักที่ช่วยให้นักพรตเพิ่มพลัง" } },
        { 建筑Type.炼器室, new 语言Key(){
            简体中文="炉火不熄的炼器工坊，依托玄铁与灵脉之力，可锻造法宝神兵、炼制护身器具，是领地军备的重要保障。",
            繁体中文="爐火不熄的煉器工坊，依託玄鐵與靈脈之力，可鍛造法寶神兵、煉製護身器具，是領地軍備的重要保障。",
            英文="A forge with an ever-burning flame; using mystic iron and leyline power, it crafts treasures and divine weapons and forges protective gear—a key guarantor of the territory's armaments.",
            日文="炉火の絶えぬ錬器工房。玄鉄と霊脈の力を用い、宝器や神兵を鍛え護身具を鋳造する、領地軍備の要。",
            韩文="화로의 불이 꺼지지 않는 연기 공방으로, 현철과 지맥의 힘을 빌려 보기와 신병을 단련하고 호신구를 주조하는 영지 군비의 요체.",
            泰文="โรงหลอมที่เปลวไฟไม่ดับ ใช้เหล็กวิเศษและพลังเส้นพลัง ตีสมบัติและอาวุธเทวะ หล่อเครื่องป้องกัน เป็นหลักประกันสำคัญของกองทัพดินแดน" } },
        { 建筑Type.领主府, new 语言Key(){
            简体中文="领地权力的中枢所在，领主在此处理政务、调度资源，府邸气派威严，象征着领地的主权与繁荣。",
            繁体中文="領地權力的中樞所在，領主在此處理政務、調度資源，府邸氣派威嚴，象徵著領地的主權與繁榮。",
            英文="The seat of power in the territory; here the lord handles affairs and allocates resources. The stately manor symbolizes the territory's sovereignty and prosperity.",
            日文="領地権力の中枢。領主がここで政務を執り資源を配分する。威厳ある館は領地の主権と繁栄の象徴。",
            韩文="영지 권력의 중추로, 영주가 이곳에서 정무를 보고 자원을 배분한다. 위엄 있는 저택은 영지의 주권과 번영의 상징.",
            泰文="ศูนย์กลางอำนาจของดินแดน เจ้าเมืองบริหารกิจการและจัดสรรทรัพยากรที่นี่ จวนอันสง่างามเป็นสัญลักษณ์ของอธิปไตยและความรุ่งเรือง" } },
        { 建筑Type.坊市, new 语言Key(){
            简体中文="领地中最为热闹的交易集市，修士与商贾在此互通有无、买卖灵材，是领地经济流通与财富积累的核心所在。",
            繁体中文="領地中最為熱鬧的交易集市，修士與商賈在此互通有無、買賣靈材，是領地經濟流通與財富積累的核心所在。",
            英文="The liveliest trading bazaar in the territory; cultivators and merchants trade goods and spirit materials, the core of economic flow and wealth accumulation.",
            日文="領地で最も賑わう取引市場。修者と商人が霊材を売買し、経済流通と富の蓄積の中核となる。",
            韩文="영지에서 가장 번화한 거래 시장으로, 수련자와 상인이 영재를 사고파는 경제 유통과 부의 축적의 핵심.",
            泰文="ตลาดค้าขายที่คึกคักที่สุดในดินแดน นักพรตและพ่อค้าแลกเปลี่ยนสินค้าและวัตถุดิบวิญญาณ เป็นแกนกลางของการหมุนเวียนเศรษฐกิจและการสะสมทรัพย์" } },
        { 建筑Type.灵兽坊, new 语言Key(){
            简体中文="领地灵兽资源的汇聚之地，培养灵兽增强战力，是领地灵兽流通与战力养成的关键所在。",
            繁体中文="領地靈獸資源的匯聚之地，培養靈獸增強戰力，是領地靈獸流通與戰力養成的關鍵所在。",
            英文="Where the territory's spirit beasts gather; raising beasts strengthens combat power—key to the territory's beast trade and power growth.",
            日文="領地の霊獣資源が集う地。霊獣を育て戦力を高める、霊獣流通と戦力育成の要所。",
            韩文="영지의 영수 자원이 모이는 곳으로, 영수를 길러 전력을 높이는 영수 유통과 전력 육성의 요충지.",
            泰文="ที่รวมทรัพยากรสัตว์วิญญาณของดินแดน เลี้ยงสัตว์วิญญาณเพื่อเพิ่มพลังรบ เป็นหัวใจของการค้าสัตว์วิญญาณและการพัฒนาพลัง" } },
        { 建筑Type.灵植园, new 语言Key(){
            简体中文="灵植培育的园圃，园中土地随建筑等级逐级开辟，可栽种灵植、施以肥料，收获青石与灵植园经验。",
            繁体中文="靈植培育的園圃，園中土地隨建築等級逐級開闢，可栽種靈植、施以肥料，收穫青石與靈植園經驗。",
            英文="A garden for cultivating spirit plants; land opens up as the building levels, where you plant, fertilize, and harvest bluestone and garden experience.",
            日文="霊植を育む園。建物の等級に応じ土地が開墾され、植え付けと施肥で青石と霊植園の経験を収穫できる。",
            韩文="영식을 기르는 정원으로, 건물 등급에 따라 땅이 개간되어 심고 비료를 주어 청석과 영식원 경험을 수확한다.",
            泰文="สวนปลูกพืชวิญญาณ พื้นที่ถูกเปิดตามระดับอาคาร ปลูกและใส่ปุ๋ยเพื่อเก็บเกี่ยวศิลาเขียวและประสบการณ์สวน" } },
        { 建筑Type.仙女阁, new 语言Key(){
            简体中文="群仙栖息之所，殿中仙子各司其职。每升一级解锁一位仙子，伴你修行、共证长生。",
            繁体中文="群仙棲息之所，殿中仙子各司其職。每升一級解鎖一位仙子，伴你修行、共證長生。",
            英文="A dwelling of fairies, each serving her duty. Each level unlocks a fairy to accompany your cultivation and attain immortality together.",
            日文="群仙の住まう所。殿の仙子はそれぞれ役目を担う。1レベルごとに仙子が解禁され、修行に寄り添い共に長生を証す。",
            韩文="군선이 깃든 곳으로, 전각의 선자는 각자 맡은 바를 다한다. 1레벨마다 선자가 해금되어 수행을 함께하고 함께 장생을 증명한다.",
            泰文="ที่พำนักของเหล่าเซียน นางฟ้าในตำหนักต่างทำหน้าที่ของตน ทุกๆ 1 ระดับจะปลดล็อกนางฟ้าหนึ่งองค์ ร่วมเดินทางฝึกฝนและบรรลุอมตะด้วยกัน" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<建筑Type, string>> 多语言建筑info缓存
        = new Dictionary<语言Type, Dictionary<建筑Type, string>>();

    /// <summary>建筑简介：按当前语言即时返回；简中直接返回原表，其余语言构建后按语言缓存。</summary>
    public static Dictionary<建筑Type, string> 多语言建筑info
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 建筑info;
            if (!多语言建筑info缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<建筑Type, string>();
                foreach (var kv in 建筑info)
                    dict[kv.Key] = 建筑info多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言建筑info缓存[lang] = dict;
            }
            return dict;
        }
    }
}
