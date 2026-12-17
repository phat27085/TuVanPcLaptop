(function () {
    const STORAGE_KEY = 'sta_ai_chat_history_v1';
    const OPEN_KEY = 'sta_ai_chat_open_v1';

    const toggleBtn = document.getElementById('aiChatToggleBtn');
    const panel = document.getElementById('aiChatPanel');
    const closeBtn = document.getElementById('aiChatCloseBtn');
    const clearBtn = document.getElementById('aiChatClearBtn');
    const messagesEl = document.getElementById('aiChatMessages');
    const quickPromptsEl = document.getElementById('aiQuickPrompts');
    const form = document.getElementById('aiChatForm');
    const input = document.getElementById('aiChatInput');
    const sendBtn = document.getElementById('aiChatSendBtn');
    const modeLabel = document.getElementById('aiChatModeLabel');
    const titleLabel = document.getElementById('aiChatTitleLabel');

    function updateModeHeader(mode) {
        if (mode === 'gemini') {
            if (titleLabel) titleLabel.textContent = 'Trợ lý Gemini AI';
            if (modeLabel) modeLabel.textContent = 'Đang kết nối Gemini AI trực tuyến';
        } else {
            if (titleLabel) titleLabel.textContent = 'Trợ lý Tư vấn (Chế độ Cục bộ)';
            if (modeLabel) modeLabel.textContent = 'Phân tích từ dữ liệu Laptop & PC';
        }
    }

    if (!toggleBtn || !panel || !messagesEl) return;

    let history = [];
    try {
        const saved = sessionStorage.getItem(STORAGE_KEY);
        if (saved) history = JSON.parse(saved) || [];
    } catch { history = []; }

    function saveHistory() {
        try {
            sessionStorage.setItem(STORAGE_KEY, JSON.stringify(history.slice(-12)));
        } catch { }
    }

    function escapeHtml(str) {
        return (str || '')
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    }

    function formatMarkdownLite(text) {
        let safe = escapeHtml(text);
        safe = safe.replace(/\*\*(.+?)\*\*/g, '<strong>$1</strong>');
        safe = safe.replace(/\n/g, '<br>');
        return safe;
    }

    function renderMessages() {
        messagesEl.innerHTML = '';

        // Lời chào mặc định
        const welcomeDiv = document.createElement('div');
        welcomeDiv.className = 'ai-msg ai-msg-bot';
        welcomeDiv.innerHTML = `
            <div class="ai-bubble ai-bubble-bot">
                Chào bạn! Mình là <strong>Trợ lý Pixel</strong>. Cứ nhắn tự nhiên như đang hỏi bạn bè (VD: ngành học, phần mềm cần dùng, tầm tiền khoảng bao nhiêu), mình sẽ gợi ý máy hợp nhất cho!
            </div>`;
        messagesEl.appendChild(welcomeDiv);

        history.forEach(item => {
            const wrap = document.createElement('div');
            wrap.className = item.role === 'user' ? 'ai-msg ai-msg-user' : 'ai-msg ai-msg-bot';

            const bubble = document.createElement('div');
            bubble.className = item.role === 'user' ? 'ai-bubble ai-bubble-user' : 'ai-bubble ai-bubble-bot';
            bubble.innerHTML = item.role === 'user' ? escapeHtml(item.text) : formatMarkdownLite(item.text);

            if (item.role !== 'user' && item.mode === 'local') {
                const tag = document.createElement('div');
                tag.className = 'ai-mode-tag';
                tag.textContent = 'Chế độ tư vấn cục bộ';
                bubble.appendChild(tag);
            }

            if (item.role !== 'user' && Array.isArray(item.links) && item.links.length > 0) {
                const linksWrap = document.createElement('div');
                linksWrap.className = 'ai-links-wrap';
                item.links.forEach(lnk => {
                    const a = document.createElement('a');
                    a.href = lnk.url || '#';
                    a.className = 'ai-link-chip';
                    a.innerHTML = `<span>${escapeHtml(lnk.title)}</span>${lnk.badge ? `<span class="ai-link-badge">${escapeHtml(lnk.badge)}</span>` : ''}`;
                    linksWrap.appendChild(a);
                });
                bubble.appendChild(linksWrap);
            }

            wrap.appendChild(bubble);
            messagesEl.appendChild(wrap);
        });

        if (quickPromptsEl) {
            quickPromptsEl.style.display = history.length === 0 ? 'block' : 'none';
        }

        messagesEl.scrollTop = messagesEl.scrollHeight;
    }

    function setTyping(show) {
        const existing = document.getElementById('aiTypingIndicator');
        if (existing) existing.remove();
        if (!show) return;

        const div = document.createElement('div');
        div.id = 'aiTypingIndicator';
        div.className = 'ai-msg ai-msg-bot';
        div.innerHTML = `
            <div class="ai-bubble ai-bubble-bot text-muted fst-italic">
                <span class="spinner-grow spinner-grow-sm text-primary me-1" role="status"></span>
                Trợ lý Pixel đang suy nghĩ...
            </div>`;
        messagesEl.appendChild(div);
        messagesEl.scrollTop = messagesEl.scrollHeight;
    }

    async function sendMessage(text) {
        const clean = (text || '').trim();
        if (!clean) return;

        history.push({ role: 'user', text: clean });
        saveHistory();
        renderMessages();
    const lastBot = [...history].reverse().find(h => h.role !== 'user');
    if (lastBot) updateModeHeader(lastBot.mode);
        input.value = '';
        input.disabled = true;
        sendBtn.disabled = true;
        setTyping(true);

        try {
            const payloadHistory = history.slice(-7, -1).map(h => ({ role: h.role, text: h.text }));
            const csrf = window.getCsrfToken ? window.getCsrfToken() : '';
            const res = await fetch('/AiChat/Ask', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': csrf
                },
                body: JSON.stringify({ message: clean, history: payloadHistory })
            });

            if (res.status === 429) {
                const errData = await res.json().catch(() => ({}));
                history.push({
                    role: 'assistant',
                    text: errData.error || 'Bạn gửi câu hỏi quá nhanh. Vui lòng đợi 1 phút rồi thử lại nhé!',
                    mode: 'local',
                    links: []
                });
                saveHistory();
                return;
            }

            if (!res.ok) throw new Error('HTTP ' + res.status);
            const data = await res.json();

            updateModeHeader(data.mode);

            history.push({
                role: 'assistant',
                text: data.reply || 'Mình chưa tìm thấy thông tin phù hợp.',
                mode: data.mode || 'local',
                links: data.suggestedLinks || []
            });
            saveHistory();
        } catch {
            history.push({
                role: 'assistant',
                text: 'Kết nối tạm gián đoạn, bạn thử hỏi lại hoặc mở trang Tư vấn Laptop để xem gợi ý chi tiết nhé!',
                mode: 'local',
                links: [{ title: 'Mở Tư vấn Laptop', url: '/Laptop/Advisor', badge: 'Advisor' }]
            });
            saveHistory();
        } finally {
            setTyping(false);
            input.disabled = false;
            sendBtn.disabled = false;
            renderMessages();
    const lastBot = [...history].reverse().find(h => h.role !== 'user');
    if (lastBot) updateModeHeader(lastBot.mode);
            input.focus();
        }
    }

    function openPanel() {
        panel.classList.remove('d-none');
        try { sessionStorage.setItem(OPEN_KEY, '1'); } catch { }
        input.focus();
    }

    function closePanel() {
        panel.classList.add('d-none');
        try { sessionStorage.setItem(OPEN_KEY, '0'); } catch { }
    }

    toggleBtn.addEventListener('click', () => {
        if (panel.classList.contains('d-none')) openPanel();
        else closePanel();
    });

    if (closeBtn) closeBtn.addEventListener('click', closePanel);

    document.addEventListener('show.bs.modal', closePanel);

    if (clearBtn) {
        clearBtn.addEventListener('click', () => {
            history = [];
            saveHistory();
            renderMessages();
    const lastBot = [...history].reverse().find(h => h.role !== 'user');
    if (lastBot) updateModeHeader(lastBot.mode);
        });
    }

    document.querySelectorAll('.ai-quick-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            const prompt = btn.getAttribute('data-prompt');
            if (prompt) sendMessage(prompt);
        });
    });

    if (form) {
        form.addEventListener('submit', e => {
            e.preventDefault();
            sendMessage(input.value);
        });
    }

    renderMessages();
    const lastBot = [...history].reverse().find(h => h.role !== 'user');
    if (lastBot) updateModeHeader(lastBot.mode);
    try {
        if (sessionStorage.getItem(OPEN_KEY) === '1') {
            panel.classList.remove('d-none');
        }
    } catch { }
})();
