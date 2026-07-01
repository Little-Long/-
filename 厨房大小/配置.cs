// Config.cs
using PeterHan.PLib.Options;
using Newtonsoft.Json;

namespace 房间大小修改
{
    [RestartRequired]
    [JsonObject(MemberSerialization.OptIn)]
    [ConfigFile("Controler.json", true, false)]
    [ModInfo("https://space.bilibili.com/471979811?spm_id_from=333.1007.0.0", "mmm.png", true)]
    public class TestModSettings1
    {
        // PlumbedBathroom（卫生间）
        [Option("卫生间最大空间（max size Plumbed Bathroom）", "The largest space in the PlumbedBathroom")]
        [JsonProperty]
        [Limit(120, 480)]
        public int PlumbedBathroomMaxSize { get; set; } = 120;

        [Option("卫生间最小空间（min size Plumbed Bathroom）", "The smallest space in the PlumbedBathroom")]
        [JsonProperty]
        [Limit(1, 20)]
        public int PlumbedBathroomMinSize { get; set; } = 1;

        // Latrine（公共厕所）
        [Option("公共厕所最大空间（max size Latrine）", "The largest space in the Latrine")]
        [JsonProperty]
        [Limit(120, 480)]
        public int LatrineMaxSize { get; set; } = 120;

        [Option("公共厕所最小空间（min size Latrine）", "The smallest space in the Latrine")]
        [JsonProperty]
        [Limit(1, 20)]
        public int LatrineMinSize { get; set; } = 1;

        // Barracks（营房）
        [Option("营房最大空间（max size Barracks）", "The largest space in the Barracks")]
        [JsonProperty]
        [Limit(120, 480)]
        public int BarracksMaxSize { get; set; } = 120;

        [Option("营房最小空间（min size Barracks）", "The smallest space in the Barracks")]
        [JsonProperty]
        [Limit(1, 20)]
        public int BarracksMinSize { get; set; } = 1;

        // Bedroom（豪华宿舍）
        [Option("豪华宿舍最大空间（max size Luxury Dorm）", "The largest space in the Bedroom")]
        [JsonProperty]
        [Limit(120, 480)]
        public int BedroomMaxSize { get; set; } = 120;

        [Option("豪华宿舍最小空间（min size Luxury Dorm）", "The smallest space in the Bedroom")]
        [JsonProperty]
        [Limit(1, 20)]
        public int BedroomMinSize { get; set; } = 1;

        // PrivateBedroom（私人卧室）
        [Option("私人卧室最大空间（max size Private Bedroom）", "The largest space in the Private Bedroom")]
        [JsonProperty]
        [Limit(120, 480)]
        public int PrivateBedroomMaxSize { get; set; } = 120;

        [Option("私人卧室最小空间（min size Private Bedroom）", "The smallest space in the Private Bedroom")]
        [JsonProperty]
        [Limit(1, 20)]
        public int PrivateBedroomMinSize { get; set; } = 1;

        // BanquetHall（宴会厅）
        [Option("宴会厅最大空间（max size Banquet Hall）", "The largest space in the BanquetHall")]
        [JsonProperty]
        [Limit(120, 480)]
        public int BanquetHallMaxSize { get; set; } = 120;

        [Option("宴会厅最小空间（min size Banquet Hall）", "The smallest space in the BanquetHall")]
        [JsonProperty]
        [Limit(1, 20)]
        public int BanquetHallMinSize { get; set; } = 1;

        // MessHall（食堂）
        [Option("食堂最大空间（max size Mess Hall）", "The largest space in the MessHall")]
        [JsonProperty]
        [Limit(120, 480)]
        public int MessHallMaxSize { get; set; } = 120;

        [Option("食堂最小空间（min size Mess Hall）", "The smallest space in the MessHall")]
        [JsonProperty]
        [Limit(1, 20)]
        public int MessHallMinSize { get; set; } = 1;

        // GreatHall（高档餐厅）
        [Option("高档餐厅最大空间（max size Great Hall）", "The largest space in the Great Hall")]
        [JsonProperty]
        [Limit(120, 480)]
        public int GreatHallMaxSize { get; set; } = 120;

        [Option("高档餐厅最小空间（min size Great Hall）", "The smallest space in the Great Hall")]
        [JsonProperty]
        [Limit(1, 20)]
        public int GreatHallMinSize { get; set; } = 1;

        // Kitchen（厨房）
        [Option("厨房最大空间（max size Kitchen）", "The largest space in the Kitchen")]
        [JsonProperty]
        [Limit(120, 480)]
        public int KitchenMaxSize { get; set; } = 120;

        [Option("厨房最小空间（min size Kitchen）", "The smallest space in the Kitchen")]
        [JsonProperty]
        [Limit(1, 20)]
        public int KitchenMinSize { get; set; } = 1;

