"use strict";

var currentUserId = '';
var currentUserName = '';

const EDIT_DELETE_WINDOW_MINUTES = 5;

function sameUserId(a, b) {
    const aa = String(a ?? '').trim().toLowerCase();
    const bb = String(b ?? '').trim().toLowerCase();
    if (!aa || !bb) return false;
    return aa === bb;
}

function parseIsoDate(value) {
    if (!value) return null;
    const d = new Date(value);
    return Number.isNaN(d.getTime()) ? null : d;
}

function minutesSince(date) {
    if (!date) return Number.POSITIVE_INFINITY;
    return (Date.now() - date.getTime()) / 60000;
}

function getEditDeleteExpiryMs(sentAt) {
    if (!sentAt) return null;
    return sentAt.getTime() + (EDIT_DELETE_WINDOW_MINUTES * 60 * 1000);
}

function scheduleEditDeleteMenuExpiry(msgWrapperEl, expiresAtMs) {
    if (!msgWrapperEl || !expiresAtMs) return;
    const delay = Math.max(0, expiresAtMs - Date.now());
    const applyExpiry = () => {
        const opt = msgWrapperEl.querySelector('.message-options');
        if (!opt) return;

        opt.querySelectorAll('[data-edit-delete="1"]').forEach(li => li.remove());

        const remainingItems = opt.querySelectorAll('li');
        if (remainingItems.length === 0) {
            opt.remove();
        }
    };

    if (delay <= 0) {
        applyExpiry();
        return;
    }

    window.setTimeout(applyExpiry, delay);
}

let messageOptionsWired = false;
function wireMessageOptionsGlobalClose() {
    if (messageOptionsWired || typeof document === 'undefined') return;
    messageOptionsWired = true;

    document.addEventListener('click', () => {
        document.querySelectorAll('.message-options.open').forEach(el => el.classList.remove('open'));
    });
}

function toggleMessageOptions(evt) {
    try {
        evt?.stopPropagation?.();
        const btn = evt?.currentTarget;
        const root = btn?.closest?.('.message-options');
        if (!root) return;

        const isOpen = root.classList.contains('open');
        document.querySelectorAll('.message-options.open').forEach(el => el.classList.remove('open'));
        if (!isOpen) root.classList.add('open');
    } catch {
    }
}

function readChatContextFromDom() {
    try {
        const el = document.getElementById('chatContext');
        if (!el) return { id: '', name: '' };

        const id = el.getAttribute('data-current-user-id') || '';
        const name = el.getAttribute('data-current-user-name') || '';
        return { id, name };
    } catch {
        return { id: '', name: '' };
    }
}

function bootstrapCurrentUserGlobals() {
    if (typeof window === 'undefined') return;

    let id = (typeof window.currentUserId === 'string') ? window.currentUserId : '';
    let name = (typeof window.currentUserName === 'string') ? window.currentUserName : '';

    if (!id || !name) {
        const fromDom = readChatContextFromDom();
        if (!id) id = fromDom.id;
        if (!name) name = fromDom.name;
    }

    if (typeof id !== 'string') id = '';
    if (typeof name !== 'string') name = '';

    window.currentUserId = id;
    window.currentUserName = name;
    currentUserId = id;
    currentUserName = name;
}

bootstrapCurrentUserGlobals();
wireMessageOptionsGlobalClose();
if (typeof document !== 'undefined' && document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', bootstrapCurrentUserGlobals);
}

var connection = (typeof window !== 'undefined' && window.connection)
    ? window.connection
    : new signalR.HubConnectionBuilder()
        .withUrl("/chatHub")
        .withAutomaticReconnect()
        .build();

let activeConversationId = null;
let targetUserId = null;

var connectionStartPromise = (typeof window !== 'undefined' && window.connectionStartPromise)
    ? window.connectionStartPromise
    : connection.start()
        .then(() => {
            console.log("Chat connected.");
        })
        .catch(err => {
            console.error(err.toString());
        });

if (typeof window !== 'undefined') {
    window.connection = connection;
    window.connectionStartPromise = connectionStartPromise;
}

connectionStartPromise
    .then(async () => {
        try {
            const onlineUsers = await connection.invoke("GetOnlineUsers");
            if (Array.isArray(onlineUsers)) {
                onlineUsers.forEach(u => setPresenceDot(u, true));
            }
        } catch (e) {
            console.error("Failed to fetch online users", e);
        }
    })
    .catch(() => { });

