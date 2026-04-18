let localStream;
let remoteStream;
let peerConnection;
let activeCallTargetId = null;

let activeCallId = null;
let activeCallIsVideo = false;
let activeCallRole = null;
let callAnswered = false;
let callStartedAtMs = null;
let outgoingCallTimeoutId = null;
let incomingCallTimeoutId = null;
let missedCallLogged = false;
let endedCallLogged = false;

let ringAudioCtx = null;
let ringIntervalId = null;
let ringBurstTimeoutId = null;

function stopRingtone() {
    if (ringIntervalId) {
        clearInterval(ringIntervalId);
        ringIntervalId = null;
    }

    if (ringBurstTimeoutId) {
        clearTimeout(ringBurstTimeoutId);
        ringBurstTimeoutId = null;
    }

    if (ringAudioCtx) {
        try {
            ringAudioCtx.close();
        } catch { }
        ringAudioCtx = null;
    }
}

async function startRingtone(mode) {
    stopRingtone();

    const AudioCtx = window.AudioContext || window.webkitAudioContext;
    if (!AudioCtx) return;

    try {
        ringAudioCtx = new AudioCtx();
        if (ringAudioCtx.state === 'suspended') {
            await ringAudioCtx.resume();
        }
    } catch {
        ringAudioCtx = null;
        return;
    }

    const freqA = mode === 'incoming' ? 440 : 425;
    const freqB = mode === 'incoming' ? 480 : 450;

    const playBurst = () => {
        if (!ringAudioCtx) return;

        const t0 = ringAudioCtx.currentTime;
        const gain = ringAudioCtx.createGain();
        gain.gain.setValueAtTime(0.0001, t0);
        gain.connect(ringAudioCtx.destination);

        const makeTone = (freq, startOffsetSec) => {
            const osc = ringAudioCtx.createOscillator();
            osc.type = 'sine';
            osc.frequency.setValueAtTime(freq, t0 + startOffsetSec);
            osc.connect(gain);
            osc.start(t0 + startOffsetSec);
            osc.stop(t0 + startOffsetSec + 0.45);
        };

        makeTone(freqA, 0.0);
        makeTone(freqB, 0.55);

        gain.gain.exponentialRampToValueAtTime(0.15, t0 + 0.02);
        gain.gain.exponentialRampToValueAtTime(0.0001, t0 + 1.1);

        ringBurstTimeoutId = setTimeout(() => {
            try { gain.disconnect(); } catch { }
        }, 1400);
    };

    playBurst();
    ringIntervalId = setInterval(playBurst, 3500);
}

const servers = {
    iceServers: [
        { urls: 'stun:stun.l.google.com:19302' },
        { urls: 'stun:stun1.l.google.com:19302' }
    ]
};

function generateCallId() {
    if (window.crypto && typeof window.crypto.randomUUID === 'function') {
        return window.crypto.randomUUID();
    }
    return `call_${Date.now()}_${Math.random().toString(16).slice(2)}`;
}

function getCallKind(isVideo) {
    return isVideo ? 'video' : 'voice';
}

async function ensureSignalRConnected() {
    try {
        if (typeof connectionStartPromise !== 'undefined') {
            await connectionStartPromise;
        }
    } catch {
    }
}

async function sendCallLog(eventName, kind, durationSeconds) {
    if (!activeConversationId || !activeCallTargetId) return;

    const payload = {
        event: eventName,
        kind: kind,
        durationSeconds: typeof durationSeconds === 'number' ? durationSeconds : null
    };

    const formData = new FormData();
    formData.append('conversationId', activeConversationId);
    formData.append('content', JSON.stringify(payload));
    formData.append('type', 'CallLog');

    try {
        const response = await fetch('/Chat/SendMessage', {
            method: 'POST',
            body: formData
        });

        if (!response.ok) return;

        const msg = await response.json();

        if (typeof appendMessage === 'function') {
            appendMessage(msg);
        }
        if (typeof scrollToBottom === 'function') {
            scrollToBottom();
        }

        if (typeof connection !== 'undefined') {
            await ensureSignalRConnected();
            connection.invoke('NotifyNewMessage', activeCallTargetId, activeConversationId, msg.id, msg.content, msg.type, msg.attachmentUrl);
        }
    } catch (e) {
        console.error('Failed to send call log', e);
    }
}

