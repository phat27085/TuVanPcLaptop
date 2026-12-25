document.addEventListener('DOMContentLoaded', () => {
    const hasHover = window.matchMedia && window.matchMedia('(hover: hover)').matches;
    if (hasHover) {
        const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        tooltipTriggerList.forEach(el => new bootstrap.Tooltip(el));
    }

    const navbar = document.querySelector('.sta-navbar');
    if (navbar) {
        const syncNavScroll = () => navbar.classList.toggle('is-scrolled', window.scrollY > 12);
        syncNavScroll();
        window.addEventListener('scroll', syncNavScroll, { passive: true });
    }

    // Light / Dark Mode Toggle
    const themeBtn = document.getElementById('themeToggleBtn');
    const applyThemeIcon = (theme, animate = false) => {
        if (!themeBtn) return;
        const isDark = theme === 'dark';
        const tipText = isDark ? 'Chuyển sang giao diện Sáng' : 'Chuyển sang giao diện Tối';
        themeBtn.innerHTML = isDark
            ? '<i class="bi bi-sun-fill text-warning"></i>'
            : '<i class="bi bi-moon-stars-fill text-primary"></i>';
        themeBtn.setAttribute('title', tipText);
        themeBtn.setAttribute('data-bs-original-title', tipText);
        const tipInst = typeof bootstrap !== 'undefined' ? bootstrap.Tooltip.getInstance(themeBtn) : null;
        if (tipInst) {
            if (typeof tipInst.setContent === 'function') {
                tipInst.setContent({ '.tooltip-inner': tipText });
            }
            if (animate) tipInst.hide();
        }
        if (animate) {
            const icon = themeBtn.querySelector('i');
            if (icon) {
                icon.classList.add('rotating');
                setTimeout(() => icon.classList.remove('rotating'), 260);
            }
        }
    };

    const currentTheme = document.documentElement.getAttribute('data-bs-theme') || 'light';
    applyThemeIcon(currentTheme, false);

    themeBtn?.addEventListener('click', () => {
        const cur = document.documentElement.getAttribute('data-bs-theme') === 'dark' ? 'dark' : 'light';
        const next = cur === 'dark' ? 'light' : 'dark';
        document.documentElement.classList.add('sta-theme-switching');
        document.documentElement.setAttribute('data-bs-theme', next);
        try { localStorage.setItem('sta-theme', next); } catch { }
        applyThemeIcon(next, true);
        if (typeof bootstrap !== 'undefined') {
            bootstrap.Tooltip.getInstance(themeBtn)?.hide();
        }
        themeBtn.blur();
        window.dispatchEvent(new CustomEvent('sta-theme-changed', { detail: { theme: next } }));
        requestAnimationFrame(() => {
            requestAnimationFrame(() => {
                document.documentElement.classList.remove('sta-theme-switching');
            });
        });
    });

    // Toggle Show / Hide Password across all password inputs
    document.addEventListener('click', (e) => {
        const btn = e.target.closest('.sta-password-toggle');
        if (!btn) return;
        const group = btn.closest('.sta-password-group');
        const input = group ? group.querySelector('input') : null;
        if (!input) return;

        const isHidden = input.type === 'password';
        input.type = isHidden ? 'text' : 'password';
        const icon = btn.querySelector('i');
        if (icon) {
            icon.classList.toggle('bi-eye', !isHidden);
            icon.classList.toggle('bi-eye-slash', isHidden);
        }
        const label = isHidden ? 'Ẩn mật khẩu' : 'Hiện mật khẩu';
        btn.setAttribute('aria-label', label);
        btn.setAttribute('title', label);
    });
});

window.getCsrfToken = function () {
    return document.querySelector('meta[name="csrf-token"]')?.getAttribute('content')
        || document.querySelector('input[name="__RequestVerificationToken"]')?.value
        || '';
};

window.showToast = function (message, variant = 'success') {
    const container = document.getElementById('staToastContainer');
    if (!container || typeof bootstrap === 'undefined') return;

    const bgMap = {
        success: 'text-bg-success',
        warning: 'text-bg-warning',
        danger: 'text-bg-danger',
        info: 'text-bg-primary'
    };
    const cls = bgMap[variant] || 'text-bg-dark';

    const toastEl = document.createElement('div');
    toastEl.className = `toast align-items-center ${cls} border-0 shadow`;
    toastEl.setAttribute('role', 'alert');
    toastEl.setAttribute('aria-live', 'assertive');
    toastEl.setAttribute('aria-atomic', 'true');
    toastEl.innerHTML = `
        <div class="d-flex">
            <div class="toast-body fw-semibold small"></div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Đóng"></button>
        </div>`;
    toastEl.querySelector('.toast-body').textContent = message;
    container.appendChild(toastEl);

    const toast = new bootstrap.Toast(toastEl, { delay: 3000 });
    toastEl.addEventListener('hidden.bs.toast', () => toastEl.remove());
    toast.show();
};

window.submitFeedback = async function (featureType, isHelpful, majorId, containerEl) {
    const csrf = window.getCsrfToken ? window.getCsrfToken() : '';
    const btns = containerEl ? containerEl.querySelectorAll('button') : [];
    btns.forEach(b => b.disabled = true);

    try {
        const resp = await fetch('/Feedback/Submit', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': csrf
            },
            body: JSON.stringify({
                featureType,
                isHelpful: !!isHelpful,
                majorId: majorId ? parseInt(majorId, 10) : null
            })
        });
        if (resp.status === 429) {
            window.showToast?.('Bạn gửi đánh giá quá nhanh, vui lòng thử lại sau 1 phút.', 'warning');
            btns.forEach(b => b.disabled = false);
            return;
        }
        const data = await resp.json();
        if (data.success) {
            window.showToast?.(data.message || 'Cảm ơn bạn đã đánh giá!', 'success');
            if (containerEl) {
                containerEl.innerHTML = `<span class="small text-success fw-semibold"><i class="bi bi-check-circle-fill me-1"></i>Đã ghi nhận đánh giá của bạn. Cảm ơn!</span>`;
            }
        } else {
            btns.forEach(b => b.disabled = false);
        }
    } catch {
        btns.forEach(b => b.disabled = false);
        window.showToast?.('Không thể gửi đánh giá lúc này.', 'danger');
    }
};
