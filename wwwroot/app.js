document.addEventListener('DOMContentLoaded', () => {
    
    // --- UI NAVIGATION ---
    const navItems = document.querySelectorAll('.nav-item');
    const tabContents = document.querySelectorAll('.tab-content');
    const pageTitle = document.getElementById('page-title');
    
    navItems.forEach(item => {
        item.addEventListener('click', (e) => {
            e.preventDefault();
            navItems.forEach(nav => nav.classList.remove('active'));
            item.classList.add('active');
            
            const targetId = 'tab-' + item.dataset.tab;
            tabContents.forEach(tab => {
                tab.classList.remove('active');
                if(tab.id === targetId) tab.classList.add('active');
            });

            const newTitle = item.innerText.split(']')[1].trim();
            pageTitle.innerText = newTitle;
            pageTitle.dataset.text = newTitle;
        });
    });

    // --- UNIVERSAL BINDING FOR VALUES ---
    document.querySelectorAll('.control-val').forEach(el => {
        el.addEventListener('change', async (e) => {
            const val = e.target.type === 'checkbox' ? e.target.checked : 
                       (e.target.type === 'number' ? parseFloat(e.target.value) : e.target.value);
            
            try {
                await fetch(`/api/set/${e.target.id}`, {
                    method: 'POST',
                    headers: {'Content-Type': 'application/json'},
                    body: JSON.stringify({ value: val })
                });
                console.log(`Updated ${e.target.id} to ${val}`);
            } catch (err) { console.error(err); }
        });
    });

    // --- UNIVERSAL BINDING FOR BUTTONS ---
    document.querySelectorAll('.control-btn').forEach(el => {
        el.addEventListener('click', async (e) => {
            // For buttons that are labels/icons inside the actual button
            const btnId = e.currentTarget.id;
            try {
                await fetch(`/api/click/${btnId}`, { method: 'POST' });
                console.log(`Clicked ${btnId}`);
                
                // Automatically refresh lists if applicable
                setTimeout(() => {
                    if (btnId === 'btnAddNearby' || btnId === 'btnClear' || btnId === 'btnAdd') loadList('lstSlot');
                    if (btnId === 'btnRouteSave' || btnId === 'btnRouteClear' || btnId === 'btnAddRoute' || btnId === 'btnDeleteRoute') loadList('lstRoute');
                }, 500); // slight delay to allow backend to process click
            } catch (err) { console.error(err); }
        });
    });

    // --- LIST BINDING ---
    const loadList = async (listId) => {
        try {
            const res = await fetch(`/api/list/${listId}`);
            const data = await res.json();
            const container = document.getElementById(`${listId}-container`);
            container.innerHTML = '';
            
            data.forEach(item => {
                const label = document.createElement('label');
                label.className = 'cyber-checkbox';
                
                const input = document.createElement('input');
                input.type = 'checkbox';
                input.checked = item.checkedState || false;
                
                input.addEventListener('change', async (e) => {
                    await fetch(`/api/list/${listId}`, {
                        method: 'POST',
                        headers: {'Content-Type': 'application/json'},
                        body: JSON.stringify({ index: item.index, checked: e.target.checked })
                    });
                });

                const span = document.createElement('span');
                span.className = 'checkmark';
                
                label.appendChild(input);
                label.appendChild(span);
                label.appendChild(document.createTextNode(' ' + item.text));
                
                container.appendChild(label);
            });
        } catch(e) { console.error(`Error loading list ${listId}`, e); }
    };

    const refreshAllLists = () => {
        loadList('lstSlot');
        loadList('lstSkills');
        loadList('lstTimedSkills');
        loadList('lstRoute');
        loadList('lstParty');
        loadList('lstPriestPartiHeal');
    };

    document.getElementById('btnRefreshMobs').addEventListener('click', () => loadList('lstSlot'));
    document.getElementById('btnRefreshSkills').addEventListener('click', () => { loadList('lstSkills'); loadList('lstTimedSkills'); });
    document.getElementById('btnRefreshRoute')?.addEventListener('click', () => loadList('lstRoute'));
    document.getElementById('btnRefreshParty')?.addEventListener('click', () => loadList('lstParty'));
    document.getElementById('btnRefreshPriest')?.addEventListener('click', () => loadList('lstPriestPartiHeal'));


    // --- INJECT SYSTEM (Special handling for dropdown) ---
    const btnRefresh = document.getElementById('btn-refresh-windows');
    const windowSelect = document.getElementById('txtWindowsName');
    const injectStatus = document.getElementById('inject-status');

    const loadWindows = async () => {
        try {
            windowSelect.innerHTML = '<option>Sistem Taranıyor...</option>';
            const res = await fetch('/api/windows');
            const data = await res.json();
            
            windowSelect.innerHTML = '';
            if(data.length === 0) {
                windowSelect.innerHTML = '<option>Açık pencere bulunamadı.</option>';
            } else {
                data.forEach(win => {
                    const opt = document.createElement('option');
                    opt.value = win;
                    opt.innerText = win;
                    windowSelect.appendChild(opt);
                });
            }
        } catch (e) {
            windowSelect.innerHTML = '<option>Sistem Hatası!</option>';
        }
    };

    windowSelect.addEventListener('change', async (e) => {
        await fetch(`/api/set/txtWindowsName`, {
            method: 'POST',
            headers: {'Content-Type': 'application/json'},
            body: JSON.stringify({ value: e.target.value })
        });
    });

    btnRefresh.addEventListener('click', loadWindows);
    
    document.getElementById('btnInject').addEventListener('click', async () => {
        // Send the selected window to C# explicitly before clicking the inject button
        // This fixes the bug where if the user didn't change the dropdown, the value was empty in C#
        await fetch(`/api/set/txtWindowsName`, {
            method: 'POST',
            headers: {'Content-Type': 'application/json'},
            body: JSON.stringify({ value: windowSelect.value })
        });
        
        await fetch(`/api/click/btnInject`, { method: 'POST' });
        
        injectStatus.innerText = "SİSTEME GİRİŞ YAPILDI...";
        injectStatus.style.color = "var(--cyber-green)";
        refreshAllLists(); // Refresh lists after inject because game load skills
    });

    // --- STATUS POLLING ---
    const updateStatus = async () => {
        try {
            const response = await fetch('/api/status');
            if (response.ok) {
                const data = await response.json();
                
                // Dashboard Data
                document.getElementById('hp-text').innerText = `${data.currentHp} / ${data.maxHp}`;
                document.getElementById('hp-fill').style.width = `${data.hp}%`;
                
                document.getElementById('mp-text').innerText = `${data.currentMp} / ${data.maxMp}`;
                document.getElementById('mp-fill').style.width = `${data.mp}%`;
                
                document.getElementById('loc-x').innerText = data.x;
                document.getElementById('loc-y').innerText = data.y;
                
                document.getElementById('target-name').innerText = data.target ? data.target : "YOK";
                document.getElementById('target-hp-text').innerText = data.targetHp ? `${data.targetHp} / ${data.targetMaxHp}` : "0 / 0";
                document.getElementById('kill-count').innerText = data.killCount !== undefined ? data.killCount : 0;

                if (data.attackTime) document.getElementById('up-time').innerText = data.attackTime;
                if (data.charName) document.getElementById('char-name').innerText = data.charName;
                if (data.coin !== undefined) document.getElementById('coin-amount').innerText = new Intl.NumberFormat('tr-TR').format(data.coin);
                
                // Connection Indicator
                const connStatus = document.getElementById('connection-status');
                connStatus.innerText = 'SİSTEM: ÇEVRİMİÇİ';
                connStatus.style.color = 'var(--cyber-green)';
                document.querySelector('.pulse-ring').style.background = 'var(--cyber-green)';
                document.querySelector('.pulse-ring').style.boxShadow = '0 0 10px var(--cyber-green)';
            }
        } catch (error) {
            const connStatus = document.getElementById('connection-status');
            connStatus.innerText = 'SİSTEM: BAĞLANTI KOPTU';
            connStatus.style.color = 'var(--cyber-red)';
            document.querySelector('.pulse-ring').style.background = 'var(--cyber-red)';
            document.querySelector('.pulse-ring').style.boxShadow = '0 0 10px var(--cyber-red)';
        }
    };

    setInterval(updateStatus, 1000);
    loadWindows();
    updateStatus();
    
    // --- SYNC UI STATE ---
    const syncUiState = async () => {
        try {
            const res = await fetch('/api/sync');
            const data = await res.json();
            
            document.querySelectorAll('.control-val').forEach(el => {
                if (data[el.id] !== undefined) {
                    if (el.type === 'checkbox') {
                        el.checked = data[el.id];
                    } else {
                        el.value = data[el.id];
                    }
                }
            });
        } catch(e) { console.error('Error syncing UI state', e); }
    };

    // Initial fetch for state and lists
    syncUiState();
    setTimeout(refreshAllLists, 2000);

    // --- SNIFFER POLLING ---
    const updateSniffer = async () => {
        const sniffCheck = document.getElementById('chkSniff');
        if (!sniffCheck || !sniffCheck.checked) return;
        try {
            const response = await fetch('/api/sniff');
            if (response.ok) {
                const data = await response.json();
                const consoleDiv = document.getElementById('sniffer-console');
                if (!consoleDiv) return;
                
                let html = '';
                data.forEach(pkt => {
                    html += `<div>${pkt}</div>`;
                });
                // Only update if content changed to prevent scrolling issues
                if (consoleDiv.innerHTML !== html) {
                    consoleDiv.innerHTML = html;
                    consoleDiv.scrollTop = consoleDiv.scrollHeight;
                }
            }
        } catch(e) {}
    };
    setInterval(updateSniffer, 1000);

    // --- INVENTORY UPDATER ---
    const updateInventory = async () => {
        try {
            const response = await fetch('/api/inventory');
            if (response.ok) {
                const data = await response.json();
                const tbody = document.getElementById('inventory-list');
                if (!tbody) return;
                
                let html = '';
                data.forEach(item => {
                    let slotName = item.slot;
                    if (item.slot === 6) slotName = 'Right Hand';
                    else if (item.slot === 7) slotName = 'Left Hand';
                    else if (item.slot < 14) slotName = 'Equip ' + item.slot;
                    
                    html += `<tr>
                        <td>[${slotName}]</td>
                        <td style="color: var(--cyber-yellow);">${item.name}</td>
                        <td style="color: #aaa;">${item.id}</td>
                        <td>${item.count}</td>
                        <td style="color: ${item.durability < 1000 ? 'var(--cyber-red)' : 'var(--cyber-green)'};">${item.durability}</td>
                    </tr>`;
                });
                tbody.innerHTML = html;
            }
        } catch(e) {}
    };

    document.getElementById('btnRefreshInventory')?.addEventListener('click', updateInventory);
    setInterval(() => {
        const activeTab = document.querySelector('.nav-item.active');
        if (activeTab && activeTab.getAttribute('data-tab') === 'inventory') {
            updateInventory();
        }
    }, 2000); // Auto update inventory when tab is active
    // --- DYNAMIC POINTERS ---
    const loadPointers = async () => {
        try {
            const response = await fetch('/api/addresses');
            if (response.ok) {
                const data = await response.json();
                const container = document.getElementById('pointers-container');
                if (!container) return;
                
                container.innerHTML = '';
                for (const [key, value] of Object.entries(data)) {
                    container.innerHTML += `
                        <div class="form-group" style="margin-bottom: 5px;">
                            <label style="font-size: 10px; color: #fff;">${key}</label>
                            <input type="text" class="cyber-input pointer-input" data-key="${key}" value="${value}" style="font-family: monospace; padding: 5px; height: 25px;">
                        </div>
                    `;
                }
            }
        } catch(e) { }
    };

    document.getElementById('btnSavePointers')?.addEventListener('click', async () => {
        const inputs = document.querySelectorAll('.pointer-input');
        const pointers = {};
        inputs.forEach(inp => {
            pointers[inp.dataset.key] = inp.value;
        });
        
        try {
            const response = await fetch('/api/addresses', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(pointers)
            });
            
            if (response.ok) {
                alert('Adresler başarıyla güncellendi ve sisteme kaydedildi!');
            } else {
                alert('Kayıt işlemi başarısız oldu!');
            }
        } catch(e) {
            alert('Sunucuya ulaşılamadı.');
        }
    });

    loadPointers();
});

