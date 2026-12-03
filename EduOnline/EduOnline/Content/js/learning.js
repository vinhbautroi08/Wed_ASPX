/* File: Content/js/learning.js - trình phát video và lưu tiến độ học tập
   Cấu hình do server ghi vào window.EDU_LEARN (xem Student/Learning.aspx.cs). */
(function () {
    var cfg = window.EDU_LEARN;
    if (!cfg) return;

    var statusEl = document.getElementById('saveStatus');
    var SAVE_INTERVAL_MS = 10000;

    function setStatus(text) {
        if (statusEl) statusEl.textContent = text;
    }

    // Gửi yêu cầu lưu tiến độ tới Student/ProgressHandler.ashx (kèm token chống CSRF)
    function send(action, position) {
        var body = 'action=' + encodeURIComponent(action) +
                   '&lessonId=' + encodeURIComponent(cfg.lessonId) +
                   '&position=' + encodeURIComponent(Math.floor(position));
        return fetch(cfg.handler, {
            method: 'POST',
            credentials: 'same-origin',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'X-Edu-Token': cfg.token
            },
            body: body
        }).then(function (r) { return r.json(); }).catch(function () { return null; });
    }

    function savePosition(pos) {
        if (!(pos >= 0)) return;
        send('position', pos).then(function (res) {
            setStatus(res && res.ok ? 'Đã lưu vị trí xem' : 'Chưa lưu được tiến độ');
        });
    }

    // Cập nhật giao diện sau khi bài học được đánh dấu hoàn thành
    function onCompleted() {
        send('complete', 0).then(function (res) {
            if (!res || !res.ok) { setStatus('Chưa lưu được tiến độ'); return; }
            var bar = document.getElementById('progressBar');
            if (bar) { bar.style.width = res.percent + '%'; bar.textContent = res.percent + '%'; }
            var check = document.getElementById('lesson-check-' + cfg.lessonId);
            if (check) check.textContent = '✔';
            setStatus('Đã hoàn thành bài học');
            var doneBtn = document.getElementById('btnDoneClient');
            if (doneBtn) doneBtn.style.display = 'none';
        });
    }

    // ---------- YouTube (IFrame Player API) ----------
    if (cfg.kind === 'youtube') {
        var player = null;
        window.onYouTubeIframeAPIReady = function () {
            player = new YT.Player('player', {
                videoId: cfg.videoId,
                playerVars: { start: cfg.start || 0, rel: 0, modestbranding: 1 },
                events: {
                    onStateChange: function (e) {
                        if (e.data === YT.PlayerState.ENDED) onCompleted();
                        if (e.data === YT.PlayerState.PAUSED) savePosition(player.getCurrentTime());
                    }
                }
            });
        };
        var tag = document.createElement('script');
        tag.src = 'https://www.youtube.com/iframe_api';
        document.head.appendChild(tag);

        setInterval(function () {
            if (player && player.getPlayerState && player.getPlayerState() === 1) {
                savePosition(player.getCurrentTime());
            }
        }, SAVE_INTERVAL_MS);
    }

    // ---------- Tệp video (.mp4 / .webm / .ogg) ----------
    else if (cfg.kind === 'file') {
        var video = document.getElementById('html5video');
        if (video) {
            video.addEventListener('loadedmetadata', function () {
                if (cfg.start > 0 && cfg.start < video.duration - 3) video.currentTime = cfg.start;
            });
            video.addEventListener('pause', function () { savePosition(video.currentTime); });
            video.addEventListener('ended', onCompleted);
            setInterval(function () {
                if (!video.paused && !video.ended) savePosition(video.currentTime);
            }, SAVE_INTERVAL_MS);
        }
    }
    // Vimeo: chỉ nhúng, học viên bấm "Đánh dấu hoàn thành" thủ công.
})();
