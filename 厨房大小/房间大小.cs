using System;
using HarmonyLib;
using STRINGS;
using System.Collections.Generic;
using Database;
using UnityEngine;
using PeterHan.PLib.Options;

namespace 房间大小修改
{
    public class 房间大小
    {

        //*******************************************修改系统内房间最大值
        [HarmonyPatch(typeof(RoomProber), "RefreshRooms")]
        public class RoomProber_RefreshRooms_Reset
        {
            public static void Postfix()
            {

                TuningData<RoomProber.Tuning>.Get().maxRoomSize = 500;

            }
        }



        // 创建一个字典来存储所有的 RoomConstraints.Constraint
        public static Dictionary<int, RoomConstraints.Constraint> MaxRoomSizeConstraints = new Dictionary<int, RoomConstraints.Constraint>();

        public static void GenerateMaxRoomSizeConstraints()
        {
            for (int size = 120; size <= 480; size += 1) // 从120开始，每次增加1，直到480
            {
                MaxRoomSizeConstraints[size] = new RoomConstraints.Constraint(
                    (KPrefabID building) => true, // 建筑条件，这里始终为 true
                    (Room room) => room.cavity.NumCells <= size, // 房间条件，限制房间的最大单元格数
                    1, // times_required
                    string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, size.ToString()), // 名称
                    string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, size.ToString()), // 描述
                    null, // stomp_in_conflict
                    null  // overrideConstraintConflictName
                );
            }
        }

        // 创建一个字典来存储所有的 RoomConstraints.Constraint
        public static Dictionary<int, RoomConstraints.Constraint> MinRoomSizeConstraints = new Dictionary<int, RoomConstraints.Constraint>();

        public static void GenerateMinRoomSizeConstraints()
        {
            for (int size = 1; size <= 20; size += 1) // 从1开始，每次增加1，直到20
            {
                MinRoomSizeConstraints[size] = new RoomConstraints.Constraint(
                    (KPrefabID building) => true, // 建筑条件，这里始终为 true
                    (Room room) => room.cavity.NumCells >= size, // 房间条件，限制房间的最大单元格数
                    1, // times_required
                    string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, size.ToString()), // 名称
                    string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, size.ToString()), // 描述
                    null, // stomp_in_conflict
                    null  // overrideConstraintConflictName
                );
            }
        }


        // Token: 0x0400319B RID: 12699
        /* public static RoomConstraints.Constraint MAXIMUM_SIZE_240 =
             new RoomConstraints.Constraint(
                 (KPrefabID building) => true,  // 这是建筑条件
                 (Room room) => room.cavity.NumCells <= 240,  // 房间条件
                 1,  // times_required
                 string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, "240"),  // name
                 string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, "240"),  // description
                 null,  // stomp_in_conflict
                 null   // overrideConstraintConflictName
             );
        */

        // Token: 0x0400319B RID: 12699
        public static RoomConstraints.Constraint CEILING_HEIGHT_2 =
            new RoomConstraints.Constraint(null, (Room room) => 1 + room.cavity.maxY - room.cavity.minY >= 2, 1,
                string.Format(ROOMS.CRITERIA.CEILING_HEIGHT.NAME, "2"), string.Format(ROOMS.CRITERIA.CEILING_HEIGHT.DESCRIPTION, "2"), null, null);

        public static RoomConstraints.Constraint DECORATIVE_ITEM_0 =
            new RoomConstraints.Constraint((KPrefabID bc) => bc.HasTag(GameTags.Decoration), null, 0,
                string.Format(ROOMS.CRITERIA.DECORATIVE_ITEM.NAME, 0), string.Format(ROOMS.CRITERIA.DECORATIVE_ITEM.DESCRIPTION, 0), null, null);

        //*********************************************修改房间尺寸
        [HarmonyPatch(typeof(RoomType))]
        [HarmonyPatch(MethodType.Constructor)]
        [HarmonyPatch(new Type[] { typeof(string), typeof(string), typeof(string), typeof(string), typeof(string),
            typeof(RoomTypeCategory), typeof(RoomConstraints.Constraint), typeof(RoomConstraints.Constraint[]),
            typeof(RoomDetails.Detail[]), typeof(int), typeof(RoomType[]), typeof(bool), typeof(bool), typeof(string[]), typeof(int) })]
        public static class KitchenSizeModPatch
        {

            //********************************************
            public static void Postfix(RoomType __instance)
            {


                // 确保当前房间类型是 PlumbedBathroom卫生间
                if (__instance.Id == "PlumbedBathroom")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.PlumbedBathroomMaxSize;
                    int minSize = settings.PlumbedBathroomMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_64)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_12)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true,
                                (Room room) => room.cavity.NumCells >= minSize,
                                1,
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null,
                                null
                            );
                        }

                    }
                }

                // 确保当前房间类型是 Latrine公共厕所
                if (__instance.Id == "Latrine")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.LatrineMaxSize;
                    int minSize = settings.LatrineMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_64)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_12)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   //string.Format("Minimum Size: {0}", minSize), // 名称
                                   //string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 PrivateBedroom私人卧室
                if (__instance.Id == "Private Bedroom")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.PrivateBedroomMaxSize;
                    int minSize = settings.PrivateBedroomMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_64)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_24)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   //string.Format("Minimum Size: {0}", minSize), // 名称
                                   // string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                        if (__instance.additional_constraints[i] == RoomConstraints.CEILING_HEIGHT_4)
                        {
                            __instance.additional_constraints[i] = CEILING_HEIGHT_2;
                        }
                        if (__instance.additional_constraints[i] == RoomConstraints.DECORATIVE_ITEM_2)
                        {
                            __instance.additional_constraints[i] = DECORATIVE_ITEM_0;
                        }
                    }
                }

                // 确保当前房间类型是 Bedroom豪华宿舍
                if (__instance.Id == "Bedroom")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.BedroomMaxSize;
                    int minSize = settings.BedroomMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_64)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_12)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   // string.Format("Minimum Size: {0}", minSize), // 名称
                                   //string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                        if (__instance.additional_constraints[i] == RoomConstraints.CEILING_HEIGHT_4)
                        {
                            __instance.additional_constraints[i] = CEILING_HEIGHT_2;
                        }
                        if (__instance.additional_constraints[i] == RoomConstraints.DECORATIVE_ITEM)
                        {
                            __instance.additional_constraints[i] = DECORATIVE_ITEM_0;
                        }

                    }
                }

                // 确保当前房间类型是 Barracks宿舍
                if (__instance.Id == "Barracks")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.BarracksMaxSize;
                    int minSize = settings.BarracksMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_64)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_12)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   //string.Format("Minimum Size: {0}", minSize), // 名称
                                   //string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 BanquetHall宴会厅
                if (__instance.Id == "BanquetHall")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.BanquetHallMaxSize;
                    int minSize = settings.BanquetHallMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_120)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_32)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   //string.Format("Minimum Size: {0}", minSize), // 名称
                                   //string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 GreatHall高档餐厅
                if (__instance.Id == "GreatHall")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.GreatHallMaxSize;
                    int minSize = settings.GreatHallMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_120)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_32)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   //string.Format("Minimum Size: {0}", minSize), // 名称
                                   //string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 MessHall食堂
                if (__instance.Id == "MessHall")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.MessHallMaxSize;
                    int minSize = settings.MessHallMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_64)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_12)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   //string.Format("Minimum Size: {0}", minSize), // 名称
                                   //string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 Kitchen厨房
                if (__instance.Id == "Kitchen")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.KitchenMaxSize;
                    int minSize = settings.KitchenMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_96)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_12)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   //string.Format("Minimum Size: {0}", minSize), // 名称
                                   //string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 MassageClinic按摩诊所
                if (__instance.Id == "MassageClinic")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.MassageClinicMaxSize;
                    int minSize = settings.MassageClinicMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_64)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_12)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   //string.Format("Minimum Size: {0}", minSize), // 名称
                                   //string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 Hospital医院
                if (__instance.Id == "Hospital")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.HospitalMaxSize;
                    int minSize = settings.HospitalMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_96)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_12)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   // string.Format("Minimum Size: {0}", minSize), // 名称
                                   //string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 PowerPlant发电厂
                if (__instance.Id == "PowerPlant")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.PowerPlantMaxSize;
                    int minSize = settings.PowerPlantMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_120)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_12)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   //string.Format("Minimum Size: {0}", minSize), // 名称
                                   //string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 Farm温室
                if (__instance.Id == "Farm")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.FarmMaxSize;
                    int minSize = settings.FarmMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_96)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_12)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   //string.Format("Minimum Size: {0}", minSize), // 名称
                                   //string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 CreaturePen畜舍
                if (__instance.Id == "CreaturePen")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.CreaturePenMaxSize;
                    int minSize = settings.CreaturePenMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_96)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_12)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   //string.Format("Minimum Size: {0}", minSize), // 名称
                                   //  string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 Laboratory实验室
                if (__instance.Id == "Laboratory")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.LaboratoryMaxSize;
                    int minSize = settings.LaboratoryMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_120)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_32)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   //string.Format("Minimum Size: {0}", minSize), // 名称
                                   // string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 MachineShop机械站
                if (__instance.Id == "MachineShop")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.MachineShopMaxSize;
                    int minSize = settings.MachineShopMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_120)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_32)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   // string.Format("Minimum Size: {0}", minSize), // 名称
                                   // string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 RecRoom娱乐室
                if (__instance.Id == "RecRoom")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.RecRoomMaxSize;
                    int minSize = settings.RecRoomMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_96)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_12)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   //string.Format("Minimum Size: {0}", minSize), // 名称
                                   // string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 NatureReserve自然保护区
                if (__instance.Id == "NatureReserve")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.NatureReserveMaxSize;
                    int minSize = settings.NatureReserveMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_120)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_32)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   // string.Format("Minimum Size: {0}", minSize), // 名称
                                   // string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

                // 确保当前房间类型是 Park公园
                if (__instance.Id == "Park")
                {
                    // 获取用户在 UI 界面中设置的最大和最小值
                    var settings = POptions.ReadSettings<TestModSettings1>() ?? new TestModSettings1(); // 如果为空则使用默认值
                    int maxSize = settings.ParkMaxSize;
                    int minSize = settings.ParkMinSize;

                    for (int i = 0; i < __instance.additional_constraints.Length; i++)
                    {
                        // 修改最大空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MAXIMUM_SIZE_64)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells <= maxSize, // 房间条件
                                1, // times_required
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.NAME, maxSize.ToString()), // 名称
                                string.Format(ROOMS.CRITERIA.MAXIMUM_SIZE.DESCRIPTION, maxSize.ToString()), // 描述
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }

                        // 修改最小空间约束
                        if (__instance.additional_constraints[i] == RoomConstraints.MINIMUM_SIZE_12)
                        {
                            __instance.additional_constraints[i] = new RoomConstraints.Constraint(
                                (KPrefabID building) => true, // 建筑条件
                                (Room room) => room.cavity.NumCells >= minSize, // 房间条件
                                1, // times_required
                                   //string.Format("Minimum Size: {0}", minSize), // 名称
                                   //string.Format("Room must have at least {0} cells.", minSize), // 描述
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.NAME, minSize.ToString()),
                                string.Format(ROOMS.CRITERIA.MINIMUM_SIZE.DESCRIPTION, minSize.ToString()),
                                null, // stomp_in_conflict
                                null  // overrideConstraintConflictName
                            );
                        }
                    }
                }

            }

        }

    }
}