function loadChat(conversationId, tUserId, tUserName, evt) {
    bootstrapCurrentUserGlobals();
    activeConversationId = conversationId;
    targetUserId = tUserId;
    
    document.querySelectorAll('.conversation-item').forEach(el => el.classList.remove('active'));
    if (evt && evt.currentTarget) {
        evt.currentTarget.classList.add('active');
    }

    const chatArea = document.getElementById('chatArea');
    chatArea.innerHTML = `
        <div class="chat-header">
            <div style="display:flex; flex-direction: column; min-width: 0;">
                <h5 id="chatHeaderName" class="mb-0 fw-bold text-dark" style="white-space: nowrap; overflow: hidden; text-overflow: ellipsis;"></h5>
                <div id="chatStatus" class="text-muted" style="font-size: 0.85rem; line-height: 1.2;"></div>
            </div>
            <div class="d-flex gap-2">
                <button class="btn btn-outline-primary btn-sm rounded-pill px-3" type="button" id="voiceCallBtn"><i data-lucide="phone" style="width: 14px; height: 14px; margin-right: 4px;"></i>Voice</button>
                <button class="btn btn-primary btn-sm rounded-pill px-3" type="button" id="videoCallBtn"><i data-lucide="video" style="width: 14px; height: 14px; margin-right: 4px;"></i>Video</button>
            </div>
        </div>
        <div class="chat-messages" id="messagesList"></div>
        <div id="pendingAttachmentsRow" class="pending-attachments" style="display:none;"></div>
        <div class="chat-input-area">
            <input type="file" id="fileInput" style="display:none" multiple />
            <div style="position: relative; display: inline-flex;">
                <button class="btn btn-light rounded-circle" onclick="openAttachmentPicker()" title="Attach Files"><i data-lucide="paperclip" style="width: 18px; height: 18px;"></i></button>
                <span id="attachCountBadge" class="attach-badge" style="display:none;">0</span>
            </div>
            <button class="btn btn-light rounded-circle text-danger" id="micBtn" onclick="toggleVoiceRecord()" title="Record Voice"><i data-lucide="mic" style="width: 18px; height: 18px;"></i></button>
            <span id="recordingTimer" style="display:none; min-width: 54px; font-variant-numeric: tabular-nums; color: #dc3545; font-weight: 600;">00:00</span>
            <input type="text" id="messageInput" class="chat-input" placeholder="Type a message..." onkeypress="handleKeyPress(event)" />
            <button class="chat-btn" id="sendBtn" onclick="sendMessage()"><i data-lucide="send" style="width: 18px; height: 18px; margin-left: -2px;"></i></button>
        </div>
    `;

    const headerName = document.getElementById('chatHeaderName');
    if (headerName) headerName.textContent = tUserName || '';

    const voiceBtn = document.getElementById('voiceCallBtn');
    if (voiceBtn) voiceBtn.addEventListener('click', () => makeCall(tUserId, false));

    const videoBtn = document.getElementById('videoCallBtn');
    if (videoBtn) videoBtn.addEventListener('click', () => makeCall(tUserId, true));

    setupAttachmentPicker();
    refreshUserPresence(tUserId);
    fetchMessages(conversationId);
    setTimeout(() => { if (window.lucide) { lucide.createIcons(); } }, 50);
}

async function fetchMessages(conversationId) {
    const response = await fetch(`/Chat/GetMessages?conversationId=${conversationId}`);
    const messages = await response.json();
    
    const list = document.getElementById('messagesList');
    list.innerHTML = "";
    messages.forEach(msg => appendMessage(msg));
    scrollToBottom();

    await markConversationRead(conversationId);
}

let markReadInFlight = false;
async function markConversationRead(conversationId) {
    if (!conversationId) return;
    if (markReadInFlight) return;
    markReadInFlight = true;

    try {
        const body = `conversationId=${encodeURIComponent(conversationId)}`;
        const response = await fetch('/Chat/MarkRead', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded'
            },
            body
        });

        if (!response.ok) return;
        const data = await response.json();
        const markedIds = Array.isArray(data?.markedIds) ? data.markedIds : [];
        if (markedIds.length > 0 && targetUserId) {
            connection.invoke('MessagesRead', targetUserId, conversationId, markedIds);
        }
    } catch (e) {
        console.error('MarkRead failed', e);
    } finally {
        markReadInFlight = false;
    }
}

function escapeHtml(str) {
    return String(str)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#39;');
}

