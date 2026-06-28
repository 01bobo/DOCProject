using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace DOC_Project.PointerScanner;

public static class KnownAddressCatalog
{
    public static IReadOnlyList<KnownAddressEntry> Entries { get; } =
    [
        new(
            "PACKET_MANAGER_VTABLE",
            0x0100206C,
            "packet/vtable",
            "DOCProject/Dump/EkBilgi/ekbilgi.txt",
            "Ek bilgi notunda paket yönetim sınıfı VTable adresi olarak verilmiş."),
        new(
            "RECV_TARGET_FUNC_EKBILGI",
            0x00843F50,
            "packet/recv-function",
            "DOCProject/Dump/EkBilgi/ekbilgi.txt",
            "Ek bilgi notunda orijinal Recv fonksiyonu olarak verilmiş."),
        new(
            "PACKET_LAYOUT_LEN_OFFSET",
            0x00000000,
            "packet/layout",
            "DOCProject/Dump/EkBilgi/ekbilgi.txt",
            "Packet nesnesinde len alanı +0 offset olarak not edilmiş."),
        new(
            "PACKET_LAYOUT_DATA_OFFSET",
            0x00000004,
            "packet/layout",
            "DOCProject/Dump/EkBilgi/ekbilgi.txt",
            "Packet nesnesinde data pointer alanı +4 offset olarak not edilmiş."),

        new(
            "2613_KO_PTR_DLG_AMBIGUOUS",
            0x010FA8F4,
            "2613/pointer/dialog",
            "DOCProject/Dump/dump2/2613/2613 bilgiler.txt",
            "2613 notunda KO_PTR_DLG 0x010FA8F4 olarak geçiyor; aynı notta PTR_DLG 0x010FA8FC de var, bu yüzden ayrı belirsiz ipucu olarak tutulur."),
        new(
            "2613_KO_FMBS",
            0x0050DB70,
            "2613/function/fmbs",
            "DOCProject/Dump/dump2/2613/2613 bilgiler.txt",
            "2613 notunda KO_FMBS olarak verilmiş."),
        new(
            "2613_KO_LRCA",
            0x00812650,
            "2613/function/lrca",
            "DOCProject/Dump/dump2/2613/2613 bilgiler.txt",
            "2613 notunda KO_LRCA olarak verilmiş."),
        new(
            "2613_KO_SBCA",
            0x004F7490,
            "2613/function/sbca",
            "DOCProject/Dump/dump2/2613/2613 bilgiler.txt",
            "2613 notunda KO_SBCA olarak verilmiş."),
        new(
            "2613_KO_SBEC",
            0x010FA81C,
            "2613/pointer/sbec",
            "DOCProject/Dump/dump2/2613/2613 bilgiler.txt",
            "2613 notunda KO_SBEC olarak verilmiş."),
        new(
            "2613_KO_SELECTMOB",
            0x0080A340,
            "2613/function/select-mob",
            "DOCProject/Dump/dump2/2613/2613 bilgiler.txt",
            "2613 notunda KO_SELECTMOB olarak verilmiş."),
        new(
            "2613_KO_PTR_CHARACTER_SELECT_ENTER",
            0x007C0610,
            "2613/function/character-select-enter",
            "DOCProject/Dump/dump2/2613/2613 bilgiler.txt",
            "2613 notunda KO_PTR_CHARACTER_SELECT_ENTER olarak verilmiş."),
        new(
            "2613_KO_PTR_CHARACTER_SELECT_SKIP",
            0x007C2CD0,
            "2613/function/character-select-skip",
            "DOCProject/Dump/dump2/2613/2613 bilgiler.txt",
            "2613 notunda KO_PTR_CHARACTER_SELECT_SKIP olarak verilmiş."),
        new(
            "2613_KO_OFF_COP1",
            0x011DD3BC,
            "2613/offset/cop",
            "DOCProject/Dump/dump2/2613/2613 bilgiler.txt",
            "2613 notunda KO_OFF_COP1 olarak verilmiş."),
        new(
            "2613_KO_OFF_COP2",
            0x010FB688,
            "2613/offset/cop",
            "DOCProject/Dump/dump2/2613/2613 bilgiler.txt",
            "2613 notunda KO_OFF_COP2 olarak verilmiş."),
        new(
            "2613_RECV_SLOT",
            0x00000002,
            "2613/packet/vtable-slot",
            "DOCProject/Dump/dump2/2613/2613 bilgiler.txt",
            "2613 notunda CGameProcMain::MsgRecv için VT_Main slot index 2 olarak verilmiş."),
        new(
            "2613_MSG_RECV_ORIG",
            0x00844030,
            "2613/packet/recv-function",
            "DOCProject/Dump/dump2/2613/2613 bilgiler.txt",
            "2613 notunda MsgRecv orig olarak verilmiş.")
    ];
}
