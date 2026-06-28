using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace DOC_Project.PointerScanner;

public static class AddressMigrationCatalog
{
    public static IReadOnlyList<AddressMigrationEntry> KnownMigrations { get; } =
    [
        M("KO_PTR_CHR", "010FA834", "01105840", "pointer/character", "2613 bilgiler.txt: PTR_CHR / KO_PTR_CHR."),
        M("DATA_010FA83C", "010FA83C", "01105848", "global/data", "2613 çevresi; henüz isimlendirilmedi."),
        M("KO_FLDB", "010FA840", "0110584C", "pointer/fldb", "2613 bilgiler.txt: KO_FLDB."),
        M("ADDR_CHRSEL_SLOT", "010FA844", "01105850", "ui/character-select", "Karakter slot adresi olarak işaretlendi."),
        M("DATA_010FA848", "010FA848", "01105854", "global/data", "2613 çevresi; henüz isimlendirilmedi."),
        M("DATA_010FA8E8", "010FA8E8", "011058E8", "global/data", "2613 proc/global bloğu; henüz isimlendirilmedi."),
        M("S_P_PROC_MAIN_OR_PTR_DLG", "010FA8FC", "011058FC", "pointer/proc-main-dialog", "2613 bilgiler.txt: PTR_DLG, s_pProcMain ve KO_PTR_INTRO burada geçiyor; KO_PTR_DLG için 0x010FA8F4 bilgisi ayrıca belirsiz."),
        M("S_P_PROC_CHR_SELECT", "010FA900", "01105900", "pointer/proc-character-select", "2613 bilgiler.txt: s_pProcChrSelect."),
        M("S_P_PROC_INTRO", "010FA904", "01105904", "pointer/proc-intro", "2613 bilgiler.txt: s_pProcIntro."),
        M("S_P_PROC_LOGO", "010FA908", "01105908", "pointer/proc-logo", "2613 bilgiler.txt: s_pProcLogo."),
        M("S_P_PROC", "010FA90C", "0110590C", "pointer/proc", "2613 bilgiler.txt: s_pProc."),
        M("S_P_PROC_NEXT", "010FA910", "01105910", "pointer/proc-next", "2613 bilgiler.txt: s_pProcNext."),
        M("KO_PTR_PKT", "010FA914", "01105914", "pointer/packet", "2613 bilgiler.txt: PTR_PKT / KO_PTR_PKT."),
        M("DATA_010FA91C", "010FA91C", "0110591C", "global/data", "2613 proc/global bloğu; henüz isimlendirilmedi."),
        M("DATA_010FA23C", "010FA23C", "0110523C", "global/data", "Kullanıcı verisi: eski -> yeni adres."),
        M("DATA_010EFC78", "010EFC78", "010FAC78", "global/data", "Kullanıcı verisi: eski -> yeni adres."),
        M("DATA_010E2BCC", "010E2BCC", "010EDBCC", "global/data", "Kullanıcı verisi: eski -> yeni adres."),
        M("DATA_010E2BDC", "010E2BDC", "010EDBDC", "global/data", "Kullanıcı verisi: eski -> yeni adres."),
        M("DATA_010E2BE0", "010E2BE0", "010EDBE0", "global/data", "Kullanıcı verisi: eski -> yeni adres."),

        M("FUNC_006CE620", "006CE620", "006CE5E0", "function", "Kod/fonksiyon migration adayı."),
        M("KO_SND_FNC", "006FD700", "006FD6C0", "function/send", "2613 bilgiler.txt: FNC_SND / KO_SND_FNC."),
        M("FUNC_007AF2D0", "007AF2D0", "007AF670", "function", "Kod/fonksiyon migration adayı."),
        M("FUNC_00900B60", "00900B60", "00903770", "function", "Kod/fonksiyon migration adayı."),
        M("FUNC_009B9180", "009B9180", "009BC320", "function", "Kod/fonksiyon migration adayı."),
        M("FUNC_009F09A0", "009F09A0", "009F3D90", "function", "Kod/fonksiyon migration adayı."),
        M("FUNC_00BC4660", "00BC4660", "00BCB6F0", "function", "Kod/fonksiyon migration adayı."),
        M("FUNC_00BC48C0", "00BC48C0", "00BCB950", "function", "Kod/fonksiyon migration adayı."),
        M("FUNC_00BC4F60", "00BC4F60", "00BCBFF0", "function", "Kod/fonksiyon migration adayı."),
        M("FUNC_00BCD3B0", "00BCD3B0", "00BD4470", "function", "Kod/fonksiyon migration adayı."),
        M("FUNC_00BEB9E0", "00BEB9E0", "00BF2E50", "function", "Kod/fonksiyon migration adayı."),
        M("FUNC_00C74770", "00C74770", "00C7C080", "function", "Kod/fonksiyon migration adayı."),
        M("FUNC_00C83510", "00C83510", "00C8B270", "function", "Kod/fonksiyon migration adayı."),
        M("FUNC_004D95F0", "004D95F0", "004D95F0", "function/same", "Aynı kaldığı belirtilmiş adres."),

        M("VT_NOTICE", "00FF8454", "01002454", "vtable/ui", "Notice vtable migration adayı."),
        M("VT_00FF862C", "00FF862C", "0100262C", "vtable/ui", "UI vtable migration adayı."),
        M("VT_Intro", "01000328", "0100A500", "vtable/intro", "2613 bilgiler.txt: VT_Intro."),
        M("VT_ChrSel", "01000854", "0100AA48", "vtable/character-select", "2613 bilgiler.txt: VT_ChrSel."),
        M("VT_Logo", "010008D8", "0100AACC", "vtable/logo", "2613 bilgiler.txt: VT_Logo."),
        M("VT_Main", "010021C4", "0100C3D4", "vtable/main", "2613 bilgiler.txt: VT_Main; MsgRecv slot index 2 olarak not edilmiş."),
        M("VT_CUIINVENTORY", "0101350C", "0101DCB8", "vtable/inventory", "Inventory panel vtable migration adayı."),
        M("VT_CUILOGININTRO", "01015974", "010202B4", "vtable/login", "Login intro vtable migration adayı."),
        M("VT_01016BF0", "01016BF0", "01021580", "vtable/ui", "UI vtable migration adayı."),
        M("VT_01019834", "01019834", "0102423C", "vtable/ui", "UI vtable migration adayı."),
        M("VT_CUICAPTCHA", "010080F8", "01012614", "vtable/login", "Captcha UI vtable migration adayı."),
        M("VT_CUICHARSELECT", "01009A60", "01013F40", "vtable/character-select", "Character select UI vtable migration adayı."),
        M("VT_CUIEventNotice", "0100F2AC", "01019974", "vtable/ui", "Event notice UI vtable migration adayı."),
        M("VT_CUILogInNotice", "01015B38", "01020478", "vtable/login", "Login notice UI vtable migration adayı."),
        M("VT_CUIMsgBoxOk", "01017E90", "01022844", "vtable/ui", "Message box OK vtable migration adayı."),
        M("VT_CUIOTPSEND", "01019F50", "01024990", "vtable/login/otp", "OTP dialog vtable migration adayı.")
    ];

    private static AddressMigrationEntry M(
        string name,
        string oldAddress,
        string newAddress,
        string category,
        string notes) =>
        new(
            name,
            Convert.ToUInt32(oldAddress, 16),
            Convert.ToUInt32(newAddress, 16),
            category,
            notes);
}