function normalizeSafeUrl(url) {
    if (!url || typeof url !== 'string') return '';

    const trimmed = url.trim();
    if (!trimmed) return '';

    if (trimmed.startsWith('/') || trimmed.startsWith('http://') || trimmed.startsWith('https://')) {
        return trimmed;
    }

    if (!trimmed.includes(':')) {
        return '/' + trimmed.replace(/^~?\/?/, '');
    }

    return '';
}

function parseCallLogPayload(content) {
    if (!content || typeof content !== 'string') return null;

    try {
        const obj = JSON.parse(content);
        if (!obj || typeof obj !== 'object') return null;

        const event = typeof obj.event === 'string' ? obj.event : null;
        const kind = typeof obj.kind === 'string' ? obj.kind : null;

        let durationSeconds = null;
        if (typeof obj.durationSeconds === 'number' && Number.isFinite(obj.durationSeconds)) {
            durationSeconds = Math.max(0, Math.floor(obj.durationSeconds));
        }

        return { event, kind, durationSeconds };
    } catch {
        return null;
    }
}

function formatCallDuration(seconds) {
    const s = Math.max(0, Math.floor(seconds || 0));
    const h = Math.floor(s / 3600);
    const m = Math.floor((s % 3600) / 60);
    const r = s % 60;

    if (h > 0) {
        return `${String(h)}:${String(m).padStart(2, '0')}:${String(r).padStart(2, '0')}`;
    }

    return `${String(m)}:${String(r).padStart(2, '0')}`;
}

function formatRelativeAgo(isoUtc) {
    if (!isoUtc) return '';

    const d = new Date(isoUtc);
    if (Number.isNaN(d.getTime())) return '';

    const now = Date.now();
    const diffMs = Math.max(0, now - d.getTime());

    const sec = Math.floor(diffMs / 1000);
    if (sec < 10) return 'just now';
    if (sec < 60) return `${sec} seconds ago`;

    const min = Math.floor(sec / 60);
    if (min === 1) return '1 minute ago';
    if (min < 60) return `${min} minutes ago`;

    const hr = Math.floor(min / 60);
    if (hr === 1) return '1 hour ago';
    if (hr < 24) return `${hr} hours ago`;

    const day = Math.floor(hr / 24);
    if (day === 1) return '1 day ago';
    return `${day} days ago`;
}

function buildCallLogText(msg, payload) {
    const kindLabel = payload?.kind === 'video' ? 'video' : 'voice';

    if (payload?.event === 'missed') {
        if (msg.senderId && msg.senderId !== currentUserId) {
            const name = msg.senderName || 'Unknown';
            return `Missed ${kindLabel} call from ${name}`;
        }
        return `Unanswered ${kindLabel} call`;
    }

    if (payload?.event === 'ended') {
        const ago = formatRelativeAgo(msg.sentAt);
        const duration = payload.durationSeconds != null ? formatCallDuration(payload.durationSeconds) : null;

        const parts = [];
        parts.push(ago ? `Call ended ${ago}` : 'Call ended');
        if (duration) parts.push(`Duration ${duration}`);

        return parts.join(' • ');
    }

    return 'Call';
}

