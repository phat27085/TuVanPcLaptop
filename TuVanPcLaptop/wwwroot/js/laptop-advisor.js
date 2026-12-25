(function () {
    const formatVnd = (v) => new Intl.NumberFormat('vi-VN').format(v || 0) + ' đ';
    const escapeHtml = (str) => String(str ?? '')
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#39;');
    const safeLocalImg = (src) => {
        const s = String(src ?? '').trim();
        return (s.startsWith('/') && !s.startsWith('//')) ? s : '/images/laptops/ultrabook.svg';
    };

    document.addEventListener('DOMContentLoaded', () => {
        // Loading spinner khi submit form tư vấn
        const surveyForm = document.getElementById('advisorSurveyForm');
        const submitBtn = document.getElementById('btnSubmitAdvisor');
        if (surveyForm && submitBtn) {
            surveyForm.addEventListener('submit', () => {
                submitBtn.disabled = true;
                submitBtn.querySelector('.btn-text')?.classList.add('d-none');
                submitBtn.querySelector('.btn-spinner')?.classList.remove('d-none');
            });
        }

        const majorMapEl = document.getElementById('major-software-map');
        const majorRadios = document.querySelectorAll('input[name="SelectedMajorId"]');
        const swCheckboxes = document.querySelectorAll('.software-checkbox');
        const swCountEl = document.getElementById('selectedSoftwareCount');

        const updateSelectedSoftwareCount = () => {
            if (!swCountEl) return;
            const checkedCount = Array.from(swCheckboxes).filter(cb => cb.checked).length;
            swCountEl.textContent = checkedCount;
        };

        if (majorMapEl && majorRadios.length > 0 && swCheckboxes.length > 0) {
            const majorMap = JSON.parse(majorMapEl.textContent || '{}');
            majorRadios.forEach(radio => {
                radio.addEventListener('change', () => {
                    const selectedIds = majorMap[radio.value] || [];
                    swCheckboxes.forEach(cb => {
                        cb.checked = selectedIds.includes(parseInt(cb.value, 10));
                    });
                    updateSelectedSoftwareCount();
                });
            });
        }

        swCheckboxes.forEach(cb => cb.addEventListener('change', updateSelectedSoftwareCount));
        updateSelectedSoftwareCount();

        const minRange = document.getElementById('minBudgetRange');
        const maxRange = document.getElementById('maxBudgetRange');
        const minDisplay = document.getElementById('minBudgetDisplay');
        const maxDisplay = document.getElementById('maxBudgetDisplay');

        if (minRange && maxRange && minDisplay && maxDisplay) {
            const updateRangeFill = (rangeEl) => {
                const min = parseFloat(rangeEl.min || '0');
                const max = parseFloat(rangeEl.max || '100');
                const val = parseFloat(rangeEl.value || String(min));
                const pct = max > min ? Math.min(100, Math.max(0, ((val - min) / (max - min)) * 100)) : 0;
                rangeEl.style.setProperty('--range-pct', pct + '%');
            };
            const syncBudget = (changed) => {
                const MIN_GAP = 2000000;
                let minVal = parseInt(minRange.value, 10);
                let maxVal = parseInt(maxRange.value, 10);
                const minAllowedForMin = parseInt(minRange.min || '10000000', 10);
                const maxAllowedForMax = parseInt(maxRange.max || '40000000', 10);
                if (maxVal - minVal < MIN_GAP) {
                    if (changed === 'min') {
                        maxVal = Math.min(maxAllowedForMax, minVal + MIN_GAP);
                        if (maxVal - minVal < MIN_GAP) {
                            minVal = Math.max(minAllowedForMin, maxVal - MIN_GAP);
                        }
                    } else {
                        minVal = Math.max(minAllowedForMin, maxVal - MIN_GAP);
                        if (maxVal - minVal < MIN_GAP) {
                            maxVal = Math.min(maxAllowedForMax, minVal + MIN_GAP);
                        }
                    }
                    minRange.value = minVal;
                    maxRange.value = maxVal;
                }
                minDisplay.textContent = formatVnd(minVal);
                maxDisplay.textContent = formatVnd(maxVal);
                updateRangeFill(minRange);
                updateRangeFill(maxRange);
            };
            minRange.addEventListener('input', () => syncBudget('min'));
            minRange.addEventListener('change', () => syncBudget('min'));
            maxRange.addEventListener('input', () => syncBudget('max'));
            maxRange.addEventListener('change', () => syncBudget('max'));
            syncBudget();
        }

        // Thanh nổi So sánh nhanh (kèm ảnh nhỏ các máy đã chọn)
        const compareCheckboxes = document.querySelectorAll('.compare-select-cb');
        const floatingBar = document.getElementById('compareFloatingBar');
        const thumbsList = document.getElementById('compareThumbsList');
        const compareCountEl = document.getElementById('compareCount');
        const compareGoBtn = document.getElementById('compareGoBtn');
        const compareClearBtn = document.getElementById('compareClearBtn');

        if (compareCheckboxes.length > 0 && floatingBar && compareGoBtn) {
            const updateCompareBar = () => {
                const checked = Array.from(compareCheckboxes).filter(cb => cb.checked);
                if (checked.length > 0) {
                    floatingBar.classList.add('show');
                    compareCountEl.textContent = checked.length;
                    const ids = checked.map(cb => cb.value).join(',');
                    compareGoBtn.href = '/Laptop/Compare?ids=' + encodeURIComponent(ids);
                    compareGoBtn.textContent = `So sánh ngay (${checked.length}/3)`;
                    compareGoBtn.classList.toggle('disabled', checked.length < 2);

                    if (thumbsList) {
                        thumbsList.innerHTML = checked.map(cb => {
                            const imgSrc = escapeHtml(safeLocalImg(cb.dataset.img));
                            const safeName = escapeHtml(cb.dataset.name || '');
                            return `
                            <img src="${imgSrc}"
                                 alt="${safeName}"
                                 title="${safeName}"
                                 class="compare-mini-thumb"
                                 onerror="this.onerror=null;this.src='/images/laptops/ultrabook.svg';" />`;
                        }).join('');
                    }
                } else {
                    floatingBar.classList.remove('show');
                    if (thumbsList) thumbsList.innerHTML = '';
                }
            };

            compareCheckboxes.forEach(cb => {
                cb.addEventListener('change', () => {
                    const checked = Array.from(compareCheckboxes).filter(x => x.checked);
                    if (checked.length > 3) {
                        cb.checked = false;
                        window.showToast?.('Chỉ có thể chọn tối đa 3 mẫu Laptop để so sánh.', 'warning');
                        return;
                    }
                    updateCompareBar();
                });
            });

            if (compareClearBtn) {
                compareClearBtn.addEventListener('click', () => {
                    compareCheckboxes.forEach(cb => { cb.checked = false; });
                    updateCompareBar();
                });
            }
            updateCompareBar();
        }

        // AJAX Toggle Favorite + Toast
        const favButtons = document.querySelectorAll('.btn-toggle-favorite');
        const tokenInput = document.querySelector('#antiForgeryForm input[name="__RequestVerificationToken"]');

        favButtons.forEach(btn => {
            btn.addEventListener('click', async () => {
                const laptopId = btn.dataset.laptopId;
                const token = (window.getCsrfToken ? window.getCsrfToken() : '') || (tokenInput ? tokenInput.value : '');
                const formData = new URLSearchParams();
                formData.append('laptopId', laptopId);
                if (token) formData.append('__RequestVerificationToken', token);

                try {
                    const resp = await fetch('/Laptop/ToggleFavorite', {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/x-www-form-urlencoded',
                            'RequestVerificationToken': token
                        },
                        body: formData.toString()
                    });
                    const data = await resp.json();
                    if (data.requiresLogin) {
                        window.location.href = '/Account/Login?returnUrl=' + encodeURIComponent(window.location.pathname + window.location.search);
                        return;
                    }
                    if (data.success) {
                        const icon = btn.querySelector('i');
                        const label = btn.querySelector('.fav-label');
                        if (data.isFavorite) {
                            btn.classList.remove('btn-outline-danger');
                            btn.classList.add('btn-danger');
                            if (icon) icon.className = 'bi bi-bookmark-heart-fill';
                            if (label) label.textContent = 'Đã lưu';
                            window.showToast?.('✅ Đã lưu vào danh sách nhắm tới', 'success');
                        } else {
                            btn.classList.remove('btn-danger');
                            btn.classList.add('btn-outline-danger');
                            if (icon) icon.className = 'bi bi-bookmark-heart';
                            if (label) label.textContent = 'Lưu máy';
                            window.showToast?.('Đã bỏ khỏi danh sách máy đã lưu', 'info');
                        }
                    }
                } catch (err) {
                    console.error('Lỗi cập nhật yêu thích:', err);
                    window.showToast?.('Không thể cập nhật, vui lòng thử lại.', 'danger');
                }
            });
        });
    });
})();