        // MassageClinic（按摩诊所）
        [Option("按摩诊所最大空间（max size Massage Clinic）", "The largest space in the MassageClinic")]
        [JsonProperty]
        [Limit(120, 480)]
        public int MassageClinicMaxSize { get; set; } = 120;

        [Option("按摩诊所最小空间（min size Massage Clinic）", "The smallest space in the MassageClinic")]
        [JsonProperty]
        [Limit(1, 20)]
        public int MassageClinicMinSize { get; set; } = 1;

        // Hospital（医院）
        [Option("医院最大空间（max size Hospital）", "The largest space in the Hospital")]
        [JsonProperty]
        [Limit(120, 480)]
        public int HospitalMaxSize { get; set; } = 120;

        [Option("医院最小空间（min size Hospital）", "The smallest space in the Hospital")]
        [JsonProperty]
        [Limit(1, 20)]
        public int HospitalMinSize { get; set; } = 1;

        // PowerPlant（发电厂）
        [Option("发电厂最大空间（max size Power Plant）", "The largest space in the PowerPlant")]
        [JsonProperty]
        [Limit(120, 480)]
        public int PowerPlantMaxSize { get; set; } = 120;

        [Option("发电厂最小空间（min size Power Plant）", "The smallest space in the PowerPlant")]
        [JsonProperty]
        [Limit(1, 20)]
        public int PowerPlantMinSize { get; set; } = 1;

        // Farm（温室）
        [Option("温室最大空间（max size Farm）", "The largest space in the Farm")]
        [JsonProperty]
        [Limit(120, 480)]
        public int FarmMaxSize { get; set; } = 120;

        [Option("温室最小空间（min size Farm）", "The smallest space in the Farm")]
        [JsonProperty]
        [Limit(1, 20)]
        public int FarmMinSize { get; set; } = 1;

        // CreaturePen（畜舍）
        [Option("畜舍最大空间（max size Creature Pen）", "The largest space in the Creature Pen")]
        [JsonProperty]
        [Limit(120, 480)]
        public int CreaturePenMaxSize { get; set; } = 120;

        [Option("畜舍最小空间（min size Creature Pen）", "The smallest space in the Creature Pen")]
        [JsonProperty]
        [Limit(1, 20)]
        public int CreaturePenMinSize { get; set; } = 1;

        // Laboratory（实验室）
        [Option("实验室最大空间（max size Laboratory）", "The largest space in the Laboratory")]
        [JsonProperty]
        [Limit(120, 480)]
        public int LaboratoryMaxSize { get; set; } = 120;

        [Option("实验室最小空间（min size Laboratory）", "The smallest space in the Laboratory")]
        [JsonProperty]
        [Limit(1, 20)]
        public int LaboratoryMinSize { get; set; } = 1;

        // RecRoom（娱乐间）
        [Option("娱乐间最大空间（max size Rec Room）", "The largest space in the Rec Room")]
        [JsonProperty]
        [Limit(120, 480)]
        public int RecRoomMaxSize { get; set; } = 120;

        [Option("娱乐间最小空间（min size Rec Room）", "The smallest space in the Rec Room")]
        [JsonProperty]
        [Limit(1, 20)]
        public int RecRoomMinSize { get; set; } = 1;

        // Park（公园）
        [Option("公园最大空间（max size Park）", "The largest space in the Park")]
        [JsonProperty]
        [Limit(120, 480)]
        public int ParkMaxSize { get; set; } = 120;

        [Option("公园最小空间（min size Park）", "The smallest space in the Park")]
        [JsonProperty]
        [Limit(1, 20)]
        public int ParkMinSize { get; set; } = 1;

        // NatureReserve（自然保护区）
        [Option("自然保护区最大空间（max size Nature Reserve）", "The largest space in the Nature Reserve")]
        [JsonProperty]
        [Limit(120, 480)]
        public int NatureReserveMaxSize { get; set; } = 120;

        [Option("自然保护区最小空间（min size Nature Reserve）", "The smallest space in the Nature Reserve")]
        [JsonProperty]
        [Limit(1, 20)]
        public int NatureReserveMinSize { get; set; } = 1;

        // MachineShop（机械站）
        [Option("机械站最大空间（max size Machine Shop）", "The largest space in the Machine Shop")]
        [JsonProperty]
        [Limit(120, 480)]
        public int MachineShopMaxSize { get; set; } = 120;

        [Option("机械站最小空间（min size Machine Shop）", "The smallest space in the Machine Shop")]
        [JsonProperty]
        [Limit(1, 20)]
        public int MachineShopMinSize { get; set; } = 1;
    }
}