function appendMessage(msg) {
    bootstrapCurrentUserGlobals();
    const list = document.getElementById('messagesList');
    if (!list) return;

    if (msg.type === 'CallLog') {
        const payload = parseCallLogPayload(msg.content);
        const text = buildCallLogText(msg, payload);
        const timeStr = msg.sentAt
            ? new Date(msg.sentAt).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
            : '';

        const msgWrapper = document.createElement('div');
        msgWrapper.className = 'msg-wrapper system';
        msgWrapper.id = `msg-${msg.id}`;

        const bubble = document.createElement('div');
        bubble.className = 'message call-log mx-2';

        const row = document.createElement('div');
        row.style.display = 'flex';
        row.style.alignItems = 'center';
        row.style.justifyContent = 'center';
        row.style.gap = '8px';

        const icon = document.createElement('i');
        icon.setAttribute('data-lucide', payload?.kind === 'video' ? 'video' : 'phone');
        icon.style.width = '16px';
        icon.style.height = '16px';

        const span = document.createElement('span');
        span.textContent = text;

        row.appendChild(icon);
        row.appendChild(span);
        bubble.appendChild(row);

        if (timeStr) {
            const small = document.createElement('small');
            small.className = 'text-muted';
            small.style.display = 'block';
            small.style.textAlign = 'center';
            small.style.fontSize = '0.70rem';
            small.style.marginTop = '4px';
            small.textContent = timeStr;
            bubble.appendChild(small);
        }

        msgWrapper.appendChild(bubble);
        list.appendChild(msgWrapper);

        if (window.lucide) {
            lucide.createIcons();
        }

        return;
    }

    const isSentByMe = sameUserId(msg.senderId, currentUserId);
    const isDeleted = msg.content === "[deleted]";

    const sentAt = parseIsoDate(msg.sentAt);
    const timeStr = sentAt
        ? sentAt.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
        : '';

    const isEdited = !!(msg.editedAtUtc) && !isDeleted;

    const attachmentUrl = normalizeSafeUrl(msg.attachmentUrl);

    const withinEditWindow = isSentByMe && !isDeleted && (minutesSince(sentAt) < EDIT_DELETE_WINDOW_MINUTES);
    const isDeletable = withinEditWindow;
    const canEdit = isDeletable && String(msg.type || '').toLowerCase() === 'text';
    const canDelete = isDeletable;
    
    const msgWrapper = document.createElement("div");
    msgWrapper.className = `msg-wrapper ${isSentByMe ? 'sent' : 'received'}`;
    msgWrapper.id = `msg-${msg.id}`;

    let contentHtml = '';
    if (isDeleted) {
        contentHtml = `<span>This message was deleted</span>`;
    } else if (msg.type === "Image" && attachmentUrl) {
        contentHtml = `<a href="${attachmentUrl}" target="_blank" rel="noopener noreferrer"><img src="${attachmentUrl}" class="message-img" style="max-width: 100%; border-radius: 8px;" /></a>`;
    } else if (msg.type === "VoiceNote" && attachmentUrl) {
        contentHtml = `<audio controls src="${attachmentUrl}" style="height: 44px; max-width: 250px;"></audio>`;
    } else if (msg.type === "Video" && attachmentUrl) {
        contentHtml = `<video controls src="${attachmentUrl}" style="max-width: 250px; border-radius: 8px;"></video>`;
    } else if (msg.type === "File" && attachmentUrl) {
        const nameSpan = document.createElement('span');
        nameSpan.textContent = msg.content || 'File';
        const safeName = nameSpan.innerHTML;
        contentHtml = `<a href="${attachmentUrl}" target="_blank" rel="noopener noreferrer" class="${isSentByMe ? 'text-white' : 'text-primary'} text-decoration-none" style="display: flex; align-items: center; gap: 4px;"><i data-lucide="file" style="width: 16px; height: 16px;"></i> ${safeName}</a>`;
    } else { 
        const div = document.createElement('div');
        div.textContent = msg.content;
        contentHtml = div.innerHTML;
    }

    let readIconHtml = '';
    if (isSentByMe) {
        readIconHtml = msg.isRead 
            ? '<i data-lucide="check-check" style="width: 14px; height: 14px; margin-left: 2px; color: #a5f3fc;"></i>' 
            : '<i data-lucide="check" style="width: 14px; height: 14px; margin-left: 2px; color: rgba(255,255,255,0.7);"></i>';
    }

    const hasDownload = !isDeleted && !!attachmentUrl && (msg.type === "Image" || msg.type === "File" || msg.type === "VoiceNote" || msg.type === "Video");
    const showOptions = canDelete || canEdit || hasDownload;

    let optionsHtml = '';
    if (showOptions) {
        const downloadItem = hasDownload
            ? `<li><a href="${attachmentUrl}" download rel="noopener noreferrer"><i data-lucide="download" style="width:14px; height:14px; margin-right: 8px;"></i> Download</a></li>`
            : '';

        const menuStyle = isSentByMe
            ? 'right: 0; left: auto;'
            : 'left: 0; right: auto;';

        const purposeAttr = (canEdit || canDelete) ? 'data-purpose="edit-delete"' : '';

        optionsHtml = `
            <div class="message-options align-self-start px-1 mx-1" ${purposeAttr}>
                <button class="message-options-btn" type="button" aria-label="Message options" onclick="toggleMessageOptions(event)">
                    <i data-lucide="more-vertical" style="width: 16px; height: 16px;"></i>
                </button>
                <ul class="message-options-menu" style="${menuStyle}">
                    ${downloadItem}
                    ${canEdit ? `<li data-edit-delete="1"><a href="javascript:void(0)" onclick="openEditModal(${msg.id})"><i data-lucide="edit-2" style="width:14px; height:14px; margin-right: 8px;"></i> Edit</a></li>` : ''}
                    ${canDelete ? `<li data-edit-delete="1"><a href="javascript:void(0)" class="text-danger" onclick="openDeleteModal(${msg.id})"><i data-lucide="trash-2" style="width:14px; height:14px; margin-right: 8px;"></i> Delete</a></li>` : ''}
                </ul>
            </div>
        `;
    }

    const initial = msg.senderName ? msg.senderName.charAt(0).toUpperCase() : '?';
    const safeInitial = escapeHtml(initial);
    let avatarHtml = `<div class="rounded-circle bg-primary text-white d-flex align-items-center justify-content-center shadow-sm" style="width: 32px; height: 32px; font-weight: bold; font-size: 14px; flex-shrink: 0;">${safeInitial}</div>`;
    
    const avatarUrl = normalizeSafeUrl(msg.senderAvatar);
    if (avatarUrl) {
        avatarHtml = `
            <div style="position: relative; width: 32px; height: 32px; flex-shrink: 0;">
                <img src="${avatarUrl}" class="rounded-circle shadow-sm" style="width: 100%; height: 100%; object-fit: cover;" onerror="this.style.display='none'; this.nextElementSibling.style.display='flex';" />
                <div class="rounded-circle bg-primary text-white align-items-center justify-content-center shadow-sm" style="display: none; width: 100%; height: 100%; font-weight: bold; font-size: 14px;">${safeInitial}</div>
            </div>
        `;
    }

    const editedHtml = `<span id="edited-${msg.id}" class="message-edited" style="display:${isEdited ? 'inline' : 'none'};">· edited</span>`;

    if (isSentByMe) {
        msgWrapper.innerHTML = `
            <div class="message sent${isDeleted ? ' deleted' : ''} mx-2" style="min-width: 100px;">
                <div id="msg-content-${msg.id}" class="message-body">${contentHtml}</div>
                <div class="message-meta">
                    <span class="message-time">${timeStr}</span>
                    ${editedHtml}
                    <span id="receipt-${msg.id}" class="message-receipt">${readIconHtml}</span>
                </div>
            </div>
            ${optionsHtml}
        `;
    } else {
        msgWrapper.innerHTML = `
            ${avatarHtml}
            <div class="message received${isDeleted ? ' deleted' : ''} mx-2" style="min-width: 100px;">
                <div id="msg-content-${msg.id}" class="message-body">${contentHtml}</div>
                <div class="message-meta">
                    <span class="message-time">${timeStr}</span>
                    ${editedHtml}
                </div>
            </div>
            ${optionsHtml}
        `;
    }

    list.appendChild(msgWrapper);

    if (withinEditWindow) {
        const expiresAtMs = getEditDeleteExpiryMs(sentAt);
        scheduleEditDeleteMenuExpiry(msgWrapper, expiresAtMs);
    }
    
    if (window.lucide) {
        lucide.createIcons();
    }
}