async function logMissedCallIfNeeded() {
    if (missedCallLogged) return;
    missedCallLogged = true;
    await sendCallLog('missed', getCallKind(activeCallIsVideo), null);
}

async function logEndedCallIfNeeded() {
    if (endedCallLogged || !callAnswered || !callStartedAtMs) return;
    endedCallLogged = true;

    const durationSeconds = Math.max(0, Math.floor((Date.now() - callStartedAtMs) / 1000));
    await sendCallLog('ended', getCallKind(activeCallIsVideo), durationSeconds);
}

function clearCallTimers() {
    if (outgoingCallTimeoutId) {
        clearTimeout(outgoingCallTimeoutId);
        outgoingCallTimeoutId = null;
    }
    if (incomingCallTimeoutId) {
        clearTimeout(incomingCallTimeoutId);
        incomingCallTimeoutId = null;
    }
}

async function startWebRTC() {
    peerConnection = new RTCPeerConnection(servers);

    localStream.getTracks().forEach(track => {
        peerConnection.addTrack(track, localStream);
    });

    peerConnection.ontrack = (event) => {
        const remoteVideo = document.getElementById('remoteVideo');
        if (!remoteStream) {
            remoteStream = new MediaStream();
            remoteVideo.srcObject = remoteStream;
        }
        remoteStream.addTrack(event.track);
    };

    peerConnection.onicecandidate = (event) => {
        if (event.candidate && activeCallTargetId && activeCallId) {
            connection.invoke('SendIceCandidate', activeCallTargetId, JSON.stringify(event.candidate), activeCallId)
                .catch(err => console.error(err));
        }
    };
}

async function makeCall(targetUserId, isVideo = true) {
    if (!targetUserId) return;

    if (!activeConversationId) {
        alert('Open the chat first to start a call.');
        return;
    }

    clearCallTimers();

    activeCallId = generateCallId();
    activeCallRole = 'caller';
    activeCallIsVideo = !!isVideo;
    activeCallTargetId = targetUserId;
    callAnswered = false;
    callStartedAtMs = null;
    missedCallLogged = false;
    endedCallLogged = false;

    try {
        await ensureSignalRConnected();

        startRingtone('outgoing').catch(() => { });

        localStream = await navigator.mediaDevices.getUserMedia({ video: activeCallIsVideo, audio: true });
        document.getElementById('localVideo').srcObject = localStream;
        document.getElementById('video-overlay').style.display = 'flex';

        await startWebRTC();

        const offer = await peerConnection.createOffer();
        await peerConnection.setLocalDescription(offer);

        const myName = typeof currentUserName !== 'undefined' ? currentUserName : 'Someone';

        connection.invoke('CallUser', activeCallTargetId, myName, JSON.stringify(offer), activeCallIsVideo, activeCallId);

        outgoingCallTimeoutId = setTimeout(async () => {
            if (activeCallRole === 'caller' && !callAnswered && activeCallTargetId && activeCallId) {
                await logMissedCallIfNeeded();
                connection.invoke('EndCall', activeCallTargetId, activeCallId).catch(() => { });
                resetCallUI();
            }
        }, 30000);
    } catch (err) {
        alert('Failed to access camera/mic: ' + err.message);
        resetCallUI();
    }
}

let incomingOffer = null;
let incomingCallerId = null;
let incomingIsVideo = false;
let incomingCallId = null;

connection.on('IncomingCall', (callerId, callerName, offerStr, isVideo, callId) => {
    if (activeCallId) {
        connection.invoke('DeclineCall', callerId, callId).catch(() => { });
        return;
    }

    incomingOffer = JSON.parse(offerStr);
    incomingCallerId = callerId;
    incomingIsVideo = !!isVideo;
    incomingCallId = callId;

    document.getElementById('callerName').innerText = `${callerName} is calling... (${incomingIsVideo ? 'Video' : 'Voice'})`;
    document.getElementById('incomingCallModal').style.display = 'flex';

    startRingtone('incoming').catch(() => { });

    clearCallTimers();
    incomingCallTimeoutId = setTimeout(() => {
        dismissIncomingCall();
    }, 30000);
});

function dismissIncomingCall() {
    document.getElementById('incomingCallModal').style.display = 'none';
    clearCallTimers();
    stopRingtone();

    incomingCallerId = null;
    incomingOffer = null;
    incomingIsVideo = false;
    incomingCallId = null;
}

