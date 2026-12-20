using System;

namespace BeOCD.House01
{
    // Phân loại bằng mã vật phẩm, độc lập với ngôn ngữ hiển thị.
    public static class ItemSound
    {
        public static string Family(string id)
        {
            if (string.IsNullOrEmpty(id)) return "";
            bool Prefix(string prefix) => id.StartsWith(prefix, StringComparison.Ordinal);

            if (Prefix("BK_") || Prefix("IT_16_") || id == "BR_06") return "Book";
            if (Prefix("Cup")) return "Cup";
            if (Prefix("Pillow") || Prefix("PILLOW_") || Prefix("IT_13_") ||
                Prefix("Towel") || Prefix("Socks") || Prefix("Briefs") ||
                Prefix("Belt") || Prefix("Denim") || Prefix("BOOT_")) return "Fabric";

            return id switch
            {
                "KT_11" or "KT_12" or "DS_07" or "DS_08" or "BTH_05" or "BT_05" => "Cup",
                "Cookies" or "KT_07" or "KT_08" or "KT_20" or "DS_01" or "DS_02" or
                "DS_03" or "DS_04" or "V3_60" or "V3_61" or "V3_62" or "V3_63" or
                "V3_80" or "V3_81" or "BTH_03" => "Plate",
                "Teapot" or "Plant" or "Pothos" or "KT_09" or "KT_10" or "KT_31" or
                "DS_05" or "DS_06" or "V3_64" or "V3_65" or "BTH_25" => "Ceramic",

                "Flowers" or "KT_13" or "KT_23" or "KT_25" or "KT_26" or "KT_27" or
                "KT_28" or "KT_32" or "KV_06" or "BT_02" or "BT_13" or "BTH_23" => "Glass",

                "KT_05" or "KT_06" or "KT_22" or "KT_29" or "CT_01" or "CT_02" or
                "CT_03" or "CT_04" or "CT_07" or "KV_02" or "KV_07" or "KV_08" or
                "KV_09" or "V3_66" or "V3_67" or "V3_68" or "V3_69" or "V3_70" or
                "V3_71" or "V3_72" or "V3_73" or "V3_78" or "V3_79" or "IT_10" => "Metal",

                "Tray" or "Basket" or "Rattan" or "Photo" or "Art0" or "Art1" or
                "Landscape" or "Domino" or "Pencils" or "KT_15" or "KT_24" or "CT_05" or
                "CT_06" or "CT_08" or "KV_03" or "V3_74" or "V3_75" or "V3_76" or
                "V3_77" or "IT_14" or "IT_18" or "BR_12" or "BTH_02" or "BTH_28" => "Wood",

                "Shirt" or "Throw" or "FoldCoral" or "IT_08" or "IT_09" or "IT_11" or
                "IT_17" or "BR_01" or "BR_07" or "BR_09" or "BR_10" or "BR_11" or
                "KT_30" or "KV_04" or "KV_10" or "KV_11" or "KV_12" or "BTH_09" or
                "BTH_10" or "BTH_11" or "BTH_12" or "BTH_16" or "BTH_24" or "BTH_29" or
                "BTH_30" or "BTH_31" or "BTH_32" or "BTH_33" or "BTH_34" or "BTH_35" or
                "CL_07" or "CL_08" or "CL_10" => "Fabric",

                "Cards" or "BR_04" or "KT_04" or "KT_17" or "KV_01" or "KV_05" or
                "BTH_13" or "BTH_14" or "BTH_15" or "BTH_39" or "CL_11" => "Paper",

                "KT_16" or "BTH_04" or "BTH_06" or "BTH_07" or "BTH_08" or "BTH_17" or
                "BTH_18" or "BTH_19" or "BT_03" or "BT_04" or "BT_11" or "BT_12" or
                "BT_15" or "BT_16" or "CL_01" or "CL_02" or "CL_03" or "CL_04" or
                "CL_05" or "CL_06" => "Bottle",

                // Đồ nhựa, điện tử và vật phẩm chưa có nhóm riêng.
                _ => ""
            };
        }
    }
}