function scrollToBottom() {
    const list = document.getElementById('messagesList');
    if (!list) return;
    list.scrollTop = list.scrollHeight;
}

function escapeCssValue(value) {
    if (window.CSS && typeof window.CSS.escape === 'function') {
        return window.CSS.escape(value);
    }
    return String(value).replace(/"/g, '\\"');
}

function setPresenceDot(userId, isOnline) {
    if (!userId) return;
    const safe = escapeCssValue(userId);
    const dots = document.querySelectorAll(`[data-presence-user-id="${safe}"]`);
    dots.forEach(dot => {
        if (isOnline) {
            dot.classList.add('online');
            dot.title = 'Online';
        } else {
            dot.classList.remove('online');
            dot.title = 'Offline';
        }
    });
}

function formatLastSeen(isoUtc) {
    if (!isoUtc) return 'Offline';

    const d = new Date(isoUtc);
    if (Number.isNaN(d.getTime())) return 'Offline';

    const now = new Date();
    const sameDay = d.toDateString() === now.toDateString();
    const time = d.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });

    if (sameDay) {
        return `Last seen today at ${time}`;
    }

    const date = d.toLocaleDateString([], { year: 'numeric', month: 'short', day: '2-digit' });
    return `Last seen ${date} at ${time}`;
}

function setChatStatusText(isOnline, lastSeenUtc) {
    const el = document.getElementById('chatStatus');
    if (!el) return;

    if (isOnline) {
        el.textContent = 'Online';
        return;
    }

    el.textContent = formatLastSeen(lastSeenUtc);
}

