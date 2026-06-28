using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace DOC_Project.PointerScanner;

public static class DefaultPointerCatalog
{
    public static PointerProfile CreateFromRecoveredDefaults() => new(
        Version: "recovered-defaults",
        UpdatedAt: DateTimeOffset.Now,
        Source: "Recovered_AORKing/KOXP/Constants/Address.cs",
        Values:
        [
            P("KO_PTR_MSGBOX", "F35CF0", PointerValueKind.PointerBase),
            P("KO_PTR_CHR", "F3DC60", PointerValueKind.PointerBase),
            P("KO_PTR_DLG", "F35D0C", PointerValueKind.PointerBase),
            P("KO_PTR_PKT", "F35CD8", PointerValueKind.PointerBase),
            P("KO_SND_FNC", "4A58F0", PointerValueKind.SendFunction),
            P("KO_PTR_FNCZ", "53ECE0", PointerValueKind.PointerBase),
            P("KO_PTR_SMMB", "F3DB4C", PointerValueKind.PointerBase),
            P("KO_PTR_SMMBFNC", "520A10", PointerValueKind.PointerBase),
            P("KO_PTR_FLDB", "F3DC5C", PointerValueKind.PointerBase),
            P("KO_PTR_FMBS", "50E010", PointerValueKind.PointerBase),
            P("KO_PERI_PTR", "7C86A0", PointerValueKind.PointerBase),
            P("KO_DEATH_EFFECT", "59CCE9", PointerValueKind.PatchAddress),
            P("KO_FAKE_ITEM", "5984A0", PointerValueKind.PatchAddress),
            P("KO_OFF_MSGBOX", "28", PointerValueKind.Offset),
            P("KO_OFF_INV", "1A8", PointerValueKind.Offset),
            P("KO_OFF_INV_START", "22C", PointerValueKind.Offset),
            P("KO_OFF_DURABILITY", "74", PointerValueKind.Offset),
            P("KO_OFF_INV_COUNT", "70", PointerValueKind.Offset),
            P("KO_OFF_INV_ITEM_ID", "68", PointerValueKind.Offset),
            P("KO_OFF_INV_ITEM_EX", "6C", PointerValueKind.Offset),
            P("KO_OFF_ID", "718", PointerValueKind.Offset),
            P("KO_OFF_NAME", "720", PointerValueKind.Offset),
            P("KO_OFF_NAME_LEN", "730", PointerValueKind.Offset),
            P("KO_OFF_HP", "754", PointerValueKind.Offset),
            P("KO_OFF_MAX_HP", "750", PointerValueKind.Offset),
            P("KO_OFF_MP", "C48", PointerValueKind.Offset),
            P("KO_OFF_MAX_MP", "C44", PointerValueKind.Offset),
            P("KO_OFF_CLASS", "748", PointerValueKind.Offset),
            P("KO_OFF_EXP", "C60", PointerValueKind.Offset),
            P("KO_OFF_MAX_EXP", "C58", PointerValueKind.Offset),
            P("KO_OFF_LVL", "74C", PointerValueKind.Offset),
            P("KO_OFF_GOLD", "C54", PointerValueKind.Offset),
            P("KO_OFF_WEIGHT", "C78", PointerValueKind.Offset),
            P("KO_OFF_MAX_WEIGHT", "C70", PointerValueKind.Offset),
            P("KO_OFF_ATTACK", "CAC", PointerValueKind.Offset),
            P("KO_OFF_DEFENCE", "CB4", PointerValueKind.Offset),
            P("KO_OFF_STATP", "C44", PointerValueKind.Offset),
            P("KO_OFF_HPP", "C8C", PointerValueKind.Offset),
            P("KO_OFF_MPP", "CA4", PointerValueKind.Offset),
            P("KO_OFF_STRP", "C84", PointerValueKind.Offset),
            P("KO_OFF_INTP", "C9C", PointerValueKind.Offset),
            P("KO_OFF_DEXP", "C94", PointerValueKind.Offset),
            P("KO_OFF_MOVE", "10B8", PointerValueKind.Offset),
            P("KO_OFF_MOVETYPE", "444", PointerValueKind.Offset),
            P("KO_OFF_MOUSE_X", "10C4", PointerValueKind.Offset),
            P("KO_OFF_MOUSE_Y", "10CC", PointerValueKind.Offset),
            P("KO_OFF_MOUSE_Z", "10C8", PointerValueKind.Offset),
            P("KO_OFF_X", "EC", PointerValueKind.Offset),
            P("KO_OFF_Y", "F4", PointerValueKind.Offset),
            P("KO_OFF_Z", "F0", PointerValueKind.Offset),
            P("KO_OFF_STATE", "438", PointerValueKind.Offset),
            P("KO_OFF_TARGET_MOVE", "3AC", PointerValueKind.Offset),
            P("KO_OFF_TARGET_STATU", "270", PointerValueKind.Offset),
            P("KO_OFF_STEALTH", "3E8", PointerValueKind.Offset),
            P("KO_FNCZ", "53EDA0", PointerValueKind.SendFunction),
            P("KO_OFF_WH", "758", PointerValueKind.Offset),
            P("KO_OFF_MOB", "6D4", PointerValueKind.Offset),
            P("KO_OFF_ZONE", "CE8", PointerValueKind.Offset),
            P("KO_OFF_NATION", "778", PointerValueKind.Offset),
            P("KO_OFF_LOOT", "948", PointerValueKind.Offset),
            P("KO_OFF_SKILL_BASE", "21C", PointerValueKind.Offset),
            P("KO_OFF_USE_SKILL_BASE", "21C", PointerValueKind.Offset),
            P("KO_OFF_USE_SKILL_ID", "14C", PointerValueKind.Offset),
            P("KO_OFF_PT", "340", PointerValueKind.Offset),
            P("KO_OFF_PTBASE", "238", PointerValueKind.Offset),
            P("KO_OFF_PTCOUNT", "344", PointerValueKind.Offset),
            P("KO_OFF_PTHP", "18", PointerValueKind.Offset),
            P("KO_OFF_DC", "A0", PointerValueKind.Offset),
            P("KO_OFF_PET_ID", "F74", PointerValueKind.Offset)
        ]);

    private static PointerValue P(string name, string hex, PointerValueKind kind) =>
        new(name, hex, kind, "recovered-default", "unvalidated");
}