async function acceptCall() {
    document.getElementById('incomingCallModal').style.display = 'none';
    clearCallTimers();
    stopRingtone();

    activeCallRole = 'callee';
    activeCallIsVideo = !!incomingIsVideo;
    activeCallTargetId = incomingCallerId;
    activeCallId = incomingCallId;
    callAnswered = true;
    callStartedAtMs = Date.now();
    missedCallLogged = false;
    endedCallLogged = false;

    try {
        await ensureSignalRConnected();

        localStream = await navigator.mediaDevices.getUserMedia({ video: activeCallIsVideo, audio: true });
        document.getElementById('localVideo').srcObject = localStream;
        document.getElementById('video-overlay').style.display = 'flex';

        await startWebRTC();

        await peerConnection.setRemoteDescription(new RTCSessionDescription(incomingOffer));
        const answer = await peerConnection.createAnswer();
        await peerConnection.setLocalDescription(answer);

        connection.invoke('AnswerCall', activeCallTargetId, JSON.stringify(answer), activeCallId);

        incomingCallerId = null;
        incomingOffer = null;
        incomingIsVideo = false;
        incomingCallId = null;
    } catch (err) {
        alert('Could not access devices: ' + err.message);
        resetCallUI();
    }
}

function rejectCall() {
    document.getElementById('incomingCallModal').style.display = 'none';
    clearCallTimers();
    stopRingtone();

    if (incomingCallerId && incomingCallId) {
        connection.invoke('DeclineCall', incomingCallerId, incomingCallId).catch(() => { });
    }

    incomingCallerId = null;
    incomingOffer = null;
    incomingIsVideo = false;
    incomingCallId = null;
}

connection.on('CallAnswered', async (targetId, answerStr, callId) => {
    if (activeCallRole === 'caller' && activeCallTargetId === targetId && activeCallId === callId) {
        clearCallTimers();
        stopRingtone();

        const answer = JSON.parse(answerStr);
        await peerConnection.setRemoteDescription(new RTCSessionDescription(answer));

        callAnswered = true;
        callStartedAtMs = Date.now();
    }
});

connection.on('ReceiveIceCandidate', async (targetId, candidateStr, callId) => {
    if (activeCallTargetId === targetId && activeCallId === callId && peerConnection) {
        try {
            const candidate = JSON.parse(candidateStr);
            await peerConnection.addIceCandidate(new RTCIceCandidate(candidate));
        } catch (e) {
            console.error('Error adding received ice candidate', e);
        }
    }
});

connection.on('CallDeclined', async (_fromUserId, callId) => {
    if (activeCallRole === 'caller' && activeCallId === callId && !callAnswered) {
        clearCallTimers();
        stopRingtone();
        await logMissedCallIfNeeded();
        resetCallUI();
    }
});

connection.on('CallEnded', async (_fromUserId, callId) => {
    if (incomingCallId === callId) {
        dismissIncomingCall();
        return;
    }

    if (activeCallId !== callId) {
        return;
    }

    clearCallTimers();
    stopRingtone();

    if (activeCallRole === 'caller') {
        await logEndedCallIfNeeded();
    }

    resetCallUI();
});

function endCall() {
    stopRingtone();

    if (activeCallTargetId && activeCallId) {
        connection.invoke('EndCall', activeCallTargetId, activeCallId).catch(() => { });
    }

    if (activeCallRole === 'caller') {
        logEndedCallIfNeeded().catch(() => { });
    }

    resetCallUI();
}

function resetCallUI() {
    clearCallTimers();
    stopRingtone();

    if (peerConnection) {
        peerConnection.close();
        peerConnection = null;
    }

    if (localStream) {
        localStream.getTracks().forEach(t => t.stop());
        localStream = null;
    }

    remoteStream = null;
    document.getElementById('video-overlay').style.display = 'none';

    activeCallTargetId = null;
    activeCallId = null;
    activeCallIsVideo = false;
    activeCallRole = null;
    callAnswered = false;
    callStartedAtMs = null;
    missedCallLogged = false;
    endedCallLogged = false;

    incomingCallerId = null;
    incomingOffer = null;
    incomingIsVideo = false;
    incomingCallId = null;
}