async function refreshUserPresence(userId) {
    if (!userId) return;

    try {
        await connectionStartPromise;
        const status = await connection.invoke('GetUserStatus', userId);
        const isOnline = !!(status && status.isOnline);
        const lastSeenUtc = status && status.lastSeenUtc ? status.lastSeenUtc : null;

        setPresenceDot(userId, isOnline);
        if (userId === targetUserId) {
            setChatStatusText(isOnline, lastSeenUtc);
        }
    } catch (e) {
        console.error('Failed to refresh presence', e);
    }
}

let pendingAttachments = [];

function openAttachmentPicker() {
    const input = document.getElementById('fileInput');
    if (!input) return;

    input.value = '';
    input.click();
}

function setupAttachmentPicker() {
    pendingAttachments = [];

    const input = document.getElementById('fileInput');
    if (!input) return;

    input.onchange = () => {
        const selected = Array.from(input.files ?? []);
        if (selected.length === 0) {
            updatePendingAttachmentsUI();
            return;
        }

        for (const f of selected) {
            const key = getAttachmentKey(f);
            if (!pendingAttachments.some(x => getAttachmentKey(x) === key)) {
                pendingAttachments.push(f);
            }
        }

        syncFileInputWithPending();
        updatePendingAttachmentsUI();
    };

    syncFileInputWithPending();
    updatePendingAttachmentsUI();
}

function getAttachmentKey(file) {
    return `${file.name}|${file.size}|${file.lastModified}`;
}

function syncFileInputWithPending() {
    const input = document.getElementById('fileInput');
    if (!input) return;

    const dt = new DataTransfer();
    for (const f of pendingAttachments) {
        dt.items.add(f);
    }
    input.files = dt.files;
}

function removePendingAttachment(index) {
    if (index < 0 || index >= pendingAttachments.length) return;

    pendingAttachments.splice(index, 1);
    syncFileInputWithPending();
    updatePendingAttachmentsUI();
}

function clearPendingAttachments() {
    pendingAttachments = [];
    syncFileInputWithPending();

    const input = document.getElementById('fileInput');
    if (input) input.value = '';

    updatePendingAttachmentsUI();
}

function updatePendingAttachmentsUI() {
    const badge = document.getElementById('attachCountBadge');
    const row = document.getElementById('pendingAttachmentsRow');

    if (badge) {
        if (pendingAttachments.length > 0) {
            badge.textContent = String(pendingAttachments.length);
            badge.style.display = 'inline-flex';
        } else {
            badge.textContent = '0';
            badge.style.display = 'none';
        }
    }

    if (!row) return;

    if (pendingAttachments.length === 0) {
        row.style.display = 'none';
        row.innerHTML = '';
        return;
    }

    row.style.display = 'flex';
    row.innerHTML = '';

    pendingAttachments.forEach((f, idx) => {
        const chip = document.createElement('div');
        chip.className = 'attachment-chip';

        const name = document.createElement('span');
        name.textContent = f.name;

        const btn = document.createElement('button');
        btn.type = 'button';
        btn.className = 'attachment-remove';
        btn.title = 'Remove';
        btn.innerHTML = '<i data-lucide="x" style="width: 16px; height: 16px;"></i>';
        btn.addEventListener('click', () => removePendingAttachment(idx));

        chip.appendChild(name);
        chip.appendChild(btn);
        row.appendChild(chip);
    });

    if (window.lucide) {
        lucide.createIcons();
    }
}

function markMessageEdited(msgId) {
    const editedSpan = document.getElementById(`edited-${msgId}`);
    if (editedSpan) {
        editedSpan.style.display = 'inline';
    }
}

function markMessageDeleted(msgId) {
    const wrapper = document.getElementById(`msg-${msgId}`);
    if (!wrapper) return;

    const bubble = wrapper.querySelector('.message');
    const contentDiv = document.getElementById(`msg-content-${msgId}`);

    if (contentDiv) {
        contentDiv.textContent = 'This message was deleted';
    }

    if (bubble) {
        bubble.classList.add('deleted');
    }

    const options = wrapper.querySelector('.message-options');
    if (options) {
        options.remove();
    }

    const editedSpan = document.getElementById(`edited-${msgId}`);
    if (editedSpan) {
        editedSpan.style.display = 'none';
    }
}