// --- MULTI-CLIENT BROADCASTER ---
window.broadcastCmd = async function(cmd, extraParams = {}) {
    try {
        const payload = { command: cmd, ...extraParams };
        const response = await fetch('/api/multiclient/broadcast', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });
        if (response.ok) {
            const data = await response.json();
            if(cmd !== 'follow') {
                alert(`Sinyal başarıyla gönderildi! (${data.sentTo} adet bota iletildi)`);
            }
        }
    } catch (e) {
        if(cmd !== 'follow') alert('Yayın işlemi başarısız oldu!');
    }
};

// --- MULTI-CLIENT AUTO TRAIN ---
let trainInterval = null;
document.getElementById('chkAutoTrain')?.addEventListener('change', function() {
    if (this.checked) {
        trainInterval = setInterval(() => {
            const currentX = document.getElementById('loc-x')?.innerText;
            const currentY = document.getElementById('loc-y')?.innerText;
            if (currentX && currentY && currentX !== '0' && currentY !== '0') {
                window.broadcastCmd('follow', { x: currentX, y: currentY });
            }
        }, 1000);
    } else {
        if (trainInterval) clearInterval(trainInterval);
        trainInterval = null;
    }
});

// --- MULTI-CLIENT FOCUS FIRE ---
window.broadcastFocus = function() {
    const targetId = document.getElementById('target-id')?.innerText;
    if (targetId && targetId !== '0') {
        window.broadcastCmd('focus', { targetId: targetId });
    } else {
        alert("Hedefe dalınması için önce bir hedef seçili olmalıdır!");
    }
};

// --- HEARTBEAT ---
// Keep the C# backend alive. If this stops for 10 seconds, C# exits.
setInterval(async () => {
    try {
        await fetch('/api/heartbeat');
    } catch(e) {}
}, 2000);

// --- TOPMOST (HER ZAMAN ÜSTTE TUT) ---
document.getElementById('chkTopMost')?.addEventListener('change', async function() {
    try {
        await fetch('/api/window/topmost', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ enabled: this.checked })
        });
    } catch(e) {}
});
