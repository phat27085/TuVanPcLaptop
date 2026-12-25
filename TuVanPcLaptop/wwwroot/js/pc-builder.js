(function () {
    const formatVnd = (v) => new Intl.NumberFormat('vi-VN').format(v || 0) + ' đ';
    const escapeHtml = (str) => String(str ?? '')
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#39;');

    const DRAFT_KEY = 'sta_pc_builder_draft_v1';
    const SLOT_KEYS = {
        CPU: 'cpuId',
        Mainboard: 'mainboardId',
        RAM: 'ramId',
        VGA: 'vgaId',
        SSD: 'ssdId',
        PSU: 'psuId',
        Case: 'caseId',
        Monitor: 'monitorId'
    };

    function buildSpecBadgesHtml(comp) {
        if (!comp) return '';
        const tags = [];
        if (comp.socket) tags.push(`<span class="badge badge-pastel-info">${escapeHtml(comp.socket)}</span>`);
        if (comp.ramType) tags.push(`<span class="badge badge-pastel-info">${escapeHtml(comp.ramType)}</span>`);
        if (comp.formFactor) tags.push(`<span class="badge badge-pastel-info">${escapeHtml(comp.formFactor)}</span>`);
        if (comp.psuWattage > 0) tags.push(`<span class="badge badge-pastel-warning">${Number(comp.psuWattage) || 0}W</span>`);
        else if (comp.tdpWatt > 0) tags.push(`<span class="badge bg-body-tertiary text-body border">${Number(comp.tdpWatt) || 0}W</span>`);
        return tags.join(' ');
    }

    function flashLayer(layer) {
        if (!layer) return;
        layer.classList.remove('just-equipped');
        void layer.offsetWidth;
        layer.classList.add('just-equipped');
    }

    document.addEventListener('DOMContentLoaded', () => {
        const stateEl = document.getElementById('initialBuildState');
        if (!stateEl) return;

        let currentBuild = JSON.parse(stateEl.textContent || '{}');
        let currentModalCategory = '';
        let cachedOptions = [];

        const hasAnyPart = (b) => b && Object.values(SLOT_KEYS).some(k => Number(b[k]) > 0);
        const saveDraft = () => {
            try {
                if (hasAnyPart(currentBuild)) {
                    localStorage.setItem(DRAFT_KEY, JSON.stringify(currentBuild));
                } else {
                    localStorage.removeItem(DRAFT_KEY);
                }
            } catch { }
        };
        const clearDraft = () => {
            try { localStorage.removeItem(DRAFT_KEY); } catch { }
        };
        let lastTotalPrice = 0;

        const selectedBrandMeta = {
            CPU: {
                brand: document.getElementById('slot-row-CPU')?.dataset.brand || '',
                name: document.getElementById('slot-row-CPU')?.dataset.name || ''
            },
            VGA: {
                brand: document.getElementById('slot-row-VGA')?.dataset.brand || '',
                name: document.getElementById('slot-row-VGA')?.dataset.name || ''
            }
        };

        function applyBrandLayerClasses() {
            const cpuLayer = document.getElementById('layer-cpu');
            if (cpuLayer) {
                cpuLayer.classList.remove('cpu-brand-intel', 'cpu-brand-amd');
                if (currentBuild.cpuId) {
                    const txt = `${selectedBrandMeta.CPU.brand} ${selectedBrandMeta.CPU.name}`.toLowerCase();
                    if (txt.includes('amd') || txt.includes('ryzen')) cpuLayer.classList.add('cpu-brand-amd');
                    else cpuLayer.classList.add('cpu-brand-intel');
                }
            }

            const vgaLayer = document.getElementById('layer-vga');
            if (vgaLayer) {
                vgaLayer.classList.remove('vga-brand-nvidia', 'vga-brand-amd');
                if (currentBuild.vgaId) {
                    const txt = `${selectedBrandMeta.VGA.brand} ${selectedBrandMeta.VGA.name}`.toLowerCase();
                    if (txt.includes('radeon') || txt.includes('amd') || txt.includes('sapphire') || txt.includes('rx ')) {
                        vgaLayer.classList.add('vga-brand-amd');
                    } else {
                        vgaLayer.classList.add('vga-brand-nvidia');
                    }
                }
            }
        }

        const pickerModalEl = document.getElementById('componentPickerModal');
        const pickerModal = pickerModalEl ? new bootstrap.Modal(pickerModalEl) : null;
        const saveModalEl = document.getElementById('saveBuildModal');
        const saveModal = saveModalEl ? new bootstrap.Modal(saveModalEl) : null;

        const searchInput = document.getElementById('componentSearchInput');
        const sortSelect = document.getElementById('componentSortSelect');
        const compatToggle = document.getElementById('onlyCompatibleToggle');
        const pickerListBody = document.getElementById('componentPickerList');
        const pickerTitle = document.getElementById('pickerModalCategory');

        const bannerBudgetInput = document.getElementById('bannerAutoBuildBudget');
        const bannerBudgetPreview = document.getElementById('bannerBudgetPreview');

        function updateBudgetProgressBar(totalPrice) {
            lastTotalPrice = totalPrice || 0;
            const targetBudget = parseInt(bannerBudgetInput?.value, 10) || 20000000;
            const bar = document.getElementById('budgetProgressBar');
            const textEl = document.getElementById('budgetBarText');
            const pctEl = document.getElementById('budgetBarPercent');
            if (!bar || !textEl || !pctEl) return;

            const pctRaw = targetBudget > 0 ? Math.round(lastTotalPrice * 100 / targetBudget) : 0;
            const pctWidth = Math.min(100, pctRaw);
            textEl.textContent = `${formatVnd(lastTotalPrice)} / ${formatVnd(targetBudget)}`;
            pctEl.textContent = `${pctRaw}%`;
            bar.style.width = pctWidth + '%';
            bar.className = 'progress-bar ' + (pctRaw > 100 ? 'bg-danger' : (pctRaw >= 85 ? 'bg-warning' : 'bg-success'));
        }

        async function syncBuildState(equippedCat = null) {
            Object.entries(SLOT_KEYS).forEach(([cat, key]) => {
                const layer = document.getElementById('layer-' + cat.toLowerCase());
                if (layer) {
                    layer.classList.toggle('active', !!currentBuild[key]);
                    layer.classList.remove('conflict');
                    if (equippedCat && equippedCat === cat && currentBuild[key]) {
                        flashLayer(layer);
                    }
                }
                const row = document.getElementById('slot-row-' + cat);
                if (row) row.classList.remove('slot-row-conflict');
            });

            const caseEmpty = document.getElementById('layer-case-empty');
            if (caseEmpty) caseEmpty.style.opacity = currentBuild.caseId ? '0' : '0.85';
            const monitorEmpty = document.getElementById('layer-monitor-empty');
            if (monitorEmpty) monitorEmpty.style.opacity = currentBuild.monitorId ? '0' : '0.85';
            const emptyHint = document.getElementById('visualizerEmptyHint');
            if (emptyHint) emptyHint.classList.toggle('d-none', Object.values(currentBuild).some(v => !!v));
            applyBrandLayerClasses();

            try {
                const resp = await fetch('/PcBuilder/Validate', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': window.getCsrfToken ? window.getCsrfToken() : ''
                    },
                    body: JSON.stringify(currentBuild)
                });
                const val = await resp.json();
                renderValidation(val);
            } catch (err) {
                console.error('Lỗi kiểm tra cấu hình:', err);
            }
        }

        function renderValidation(val) {
            const totalEl = document.getElementById('buildTotalPrice');
            const wattTextEl = document.getElementById('wattageText');
            const wattBarEl = document.getElementById('wattageProgressBar');
            const statusIconEl = document.getElementById('statusPixelIcon');
            const statusTitleEl = document.getElementById('statusTitle');
            const statusMessagesEl = document.getElementById('statusMessages');
            const printTotalEl = document.getElementById('printTotalPrice');
            const printStatusEl = document.getElementById('printStatusSummary');

            if (totalEl) totalEl.textContent = formatVnd(val.totalPrice);
            if (printTotalEl) printTotalEl.textContent = formatVnd(val.totalPrice);
            updateBudgetProgressBar(val.totalPrice);

            if (wattTextEl && wattBarEl) {
                const psuTxt = val.selectedPsuWattage > 0 ? `${val.selectedPsuWattage}W` : 'Chưa chọn PSU';
                wattTextEl.textContent = `${val.estimatedWattage}W ước tính (Khuyến nghị ≥ ${val.recommendedPsuWattage}W) / Nguồn: ${psuTxt}`;
                const pct = Math.min(100, val.wattageUsagePercent || (val.estimatedWattage > 0 ? 35 : 0));
                wattBarEl.style.width = pct + '%';
                const wCls = (val.overallStatus === 'error' || val.wattageUsagePercent > 85)
                    ? 'bg-danger'
                    : (val.wattageUsagePercent >= 70 ? 'bg-warning' : 'bg-success');
                wattBarEl.className = 'progress-bar ' + wCls;
            }

            (val.conflictingSlots || []).forEach(slot => {
                const layer = document.getElementById('layer-' + slot.toLowerCase());
                if (layer) layer.classList.add('conflict');
                const row = document.getElementById('slot-row-' + slot);
                if (row) row.classList.add('slot-row-conflict');
            });

            const bubbleBox = document.getElementById('statusBubbleBox');
            if (statusIconEl && statusTitleEl && statusMessagesEl) {
                const msgs = [];
                if (bubbleBox) bubbleBox.className = 'pixel-bubble p-3';

                if (val.overallStatus === 'empty') {
                    statusIconEl.classList.add('d-none');
                    statusTitleEl.textContent = 'Chưa có linh kiện';
                    statusTitleEl.className = 'fw-bold text-secondary small';
                    if (bubbleBox) { bubbleBox.style.background = ''; bubbleBox.classList.add('status-tone-empty'); }
                    msgs.push("<li class=\"text-muted\">Bàn máy tính đang trống — hãy thử bấm 'Tự ráp cho mình ngay' hoặc chọn linh kiện đầu tiên bên phải nhé!</li>");
                } else if (val.overallStatus === 'error') {
                    statusIconEl.classList.remove('d-none');
                    statusIconEl.src = '/images/pixel/icon-error.svg';
                    statusTitleEl.textContent = 'Phát hiện lỗi tương thích!';
                    statusTitleEl.className = 'fw-bold text-danger';
                    if (bubbleBox) { bubbleBox.style.background = ''; bubbleBox.classList.add('status-tone-error'); }
                    (val.errors || []).forEach(e => msgs.push(`<li class="text-danger fw-semibold">❌ ${escapeHtml(e)}</li>`));
                    (val.warnings || []).forEach(w => msgs.push(`<li class="text-warning-emphasis">⚠️ ${escapeHtml(w)}</li>`));
                } else if (val.overallStatus === 'warning') {
                    statusIconEl.classList.remove('d-none');
                    statusIconEl.src = '/images/pixel/icon-warning.svg';
                    statusTitleEl.textContent = 'Cảnh báo hiệu năng / Lưu ý';
                    statusTitleEl.className = 'fw-bold text-warning-emphasis';
                    if (bubbleBox) { bubbleBox.style.background = ''; bubbleBox.classList.add('status-tone-warning'); }
                    (val.warnings || []).forEach(w => msgs.push(`<li class="text-warning-emphasis">⚠️ ${escapeHtml(w)}</li>`));
                } else if (val.overallStatus === 'incomplete') {
                    statusIconEl.classList.remove('d-none');
                    statusIconEl.src = '/images/pixel/icon-ok.svg';
                    statusTitleEl.textContent = `Đang hoàn thiện cấu hình (${val.essentialSelectedCount}/${val.essentialTotalCount} linh kiện thiết yếu)`;
                    statusTitleEl.className = 'fw-bold text-primary small';
                    if (bubbleBox) { bubbleBox.style.background = ''; bubbleBox.classList.add('status-tone-incomplete'); }
                    const missing = (val.missingEssentials || []).map(escapeHtml).join(', ');
                    msgs.push(`<li class="text-primary">ℹ️ Các linh kiện đã chọn hiện tương thích tốt. Còn thiếu: <strong>${missing}</strong>.</li>`);
                } else {
                    statusIconEl.classList.remove('d-none');
                    statusIconEl.src = '/images/pixel/icon-ok.svg';
                    statusTitleEl.textContent = 'Tương thích hoàn hảo 100%';
                    statusTitleEl.className = 'fw-bold text-success';
                    if (bubbleBox) { bubbleBox.style.background = ''; bubbleBox.classList.add('status-tone-ok'); }
                    msgs.push('<li class="text-success">✅ Đã đủ 6 linh kiện thiết yếu — khớp chuẩn Socket, RAM, Form Factor và nguồn điện.</li>');
                }

                statusMessagesEl.innerHTML = msgs.join('');
                if (printStatusEl) printStatusEl.innerHTML = msgs.join('');
            }
            renderSoftwareCompatibility(val.softwareResults || []);
        }

        function renderSoftwareCompatibility(results) {
            const listEl = document.getElementById('pcSoftwareCompatList');
            const summaryEl = document.getElementById('pcSoftwareSummaryBadges');
            if (!listEl) return;

            // Hủy toàn bộ tooltip cũ trước khi thay DOM để không bị đơ / dính trên màn hình
            if (window.bootstrap && bootstrap.Tooltip) {
                listEl.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => {
                    bootstrap.Tooltip.getInstance(el)?.dispose();
                });
            }

            if (!Array.isArray(results) || results.length === 0) {
                listEl.innerHTML = '<div class="small text-muted"><i class="bi bi-info-circle me-1"></i>Chọn ít nhất <strong>CPU</strong> và <strong>RAM</strong> (hoặc bấm <strong>Tự ráp cho mình ngay</strong>) để xem bộ PC chạy mượt những phần mềm nào.</div>';
                if (summaryEl) {
                    summaryEl.innerHTML = '<span class="badge badge-pastel-success me-1">Chạy mượt</span><span class="badge badge-pastel-warning me-1">Cơ bản</span><span class="badge badge-pastel-danger">Chưa đủ</span>';
                }
                return;
            }

            let smoothCount = 0, basicCount = 0, badCount = 0;
            listEl.innerHTML = results.map(sw => {
                if (sw.status === 'Smooth') smoothCount++;
                else if (sw.status === 'Basic') basicCount++;
                else badCount++;

                const badgeCls = escapeHtml(sw.badgeClass || 'bg-secondary');
                const name = escapeHtml(sw.softwareName || '');
                const label = escapeHtml(sw.statusLabel || '');
                const reason = escapeHtml(sw.reason || '');
                return `<span class="badge ${badgeCls} py-2 px-3 rounded-pill fw-semibold" data-bs-toggle="tooltip" data-bs-placement="top" title="${reason}">${name}: ${label}</span>`;
            }).join('');

            if (summaryEl) {
                summaryEl.innerHTML = `<span class="badge badge-pastel-success me-1">Mượt: ${smoothCount}</span><span class="badge badge-pastel-warning me-1">Cơ bản: ${basicCount}</span><span class="badge badge-pastel-danger">Chưa đủ: ${badCount}</span>`;
            }

            if (window.bootstrap && bootstrap.Tooltip) {
                listEl.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => {
                    new bootstrap.Tooltip(el);
                });
            }
        }

        function updateSlotRowUI(category, comp) {
            if (category === 'CPU' || category === 'VGA') {
                selectedBrandMeta[category] = { brand: comp?.brand || '', name: comp?.name || '' };
                applyBrandLayerClasses();
            }
            const thumbBox = document.getElementById('slot-thumb-' + category);
            const nameEl = document.getElementById('slot-name-' + category);
            const badgesEl = document.getElementById('slot-badges-' + category);
            const specsEl = document.getElementById('slot-specs-' + category);
            const priceEl = document.getElementById('slot-price-' + category);
            const clearBtn = document.querySelector(`.btn-clear-slot[data-category="${category}"]`);
            const pickBtn = document.querySelector(`.btn-pick-slot[data-category="${category}"]`);
            if (pickBtn) pickBtn.textContent = comp ? 'Đổi' : 'Chọn';
            const printRow = document.getElementById('print-row-' + category);

            if (comp) {
                if (thumbBox) {
                    thumbBox.classList.remove('d-none');
                    const img = thumbBox.querySelector('img');
                    if (img) img.src = (comp.imageUrl && comp.imageUrl.trim()) ? comp.imageUrl : '/images/pixel-mascot.svg';
                }
                if (nameEl) nameEl.innerHTML = `<strong>${escapeHtml(comp.name)}</strong> <span class="badge bg-body-tertiary text-body border ms-1">${escapeHtml(comp.brand)}</span>`;
                if (badgesEl) badgesEl.innerHTML = buildSpecBadgesHtml(comp);
                if (specsEl) specsEl.textContent = comp.specsSummary || '';
                if (priceEl) priceEl.textContent = formatVnd(comp.priceVnd);
                if (clearBtn) clearBtn.classList.remove('d-none');
                if (printRow) {
                    printRow.children[1].textContent = comp.name;
                    printRow.children[2].textContent = comp.specsSummary || '';
                    printRow.children[3].textContent = formatVnd(comp.priceVnd);
                }
            } else {
                if (thumbBox) thumbBox.classList.add('d-none');
                if (nameEl) nameEl.innerHTML = '<span class="text-muted fst-italic">Chưa chọn linh kiện</span>';
                if (badgesEl) badgesEl.innerHTML = '';
                if (specsEl) specsEl.textContent = '';
                if (priceEl) priceEl.textContent = '0 đ';
                if (clearBtn) clearBtn.classList.add('d-none');
                if (printRow) {
                    printRow.children[1].textContent = '(Chưa chọn)';
                    printRow.children[2].textContent = '';
                    printRow.children[3].textContent = '0 đ';
                }
            }
        }

        // Mở Modal chọn linh kiện (AJAX)
        document.querySelectorAll('.btn-pick-slot').forEach(btn => {
            btn.addEventListener('click', async () => {
                currentModalCategory = btn.dataset.category;
                if (pickerTitle) pickerTitle.textContent = currentModalCategory;
                if (searchInput) searchInput.value = '';
                if (pickerListBody) pickerListBody.innerHTML = '<tr><td colspan="4" class="text-center py-4"><span class="spinner-border spinner-border-sm text-primary me-2"></span>Đang tải danh sách linh kiện...</td></tr>';
                pickerModal?.show();

                try {
                    const resp = await fetch('/PcBuilder/GetComponents?category=' + encodeURIComponent(currentModalCategory), {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/json',
                            'RequestVerificationToken': window.getCsrfToken ? window.getCsrfToken() : ''
                        },
                        body: JSON.stringify(currentBuild)
                    });
                    cachedOptions = await resp.json();
                    renderPickerList();
                } catch (err) {
                    console.error('Lỗi tải linh kiện:', err);
                }
            });
        });

        function renderPickerList() {
            if (!pickerListBody) return;
            const q = (searchInput?.value || '').trim().toLowerCase();
            const onlyCompat = compatToggle ? compatToggle.checked : true;
            const sortBy = sortSelect ? sortSelect.value : 'priceAsc';

            let filtered = cachedOptions.filter(item => {
                if (onlyCompat && !item.isCompatible) return false;
                if (q && !(item.name.toLowerCase().includes(q) || item.brand.toLowerCase().includes(q) || (item.specsSummary || '').toLowerCase().includes(q))) {
                    return false;
                }
                return true;
            });

            filtered.sort((a, b) => {
                if (sortBy === 'priceDesc') return b.priceVnd - a.priceVnd;
                if (sortBy === 'scoreDesc') return b.performanceScore - a.performanceScore;
                return a.priceVnd - b.priceVnd;
            });

            if (filtered.length === 0) {
                pickerListBody.innerHTML = '<tr><td colspan="4" class="text-center py-4 text-muted">Không có linh kiện phù hợp bộ lọc. Hãy thử tắt nút "Chỉ hiện linh kiện tương thích" để xem tất cả.</td></tr>';
                return;
            }

            pickerListBody.innerHTML = filtered.map(item => {
                const reason = escapeHtml(item.incompatibilityReason || 'Không tương thích');
                const safeImg = escapeHtml((item.imageUrl && item.imageUrl.trim() && item.imageUrl.trim().startsWith('/') && !item.imageUrl.trim().startsWith('//'))
                    ? item.imageUrl.trim()
                    : '/images/pixel-mascot.svg');
                const safeName = escapeHtml(item.name || '');
                const safeSpecs = escapeHtml(item.specsSummary || '');
                const badge = item.isCompatible
                    ? '<span class="badge badge-pastel-success">Tương thích</span>'
                    : `<span class="badge bg-danger" title="${reason}">${reason}</span>`;

                return `
                    <tr>
                        <td>
                            <div class="d-flex align-items-center gap-3">
                                <div class="comp-thumb-box">
                                    <img src="${safeImg}" alt="${safeName}"
                                         onerror="this.onerror=null;this.src='/images/pixel-mascot.svg';" />
                                </div>
                                <div>
                                    <div class="fw-semibold">${safeName}</div>
                                    <div class="d-flex flex-wrap gap-1 my-1">${buildSpecBadgesHtml(item)} ${badge}</div>
                                    <div class="small text-muted">${safeSpecs}</div>
                                </div>
                            </div>
                        </td>
                        <td class="text-center"><span class="badge bg-secondary">${Number(item.performanceScore) || 0}/100</span></td>
                        <td class="text-end fw-bold text-danger text-nowrap">${formatVnd(item.priceVnd)}</td>
                        <td class="text-end">
                            <button type="button" class="btn btn-sm ${item.isCompatible ? 'btn-primary' : 'btn-outline-danger'} btn-choose-comp" data-id="${Number(item.id) || 0}">
                                Chọn
                            </button>
                        </td>
                    </tr>`;
            }).join('');

            pickerListBody.querySelectorAll('.btn-choose-comp').forEach(btn => {
                btn.addEventListener('click', () => {
                    const id = parseInt(btn.dataset.id, 10);
                    const chosen = cachedOptions.find(x => x.id === id);
                    if (!chosen) return;
                    currentBuild[SLOT_KEYS[currentModalCategory]] = chosen.id;
                    saveDraft();
                    updateSlotRowUI(currentModalCategory, chosen);
                    pickerModal?.hide();
                    syncBuildState(currentModalCategory);
                    window.showToast?.(`✅ Đã gắn ${chosen.name}`, 'success');
                });
            });
        }

        searchInput?.addEventListener('input', renderPickerList);
        sortSelect?.addEventListener('change', renderPickerList);
        compatToggle?.addEventListener('change', renderPickerList);

        document.querySelectorAll('.btn-clear-slot').forEach(btn => {
            btn.addEventListener('click', () => {
                const cat = btn.dataset.category;
                currentBuild[SLOT_KEYS[cat]] = null;
                saveDraft();
                updateSlotRowUI(cat, null);
                syncBuildState();
            });
        });

        document.getElementById('btnResetBuild')?.addEventListener('click', () => {
            Object.entries(SLOT_KEYS).forEach(([cat, key]) => {
                currentBuild[key] = null;
                updateSlotRowUI(cat, null);
            });
            clearDraft();
            syncBuildState();
            window.showToast?.('Đã làm mới bảng cấu hình PC', 'info');
        });

        async function runAutoBuild(majorId, budgetVnd, triggerBtn) {
            if (triggerBtn) {
                triggerBtn.disabled = true;
                triggerBtn.querySelector('.btn-text')?.classList.add('d-none');
                triggerBtn.querySelector('.btn-spinner')?.classList.remove('d-none');
            }
            try {
                const resp = await fetch('/PcBuilder/AutoBuild', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': window.getCsrfToken ? window.getCsrfToken() : ''
                    },
                    body: JSON.stringify({ majorId, budgetVnd })
                });
                if (resp.status === 429) {
                    const errData = await resp.json().catch(() => ({}));
                    window.showToast?.(errData.error || 'Bạn bấm Auto-Build quá nhanh, vui lòng đợi 1 phút.', 'warning');
                    return;
                }
                const res = await resp.json();
                if (res.success) {
                    currentBuild = res.build;
                    saveDraft();
                    Object.entries(SLOT_KEYS).forEach(([cat]) => {
                        updateSlotRowUI(cat, res.components[cat] || null);
                    });
                    renderValidation(res.validation);
                    Object.entries(SLOT_KEYS).forEach(([cat, key]) => {
                        const layer = document.getElementById('layer-' + cat.toLowerCase());
                        if (layer) {
                            layer.classList.toggle('active', !!currentBuild[key]);
                            if (currentBuild[key]) flashLayer(layer);
                        }
                    });
                    const caseEmpty = document.getElementById('layer-case-empty');
                    if (caseEmpty) caseEmpty.style.opacity = currentBuild.caseId ? '0' : '0.85';
                    const monitorEmpty = document.getElementById('layer-monitor-empty');
                    if (monitorEmpty) monitorEmpty.style.opacity = currentBuild.monitorId ? '0' : '0.85';
                    const emptyHint = document.getElementById('visualizerEmptyHint');
                    if (emptyHint) emptyHint.classList.add('d-none');

                    window.showToast?.('✅ ' + res.message, 'success');
                }
            } catch (err) {
                console.error('Lỗi Auto-Build:', err);
                window.showToast?.('Lỗi khi Auto-Build cấu hình.', 'danger');
            } finally {
                if (triggerBtn) {
                    triggerBtn.disabled = false;
                    triggerBtn.querySelector('.btn-text')?.classList.remove('d-none');
                    triggerBtn.querySelector('.btn-spinner')?.classList.add('d-none');
                }
            }
        }

        document.getElementById('btnBannerAutoBuild')?.addEventListener('click', () => {
            const majorId = parseInt(document.getElementById('bannerAutoBuildMajorId').value, 10);
            const budgetVnd = parseInt(document.getElementById('bannerAutoBuildBudget').value, 10);
            runAutoBuild(majorId, budgetVnd, document.getElementById('btnBannerAutoBuild'));
        });

        const updateBudgetPreview = () => {
            if (bannerBudgetInput && bannerBudgetPreview) {
                const v = parseInt(bannerBudgetInput.value, 10) || 0;
                bannerBudgetPreview.textContent = 'Đang chọn: ' + formatVnd(v);
            }
            updateBudgetProgressBar(lastTotalPrice);
        };
        bannerBudgetInput?.addEventListener('input', updateBudgetPreview);
        updateBudgetPreview();

        document.querySelectorAll('.btn-budget-chip').forEach(chip => {
            chip.addEventListener('click', () => {
                if (bannerBudgetInput) bannerBudgetInput.value = chip.dataset.budget;
                updateBudgetPreview();
            });
        });

        const urlParams = new URLSearchParams(window.location.search);
        if (urlParams.get('openAutoBuild') === '1') {
            const qMajor = urlParams.get('majorId');
            const qBudget = urlParams.get('budget');
            const majorSel = document.getElementById('bannerAutoBuildMajorId');
            if (qMajor && majorSel) majorSel.value = qMajor;
            if (qBudget && bannerBudgetInput) {
                bannerBudgetInput.value = qBudget;
                updateBudgetPreview();
            }
            const banner = document.getElementById('autoBuildHeroBanner');
            if (banner) {
                banner.classList.add('highlight');
                banner.scrollIntoView({ behavior: 'smooth', block: 'center' });
                majorSel?.focus();
            }
        }

        document.getElementById('btnOpenSaveBuild')?.addEventListener('click', () => saveModal?.show());
        document.getElementById('btnConfirmSaveBuild')?.addEventListener('click', async () => {
            const buildName = document.getElementById('saveBuildName').value;
            const majorIdVal = document.getElementById('saveBuildMajorId').value;
            const notes = document.getElementById('saveBuildNotes').value;
            const isPublic = !!document.getElementById('saveBuildIsPublic')?.checked;
            const resultBox = document.getElementById('saveBuildResult');
            const csrf = window.getCsrfToken ? window.getCsrfToken() : '';

            try {
                const resp = await fetch('/PcBuilder/SaveBuild', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': csrf
                    },
                    body: JSON.stringify({
                        buildName,
                        majorId: majorIdVal ? parseInt(majorIdVal, 10) : null,
                        notes,
                        isPublic,
                        build: currentBuild
                    })
                });
                const res = await resp.json();
                if (res.requiresLogin) {
                    sessionStorage.setItem('pendingPcBuild', JSON.stringify(currentBuild));
                    window.location.href = res.loginUrl || '/Account/Login?returnUrl=%2FPcBuilder%2FIndex';
                    return;
                }
                if (res.success) {
                    sessionStorage.removeItem('pendingPcBuild');
                    clearDraft();
                    const fullUrl = window.location.origin + res.shareUrl;
                    resultBox.className = 'alert alert-success mt-3';
                    resultBox.innerHTML = `
                        <div class="fw-bold mb-1">✅ ${escapeHtml(res.message)}</div>
                        <div class="input-group input-group-sm">
                            <input type="text" class="form-control" value="${escapeHtml(fullUrl)}" id="generatedShareUrl" readonly />
                            <button class="btn btn-outline-success" type="button" id="btnCopySavedShareUrl">Copy link</button>
                            <a href="${escapeHtml(res.shareUrl)}" class="btn btn-success">Mở trang chia sẻ</a>
                        </div>`;
                    document.getElementById('btnCopySavedShareUrl')?.addEventListener('click', () => {
                        navigator.clipboard.writeText(fullUrl);
                        window.showToast?.('📋 Đã sao chép link chia sẻ cấu hình', 'info');
                    });
                    window.showToast?.('✅ Đã lưu cấu hình PC thành công!', 'success');
                } else {
                    resultBox.className = 'alert alert-danger mt-3';
                    resultBox.textContent = res.message;
                }
            } catch (err) {
                console.error('Lỗi lưu cấu hình:', err);
            }
        });

        document.getElementById('btnPrintPdf')?.addEventListener('click', () => window.print());

        const pendingRaw = sessionStorage.getItem('pendingPcBuild');
        const hasInitial = Object.values(currentBuild).some(v => !!v);
        if (pendingRaw && !hasInitial) {
            try {
                const restored = JSON.parse(pendingRaw);
                sessionStorage.removeItem('pendingPcBuild');
                currentBuild = restored;
                fetch('/PcBuilder/ResolveBuild', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': window.getCsrfToken ? window.getCsrfToken() : ''
                    },
                    body: JSON.stringify(currentBuild)
                })
                .then(r => r.json())
                .then(data => {
                    Object.entries(SLOT_KEYS).forEach(([cat]) => {
                        updateSlotRowUI(cat, data.components[cat] || null);
                    });
                    saveDraft();
                    syncBuildState();
                });
                return;
            } catch {
                sessionStorage.removeItem('pendingPcBuild');
            }
        }

        // Khôi phục bản nháp localStorage nếu chưa có cấu hình nạp sẵn
        let draftRaw = null;
        try { draftRaw = localStorage.getItem(DRAFT_KEY); } catch { draftRaw = null; }
        if (draftRaw && !hasInitial && !urlParams.get('loadShareCode') && urlParams.get('openAutoBuild') !== '1') {
            try {
                const parsed = JSON.parse(draftRaw);
                if (!parsed || typeof parsed !== 'object') {
                    clearDraft();
                } else {
                    const candidate = {};
                    Object.values(SLOT_KEYS).forEach(k => {
                        const n = parseInt(parsed[k], 10);
                        candidate[k] = Number.isInteger(n) && n > 0 ? n : null;
                    });
                    if (hasAnyPart(candidate)) {
                        fetch('/PcBuilder/ResolveBuild', {
                            method: 'POST',
                            headers: {
                                'Content-Type': 'application/json',
                                'RequestVerificationToken': window.getCsrfToken ? window.getCsrfToken() : ''
                            },
                            body: JSON.stringify(candidate)
                        })
                        .then(r => r.ok ? r.json() : Promise.reject(new Error('HTTP ' + r.status)))
                        .then(data => {
                            let resolvedCount = 0;
                            const comps = (data && data.components) ? data.components : {};
                            Object.entries(SLOT_KEYS).forEach(([cat, key]) => {
                                const comp = comps[cat] || null;
                                currentBuild[key] = comp ? comp.id : null;
                                if (comp) resolvedCount++;
                                updateSlotRowUI(cat, comp);
                            });
                            if (resolvedCount > 0) {
                                saveDraft();
                                window.showToast?.('Đã khôi phục cấu hình PC bạn đang ráp dở', 'info');
                            } else {
                                clearDraft();
                            }
                            syncBuildState();
                        })
                        .catch(() => {
                            clearDraft();
                            syncBuildState();
                        });
                        return;
                    }
                    clearDraft();
                }
            } catch {
                clearDraft();
            }
        }

        syncBuildState();
    });
})();