function handleKeyPress(e) {
    if (e.key === 'Enter') {
        sendMessage();
    }
}

async function sendMessage() {
    if (!activeConversationId) return;

    const input = document.getElementById('messageInput');
    const fileInput = document.getElementById('fileInput');
    const text = (input?.value ?? '').trim();
    const files = Array.from(fileInput?.files ?? []);

    if (!text && files.length === 0) return;

    if (input) input.value = "";

    if (text) {
        const formData = new FormData();
        formData.append('conversationId', activeConversationId);
        formData.append('content', text);
        formData.append('type', "Text");
        await sendSingleMessage(formData);
    }

    for (const file of files) {
        const formData = new FormData();
        formData.append('conversationId', activeConversationId);

        let msgType = "File";
        if (file.type && file.type.startsWith("image/")) msgType = "Image";

        formData.append('attachment', file);
        formData.append('content', file.name);
        formData.append('type', msgType);
        await sendSingleMessage(formData);
    }

    clearPendingAttachments();
}

async function sendSingleMessage(formData) {
    try {
        const response = await fetch('/Chat/SendMessage', {
            method: 'POST',
            body: formData
        });
        const msg = await response.json();
        appendMessage(msg);
        scrollToBottom();

        connection.invoke("NotifyNewMessage", targetUserId, activeConversationId, msg.id, msg.content, msg.type, msg.attachmentUrl);
    } catch(e) {
        console.error("Failed to send", e);
    }
}

connection.on("ReceiveMessage", (convId, msgId, content, type, attachmentUrl, senderId, senderName, senderAvatar) => {
    if (activeConversationId === convId) {
        const msg = {
            id: msgId,
            content: content,
            type: type,
            attachmentUrl: attachmentUrl,
            senderId: senderId,
            sentAt: new Date().toISOString(),
            senderAvatar: senderAvatar || '',
            senderName: senderName || ''
        };
        appendMessage(msg);
        scrollToBottom();

        markConversationRead(convId);
    }
});

connection.on("MessagesMarkedAsRead", (convId, messageIds) => {
    if (activeConversationId === convId) {
        messageIds.forEach(id => {
            const receiptSpan = document.getElementById(`receipt-${id}`);
            if (receiptSpan) {
                receiptSpan.innerHTML = '<i data-lucide="check-check" style="width: 12px; height: 12px; margin-left: 4px; color: #a5f3fc;"></i>';
            }
        });
        if(window.lucide) { lucide.createIcons(); }
    }
});

connection.on("UserOnlineStatusChanged", (userId, isOnline, lastSeenUtc) => {
    setPresenceDot(userId, !!isOnline);

    if (userId && userId === targetUserId) {
        setChatStatusText(!!isOnline, lastSeenUtc);
    }
});

connection.on("MessageEdited", (msgId, newContent) => {
    const contentDiv = document.getElementById(`msg-content-${msgId}`);
    if (contentDiv) {
        contentDiv.textContent = newContent;
        markMessageEdited(msgId);
    }
});

connection.on("MessageDeleted", (msgId) => {
    markMessageDeleted(msgId);
});

let activeMessageIdToEdit = null;
let activeMessageIdToDelete = null;

function openEditModal(msgId) {
    activeMessageIdToEdit = msgId;

    const contentEl = document.getElementById(`msg-content-${msgId}`);
    document.getElementById('editMessageInput').value = contentEl ? (contentEl.textContent ?? '') : '';

    document.getElementById('customActionModalOverlay').style.display = 'flex';
}

function closeEditModal() {
    activeMessageIdToEdit = null;
    document.getElementById('customActionModalOverlay').style.display = 'none';
}

async function submitEditModal() {
    if (!activeMessageIdToEdit) return;
    const newContent = document.getElementById('editMessageInput').value.trim();
    if (newContent !== '') {
        try {
            const msgId = activeMessageIdToEdit;
            const response = await fetch(`/Chat/EditMessage`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded'
                },
                body: `messageId=${msgId}&newContent=${encodeURIComponent(newContent)}`
            });
            const data = await response.json();
            if (data.success) {
                document.getElementById(`msg-content-${msgId}`).textContent = newContent;
                markMessageEdited(msgId);
                if(targetUserId) connection.invoke("NotifyMessageEdited", targetUserId, msgId, newContent);
            }
        } catch(e) { console.error("Edit failed", e); }
    }
    closeEditModal();
}

