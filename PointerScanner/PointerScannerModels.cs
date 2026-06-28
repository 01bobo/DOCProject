using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace DOC_Project.PointerScanner;

public enum PointerValueKind
{
    PointerBase,
    SendFunction,
    Offset,
    PatchAddress,
    Unknown
}

public sealed record PointerValue(
    string Name,
    string HexValue,
    PointerValueKind Kind,
    string Source,
    string ValidationState,
    string? Notes = null);

public sealed record PointerProfile(
    string Version,
    DateTimeOffset UpdatedAt,
    string Source,
    IReadOnlyList<PointerValue> Values);

public sealed record DumpFileInfo(
    string FileName,
    string FullPath,
    long Size,
    DateTimeOffset LastWriteTime);

public sealed record PeSectionInfo(
    string Name,
    uint VirtualAddress,
    uint VirtualSize,
    uint RawPointer,
    uint RawSize,
    uint Characteristics);

public sealed record PointerCandidate(
    string Pattern,
    uint FileOffset,
    uint ReferencedAddress,
    string Confidence,
    string Notes,
    string? MatchedMigration = null,
    uint InstructionVa = 0,
    string RefType = "",
    string? TargetSymbol = null,
    int Score = 0);

public sealed record AddressMigrationEntry(
    string Name,
    uint OldAddress,
    uint NewAddress,
    string Category,
    string Notes);

public sealed record KnownAddressEntry(
    string Name,
    uint Address,
    string Category,
    string Source,
    string Notes);

public sealed record AddressReferenceSummary(
    string Name,
    uint Address,
    string Category,
    int ReferenceCount,
    uint? FirstFileOffset,
    string Source,
    string Notes,
    string? Symbol = null,
    string Confidence = "",
    int Score = 0);

// Stage 3: every migration entry is validated against the live build evidence.
public sealed record MigrationValidation(
    string Name,
    uint OldAddress,
    uint NewAddress,
    string Category,
    int NewAddressRefs,
    int OldAddressRefs,
    string Status,
    int Score,
    string? Symbol,
    string Notes);

// Stage 2/3: the most-referenced in-image addresses, surfaced for discovery.
public sealed record TopReferencedAddress(
    uint Address,
    int ReferenceCount,
    uint? FirstFileOffset,
    string RefKinds,
    string? Symbol,
    string? MatchedName);

// Stage 1/2: strings that are actually loaded by code (cross-referenced), not raw noise.
public sealed record StringReference(
    string Text,
    uint Va,
    int XrefCount,
    string? Symbol);

public sealed record DumpCompanionInfo(
    string FileName,
    string FullPath,
    long Size,
    string Kind,
    IReadOnlyList<string> Hints);

public sealed record DumpAnalysisResult(
    DumpFileInfo Dump,
    string FileType,
    ushort Machine,
    bool IsPE,
    uint ImageBase32,
    uint SizeOfImage,
    IReadOnlyList<PeSectionInfo> Sections,
    IReadOnlyList<PointerCandidate> PointerCandidates,
    IReadOnlyList<AddressMigrationEntry> AddressMigrations,
    IReadOnlyList<KnownAddressEntry> KnownAddresses,
    IReadOnlyList<AddressReferenceSummary> AddressReferenceSummary,
    IReadOnlyList<MigrationValidation> MigrationValidations,
    IReadOnlyList<TopReferencedAddress> TopReferencedAddresses,
    IReadOnlyList<StringReference> ReferencedStrings,
    IReadOnlyList<DumpCompanionInfo> CompanionFiles,
    IReadOnlyList<string> StringHints,
    int SymbolCount,
    string? SymbolSource,
    IReadOnlyList<string> Warnings);

// Stage 4: auto-generated migration table from two builds aligned by symbol name.
public sealed record DumpDiffEntry(
    string Symbol,
    uint OldAddress,
    uint NewAddress,
    long Delta,
    string Status);

public sealed record DumpDiffResult(
    string OldImage,
    string NewImage,
    int OldSymbolCount,
    int NewSymbolCount,
    int ComparedSymbols,
    int MovedCount,
    int SameCount,
    IReadOnlyList<DumpDiffEntry> Entries,
    IReadOnlyList<string> GeneratedCatalog,
    IReadOnlyList<string> Warnings);

// Offset Tracker: per-offset access frequency in a single build (Layer 1 self-validation).
public sealed record OffsetUsage(
    string Name,
    uint Offset,
    int Frequency,
    string Status,
    string? Note);

public sealed record OffsetValidationResult(
    string Image,
    int TotalOffsets,
    int Used,
    int Rare,
    int Absent,
    IReadOnlyList<OffsetUsage> Offsets,
    IReadOnlyList<string> Warnings);

// Offset Tracker: base'e özel (CHR pointer'ından okunan) offset doğrulaması.
public sealed record BaseOffsetUsage(
    string Name,
    uint Offset,
    int BaseFrequency,      // sadece bu base register'ından okunma sayısı
    int GlobalFrequency,    // kıyas için: kodun tamamında [reg+disp] sıklığı
    string Status,          // base-used | global-only | absent | bad-hex | too-small
    string? Note);

public sealed record BaseOffsetResult(
    string Image,
    string BasePointer,
    uint BaseVa,
    int Total,
    int BaseUsed,
    int GlobalOnly,
    int Absent,
    IReadOnlyList<BaseOffsetUsage> Offsets,
    IReadOnlyList<string> Warnings);

// Offset Tracker: iki base'e (CHR + FLDB) göre sınıflandırma.
public sealed record DualOffsetUsage(
    string Name,
    uint Offset,
    int ChrFrequency,
    int FldbFrequency,
    int GlobalFrequency,
    string Class,           // common | chr-only | fldb-only | neither | bad-hex | too-small
    string? Note);

public sealed record DualOffsetResult(
    string Image,
    string ChrPointer, uint ChrVa,
    string FldbPointer, uint FldbVa,
    int Total, int Common, int ChrOnly, int FldbOnly, int Neither,
    IReadOnlyList<DualOffsetUsage> Offsets,
    IReadOnlyList<string> Warnings);

// Offset Tracker: cross-build tracking of each known offset (Layers 1+2).
public sealed record OffsetShift(
    string Name,
    uint OldOffset,
    uint? NewOffset,
    int OldFrequency,
    int NewFrequency,
    long? Delta,
    string Status);

public sealed record OffsetTrackResult(
    string OldImage,
    string NewImage,
    long? DominantShift,
    int Unchanged,
    int Shifted,
    int Missing,
    IReadOnlyList<OffsetShift> Offsets,
    IReadOnlyList<string> Warnings);

// Stage 4: live verification against the running client.
public sealed record LiveVerifyEntry(
    string Name,
    string HexValue,
    PointerValueKind Kind,
    bool Read,
    uint? Value,
    string Status);

public sealed record LiveVerifyResult(
    bool ProcessFound,
    int? ProcessId,
    string? ProcessName,
    string ModuleBaseHex,
    int Checked,
    int Readable,
    IReadOnlyList<LiveVerifyEntry> Entries,
    IReadOnlyList<string> Warnings);
