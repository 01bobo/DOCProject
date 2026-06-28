// Pointer & Offset Scanner sekmesi — /api/pointer-scanner/* uçlarını çağırır.
document.addEventListener('DOMContentLoaded', () => {
    const out = document.getElementById('psOutput');
    if (!out) return;

    const hex = n => '0x' + Number(n).toString(16).toUpperCase();
    const bareHex = n => Number(n).toString(16).toUpperCase();
    const mb = n => (Number(n) / 1048576).toFixed(1) + ' MB';
    const show = lines => { out.textContent = lines.filter(x => x !== undefined && x !== null).join('\n'); };

    async function post(url, body) {
        out.textContent = 'Çalışıyor...';
        const res = await fetch(url, {
            method: 'POST',
            headers: body ? { 'Content-Type': 'application/json' } : undefined,
            body: body ? JSON.stringify(body) : undefined
        });
        const data = await res.json();
        if (!res.ok) throw new Error(data.error || ('HTTP ' + res.status));
        return data;
    }

    function bind(id, fn) {
        document.getElementById(id)?.addEventListener('click', () => fn().catch(e => { out.textContent = e.message; }));
    }

    // ---- DUMP ANALİZ ET (tam detaylı) ----
    bind('psAnalyze', async () => {
        const r = await post('/api/pointer-scanner/analyze', { fullPath: null });
        const c = r.pointerCandidates || [];
        const migMatches = c.filter(x => x.confidence === 'migration-match');
        const refStr = r.referencedStrings || [];
        const mv = r.migrationValidations || [];
        const top = r.topReferencedAddresses || [];
        const ars = r.addressReferenceSummary || [];
        const mig = r.addressMigrations || [];
        const known = r.knownAddresses || [];
        const comp = r.companionFiles || [];
        show([
            `Dosya: ${r.dump.fileName} (${mb(r.dump.size)})`,
            `Tip: ${r.fileType}`,
            `PE: ${r.isPE ? 'evet' : 'hayır'} · Machine: ${hex(r.machine)}`,
            `ImageBase: ${hex(r.imageBase32)} · SizeOfImage: ${hex(r.sizeOfImage)}`,
            `IDA sembolleri: ${r.symbolCount}${r.symbolSource ? ' (' + r.symbolSource + ')' : ' (yok)'}`,
            '',
            `Sections (${r.sections.length}):`,
            ...r.sections.slice(0, 16).map(s => `- ${s.name} VA=${hex(s.virtualAddress)} Raw=${hex(s.rawPointer)} Size=${hex(s.rawSize)}`),
            '',
            `Pointer adayları (${c.length}, ilk 30) — instr VA · ref · tip · sembol:`,
            ...c.slice(0, 30).map(x => `- ${x.pattern} @${hex(x.instructionVa)} ref=${hex(x.referencedAddress)} · ${x.refType} · ${x.confidence}${x.targetSymbol ? ' · ' + x.targetSymbol : ''}`),
            '',
            `Kod tarafından kullanılan stringler (${refStr.length}, ilk 20):`,
            ...refStr.slice(0, 20).map(s => `- "${s.text}" @${hex(s.va)} · xref=${s.xrefCount}${s.symbol ? ' · ' + s.symbol : ''}`),
            '',
            `Migration doğrulama (${mv.length}) — sorunlu önce:`,
            ...(mv.length ? mv.slice(0, 30).map(m => `- [${m.status}] ${m.name}: ${hex(m.oldAddress)}→${hex(m.newAddress)} · yeniRef=${m.newAddressRefs} eskiRef=${m.oldAddressRefs}${m.symbol ? ' · ' + m.symbol : ''}`) : ['- Yok']),
            '',
            `En çok referans alan adresler (${top.length}, top 30):`,
            ...top.slice(0, 30).map(t => `- ${hex(t.address)} · refs=${t.referenceCount} · ${t.refKinds}${t.matchedName ? ' · ' + t.matchedName : ''}${t.symbol ? ' · ' + t.symbol : ''}`),
            '',
            `Address reference summary (${ars.length}, top 30):`,
            ...ars.slice(0, 30).map(s => `- ${s.name}: ${hex(s.address)} · refs=${s.referenceCount} · ${s.confidence}${s.firstFileOffset !== null && s.firstFileOffset !== undefined ? ' · first=' + hex(s.firstFileOffset) : ''} · ${s.category}`),
            '',
            `Migration matches (${migMatches.length}, ilk 30):`,
            ...(migMatches.length ? migMatches.slice(0, 30).map(x => `- ${x.matchedMigration} @ file=${hex(x.fileOffset)}`) : ['- Henüz eşleşme yok']),
            '',
            `Known old→new adresler (${mig.length}, ilk 20):`,
            ...mig.slice(0, 20).map(m => `- ${m.name}: ${hex(m.oldAddress)} → ${hex(m.newAddress)} · ${m.category}`),
            '',
            `Known packet/hook ipuçları (${known.length}):`,
            ...(known.length ? known.map(k => `- ${k.name}: ${hex(k.address)} · ${k.category}`) : ['- Yok']),
            '',
            `Companion analiz dosyaları (${comp.length}):`,
            ...(comp.length ? comp.map(f => `- ${f.fileName} · ${f.kind} · ${mb(f.size)}`) : ['- Yok']),
            '',
            `Uyarılar:`,
            ...(r.warnings && r.warnings.length ? r.warnings.map(w => '- ' + w) : ['- Yok'])
        ]);

        // Doğrulanan migration'ları "pointers.json'a YAZ" kutusuna AD=HEX olarak otomatik doldur.
        const at = document.getElementById('psApplyText');
        if (at) {
            at.value = mv
                .filter(m => m.status === 'verified' || m.status === 'verified-same')
                .map(m => `${m.name}=${bareHex(m.newAddress)}`)
                .join('\n');
        }
    });

    // ---- İKİ DUMP KARŞILAŞTIR ----
    bind('psDiff', async () => {
        const r = await post('/api/pointer-scanner/diff', { oldPath: null, newPath: null });
        show([
            `Eski: ${r.oldImage} (${r.oldSymbolCount} sembol)`,
            `Yeni: ${r.newImage} (${r.newSymbolCount} sembol)`,
            `Ortak kararlı sembol: ${r.comparedSymbols} · Taşınan: ${r.movedCount} · Aynı: ${r.sameCount}`,
            '',
            `Taşınan adresler (ilk 40):`,
            ...(r.entries && r.entries.length ? r.entries.slice(0, 40).map(e => `- ${e.symbol}: ${hex(e.oldAddress)} → ${hex(e.newAddress)} (Δ${e.delta})`) : ['- Yok']),
            '',
            `Otomatik migration kataloğu (kopyalanabilir, ilk 40):`,
            ...(r.generatedCatalog && r.generatedCatalog.length ? r.generatedCatalog.slice(0, 40) : ['- Yok']),
            '',
            `Uyarılar:`,
            ...(r.warnings && r.warnings.length ? r.warnings.map(w => '- ' + w) : ['- Yok'])
        ]);
    });

    // ---- OFFSET DOĞRULA (tek build) ----
    bind('psValidate', async () => {
        const r = await post('/api/pointer-scanner/offsets/validate', { fullPath: null });
        const o = r.offsets || [];
        show([
            `Build: ${r.image}`,
            `Toplam: ${r.totalOffsets} · used: ${r.used} · rare: ${r.rare} · absent: ${r.absent}`,
            '',
            `Şüpheli (absent/rare) önce:`,
            ...o.filter(x => x.status === 'absent' || x.status === 'rare').map(x => `- [${x.status}] ${x.name} = ${hex(x.offset)} · freq=${x.frequency}${x.note ? ' · ' + x.note : ''}`),
            '',
            `Doğrulanan (used, ilk 30):`,
            ...o.filter(x => x.status === 'used').slice(0, 30).map(x => `- ${x.name} = ${hex(x.offset)} · freq=${x.frequency}`),
            '',
            `Uyarılar:`,
            ...(r.warnings && r.warnings.length ? r.warnings.map(w => '- ' + w) : ['- Yok'])
        ]);
    });

    // ---- DUMP'TA OFFSET ARA (harici offset seti doğrula, salt-okunur) ----
    bind('psQuery', async () => {
        const text = document.getElementById('psQueryText')?.value || '';
        const values = {};
        text.split('\n').forEach(line => {
            const i = line.indexOf('=');
            if (i > 0) {
                const name = line.slice(0, i).trim();
                const hx = line.slice(i + 1).trim();
                if (name && hx) values[name] = hx;
            }
        });
        const n = Object.keys(values).length;
        if (!n) { out.textContent = 'Sorgulanacak offset yok (her satır AD=HEX olmalı).'; return; }
        const r = await post('/api/pointer-scanner/offsets/query', { values, fullPath: null });
        const o = r.offsets || [];
        show([
            `Build: ${r.image}`,
            `Sorgulanan: ${r.totalOffsets} · used: ${r.used} · rare: ${r.rare} · absent: ${r.absent}`,
            '',
            `Sonuçlar (sık → seyrek):`,
            ...o.map(x => `- [${x.status}] ${x.name} = ${hex(x.offset)} · freq=${x.frequency}${x.note ? ' · ' + x.note : ''}`),
            '',
            `Yorum: used = bu build'de gerçekten kullanılıyor · rare = nadir (şüpheli) · absent = bu build'e ait değil / yanlış.`
        ]);
    });

    // ---- BASE'DEN ARA (offset gerçekten KO_PTR_CHR base'inden mi okunuyor?) ----
    bind('psQueryBase', async () => {
        const text = document.getElementById('psQueryText')?.value || '';
        const values = {};
        text.split('\n').forEach(line => {
            const i = line.indexOf('=');
            if (i > 0) {
                const name = line.slice(0, i).trim();
                const hx = line.slice(i + 1).trim();
                if (name && hx) values[name] = hx;
            }
        });
        const n = Object.keys(values).length;
        if (!n) { out.textContent = 'Sorgulanacak offset yok (her satır AD=HEX olmalı).'; return; }

        const baseRaw = (document.getElementById('psBasePtr')?.value || 'KO_PTR_CHR').trim();
        const isVa = /^(0x)?[0-9a-fA-F]+$/.test(baseRaw);
        const body = { values, fullPath: null };
        if (isVa) body.baseVa = baseRaw; else body.basePointer = baseRaw;

        const r = await post('/api/pointer-scanner/offsets/query-base', body);
        const o = r.offsets || [];
        show([
            `Build: ${r.image}`,
            `Base: ${r.basePointer} @ 0x${(r.baseVa >>> 0).toString(16).toUpperCase()}`,
            `Sorgulanan: ${r.total} · base-used: ${r.baseUsed} · global-only: ${r.globalOnly} · absent: ${r.absent}`,
            '',
            `Sonuçlar (base-freq ↓):`,
            ...o.map(x => `- [${x.status}] ${x.name} = ${hex(x.offset)} · base=${x.baseFrequency} · global=${x.globalFrequency}${x.note ? ' · ' + x.note : ''}`),
            '',
            `Yorum: base-used = gerçekten ${r.basePointer} base'inden okunuyor (DOĞRU alan) · global-only = kodda var ama başka struct'tan · absent = yok.`,
            ...(r.warnings && r.warnings.length ? ['', 'Uyarılar:', ...r.warnings.map(w => '- ' + w)] : [])
        ]);
    });

    // ---- CHR + FLDB ANALİZ (iki base'e göre sınıflandır) ----
    bind('psQueryDual', async () => {
        const text = document.getElementById('psQueryText')?.value || '';
        const values = {};
        text.split('\n').forEach(line => {
            const i = line.indexOf('=');
            if (i > 0) {
                const name = line.slice(0, i).trim();
                const hx = line.slice(i + 1).trim();
                if (name && hx) values[name] = hx;
            }
        });
        const n = Object.keys(values).length;
        if (!n) { out.textContent = 'Sorgulanacak offset yok (her satır AD=HEX olmalı).'; return; }

        const isVa = s => /^(0x)?[0-9a-fA-F]+$/.test(s);
        const chrRaw = (document.getElementById('psBasePtr')?.value || 'KO_PTR_CHR').trim();
        const fldbRaw = (document.getElementById('psFldbPtr')?.value || 'KO_PTR_FLDB').trim();
        const body = { values, fullPath: null };
        if (isVa(chrRaw)) body.chrVa = chrRaw; else body.chrPointer = chrRaw;
        if (isVa(fldbRaw)) body.fldbVa = fldbRaw; else body.fldbPointer = fldbRaw;

        const r = await post('/api/pointer-scanner/offsets/query-dual', body);
        const o = r.offsets || [];
        const u = v => '0x' + (v >>> 0).toString(16).toUpperCase();
        show([
            `Build: ${r.image}`,
            `CHR: ${r.chrPointer} @ ${u(r.chrVa)} · FLDB: ${r.fldbPointer} @ ${u(r.fldbVa)}`,
            `common: ${r.common} · chr-only: ${r.chrOnly} · fldb-only: ${r.fldbOnly} · neither: ${r.neither}`,
            '',
            `Sonuçlar:`,
            ...o.map(x => `- [${x.class}] ${x.name} = ${hex(x.offset)} · chr=${x.chrFrequency} · fldb=${x.fldbFrequency} · global=${x.globalFrequency}`),
            '',
            `common = oyuncu+entity ortak alan · chr-only = oyuncuya özel · fldb-only = entity/mob · neither = float/başka struct.`,
            ...(r.warnings && r.warnings.length ? ['', 'Uyarılar:', ...r.warnings.map(w => '- ' + w)] : [])
        ]);
    });

    // ---- OFFSET TAKİP (2 build) ----
    bind('psTrack', async () => {
        const r = await post('/api/pointer-scanner/offsets/track', { oldPath: null, newPath: null });
        const o = r.offsets || [];
        show([
            `Eski: ${r.oldImage} → Yeni: ${r.newImage}`,
            `Baskın kayma: ${r.dominantShift === null || r.dominantShift === undefined ? 'yok' : hex(Math.abs(r.dominantShift)) + (r.dominantShift < 0 ? ' (geri)' : '')}`,
            `unchanged: ${r.unchanged} · shifted: ${r.shifted} · missing: ${r.missing}`,
            '',
            `Kaymış / kayıp olanlar:`,
            ...o.filter(x => x.status === 'shifted' || x.status === 'missing' || x.status === 'weak').map(x => `- [${x.status}] ${x.name}: ${hex(x.oldOffset)}${x.newOffset !== null && x.newOffset !== undefined ? ' → ' + hex(x.newOffset) : ''}${x.delta !== null && x.delta !== undefined ? ' (Δ' + x.delta + ')' : ''} · oldF=${x.oldFrequency} newF=${x.newFrequency}`),
            '',
            `Değişmeyen (ilk 20):`,
            ...o.filter(x => x.status === 'unchanged').slice(0, 20).map(x => `- ${x.name} = ${hex(x.oldOffset)} · newF=${x.newFrequency}`),
            '',
            `Uyarılar:`,
            ...(r.warnings && r.warnings.length ? r.warnings.map(w => '- ' + w) : ['- Yok'])
        ]);
    });

    // ---- DUMP LİSTELE ----
    bind('psDumps', async () => {
        const res = await fetch('/api/pointer-scanner/dumps');
        const dumps = await res.json();
        out.textContent = dumps.length
            ? dumps.map(d => `${d.fileName}  ·  ${mb(d.size)}  ·  ${d.fullPath}`).join('\n')
            : 'Dump bulunamadı.';
    });

    // ---- pointers.json'a YAZ (AD=HEX satırları) ----
    document.getElementById('psApply')?.addEventListener('click', async () => {
        const status = document.getElementById('psApplyStatus');
        try {
            const text = document.getElementById('psApplyText')?.value || '';
            const values = {};
            text.split('\n').forEach(line => {
                const i = line.indexOf('=');
                if (i > 0) {
                    const name = line.slice(0, i).trim();
                    const hx = line.slice(i + 1).trim();
                    if (name && hx) values[name] = hx;
                }
            });
            const n = Object.keys(values).length;
            if (!n) { status.textContent = 'Yazılacak değer yok (her satır AD=HEX olmalı).'; return; }
            status.textContent = 'Yazılıyor...';
            const res = await fetch('/api/pointer-scanner/apply', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ values })
            });
            const data = await res.json();
            if (!res.ok) throw new Error(data.error || ('HTTP ' + res.status));
            const appliedToBot = data.appliedToBot || [];
            const unmapped = data.unmapped || [];
            status.style.whiteSpace = 'pre-wrap';
            let msg = `✓ ${n} satır pointers.json'a yazıldı.\n`;
            msg += `• Bota uygulandı (${appliedToBot.length}): ${appliedToBot.join(', ') || '—'}\n`;
            if (unmapped.length) {
                msg += `⚠ Yazıldı ama bot TANIMIYOR (${unmapped.length}) — Address.cs'te bu adlar yok, eşleme gerekiyor:\n   ${unmapped.join(', ')}`;
            } else {
                msg += `Tüm adlar Address.cs ile eşleşti, eşlemesiz satır yok.`;
            }
            status.textContent = msg;
            // [00] sekmesindeki canlı pointer kutularını da tazele — sayfa yenilemeye gerek kalmadan.
            try {
                const r = await fetch('/api/addresses');
                if (r.ok) {
                    const addrs = await r.json();
                    document.querySelectorAll('.pointer-input').forEach(inp => {
                        if (addrs[inp.dataset.key] !== undefined) inp.value = addrs[inp.dataset.key];
                    });
                }
            } catch {}
        } catch (e) {
            status.textContent = 'Hata: ' + e.message;
        }
    });
});