function openDeleteModal(msgId) {
    activeMessageIdToDelete = msgId;
    document.getElementById('customDeleteModalOverlay').style.display = 'flex';
}

function closeDeleteModal() {
    activeMessageIdToDelete = null;
    document.getElementById('customDeleteModalOverlay').style.display = 'none';
}

async function submitDeleteModal() {
    if (!activeMessageIdToDelete) return;
    try {
        const msgId = activeMessageIdToDelete;
        const response = await fetch(`/Chat/DeleteMessage?messageId=${msgId}`, {
            method: 'DELETE'
        });
        const data = await response.json();
        if (data.success) {
            markMessageDeleted(msgId);
            if(targetUserId) connection.invoke("NotifyMessageDeleted", targetUserId, msgId);
        }
    } catch(e) { console.error("Delete failed", e); }
    closeDeleteModal();
}

let mediaRecorder;
let audioChunks = [];
let localAudioStream = null;
let recordingTimerInterval = null;
let recordingStartedAt = 0;

function formatRecordingDuration(totalSeconds) {
    const m = Math.floor(totalSeconds / 60);
    const s = totalSeconds % 60;
    return `${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}`;
}

function startRecordingTimer() {
    const timer = document.getElementById('recordingTimer');
    if (!timer) return;

    recordingStartedAt = Date.now();
    timer.textContent = '00:00';
    timer.style.display = 'inline-block';

    if (recordingTimerInterval) {
        clearInterval(recordingTimerInterval);
    }

    recordingTimerInterval = setInterval(() => {
        const seconds = Math.floor((Date.now() - recordingStartedAt) / 1000);
        timer.textContent = formatRecordingDuration(seconds);
    }, 250);
}

function stopRecordingTimer() {
    const timer = document.getElementById('recordingTimer');
    if (recordingTimerInterval) {
        clearInterval(recordingTimerInterval);
        recordingTimerInterval = null;
    }
    if (timer) {
        timer.style.display = 'none';
        timer.textContent = '00:00';
    }
}

function toggleVoiceRecord() {
    if (mediaRecorder && mediaRecorder.state === 'recording') {
        stopVoiceRecord();
    } else {
        startVoiceRecord();
    }
}

async function startVoiceRecord() {
    if (!activeConversationId) return;

    try {
        audioChunks = [];

        if (!localAudioStream) {
            localAudioStream = await navigator.mediaDevices.getUserMedia({ audio: true });
        }

        mediaRecorder = new MediaRecorder(localAudioStream);

        mediaRecorder.ondataavailable = e => {
            if (e.data && e.data.size > 0) {
                audioChunks.push(e.data);
            }
        };

        mediaRecorder.onstop = () => {
            stopRecordingTimer();

            const audioBlob = new Blob(audioChunks, { type: 'audio/webm' });
            audioChunks = [];

            if (audioBlob.size > 0) {
                const audioFile = new File([audioBlob], "voicenote.webm", { type: 'audio/webm' });
                sendVoiceNote(audioFile);
            }

            if (localAudioStream) {
                localAudioStream.getTracks().forEach(track => track.stop());
                localAudioStream = null;
            }
        };

        const micBtn = document.getElementById('micBtn');
        if (micBtn) {
            micBtn.classList.add('bg-danger', 'text-white');
        }

        startRecordingTimer();
        mediaRecorder.start();
    } catch (err) {
        stopRecordingTimer();
        alert("Microphone access denied or unavailable.");
    }
}

function stopVoiceRecord() {
    const micBtn = document.getElementById('micBtn');
    if (micBtn) {
        micBtn.classList.remove('bg-danger', 'text-white');
    }

    if (mediaRecorder && mediaRecorder.state !== "inactive") {
        mediaRecorder.stop();
    } else {
        stopRecordingTimer();
    }
}

async function sendVoiceNote(file) {
    if (!activeConversationId) return;

    const formData = new FormData();
    formData.append('conversationId', activeConversationId);
    formData.append('attachment', file);
    formData.append('content', 'Voice Message');
    formData.append('type', 'VoiceNote');

    try {
        const response = await fetch('/Chat/SendMessage', {
            method: 'POST',
            body: formData
        });
        const msg = await response.json();
        appendMessage(msg);
        scrollToBottom();

        connection.invoke("NotifyNewMessage", targetUserId, activeConversationId, msg.id, msg.content, msg.type, msg.attachmentUrl);
    } catch(e) {
        console.error("Failed to send voice note", e);
    }
}

