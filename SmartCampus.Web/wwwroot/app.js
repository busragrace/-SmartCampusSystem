document.addEventListener('DOMContentLoaded', () => {
    // Arayüz Elemanları (DOM)
    const tabBtns = document.querySelectorAll('.tab-btn');
    const tabContents = document.querySelectorAll('.tab-content');
    const userForm = document.getElementById('userForm');
    const announceForm = document.getElementById('announceForm');
    const userList = document.getElementById('userList');
    const announceFeed = document.getElementById('announceFeed');
    const logConsole = document.getElementById('logConsole');
    const clearLogsBtn = document.getElementById('clearLogsBtn');

    // Uygulama Durumu (State)
    let users = [];
    let announcements = [];
    let logs = [];

    // Sekmeler Arası Geçiş (Tab Navigation)
    tabBtns.forEach(btn => {
        btn.addEventListener('click', () => {
            const targetTab = btn.getAttribute('data-tab');
            
            tabBtns.forEach(b => b.classList.remove('active'));
            tabContents.forEach(c => c.classList.remove('active'));

            btn.classList.add('active');
            document.getElementById(targetTab).classList.add('active');
        });
    });

    // API İstek Fonksiyonları
    async function fetchUsers() {
        try {
            const response = await fetch('/api/users');
            if (response.ok) {
                users = await response.json();
                renderUsers();
            }
        } catch (error) {
            console.error('Kullanıcılar yüklenirken hata oluştu:', error);
        }
    }

    async function fetchAnnouncements() {
        try {
            const response = await fetch('/api/announcements');
            if (response.ok) {
                announcements = await response.json();
                renderAnnouncements();
            }
        } catch (error) {
            console.error('Duyurular yüklenirken hata oluştu:', error);
        }
    }

    async function fetchLogs() {
        try {
            const response = await fetch('/api/logs');
            if (response.ok) {
                const newLogs = await response.json();
                if (newLogs.length !== logs.length) {
                    logs = newLogs;
                    renderLogs();
                }
            }
        } catch (error) {
            console.error('Loglar yüklenirken hata oluştu:', error);
        }
    }

    // Arayüz Çizim Fonksiyonları (Render Functions)
    function renderUsers() {
        userList.innerHTML = '';
        if (users.length === 0) {
            userList.innerHTML = '<div class="text-secondary" style="font-size: 0.9rem; text-align: center; padding: 1rem;">Henüz kayıtlı abone yok.</div>';
            return;
        }

        users.forEach(user => {
            const userItem = document.createElement('div');
            userItem.className = 'user-item';
            
            const badgesHtml = user.preferredChannels.map(ch => `<span class="badge-channel">${ch}</span>`).join('');
            const roleBadge = user.role.toLowerCase() === 'student' ? 'badge-student' : 'badge-teacher';
            const roleText = user.role.toLowerCase() === 'student' ? 'Öğrenci' : 'Öğretmen';

            userItem.innerHTML = `
                <div class="user-info">
                    <div class="user-name">${user.name} <span class="badge ${roleBadge}">${roleText}</span></div>
                    <div class="user-details">
                        <span>E-posta: ${user.email || '-'}</span>
                        <span>Tel: ${user.phoneNumber || '-'}</span>
                    </div>
                </div>
                <div class="channel-badges">
                    ${badgesHtml}
                </div>
            `;
            userList.appendChild(userItem);
        });
    }

    function renderAnnouncements() {
        announceFeed.innerHTML = '';
        if (announcements.length === 0) {
            announceFeed.innerHTML = '<div class="text-secondary" style="font-size: 0.9rem; text-align: center; padding: 1rem;">Henüz yayınlanmış duyuru yok.</div>';
            return;
        }

        // En yeni duyuruları üstte gösterecek şekilde listeliyoruz
        [...announcements].reverse().forEach(ann => {
            const card = document.createElement('div');
            card.className = `announcement-card type-${ann.type.toLowerCase()}`;
            
            const typeText = {
                'exam': 'Sınav Duyurusu',
                'foodmenu': 'Yemekhane Menüsü',
                'event': 'Seminer/Etkinlik',
                'library': 'Kütüphane Güncellemesi'
            }[ann.type.toLowerCase()] || ann.type;

            const dateStr = new Date(ann.createdAt).toLocaleString('tr-TR');

            card.innerHTML = `
                <div class="announcement-header">
                    <div class="announcement-title">${ann.title}</div>
                    <span class="badge" style="background: rgba(255,255,255,0.05); color: var(--text-secondary); border: 1px solid var(--border-color);">${typeText}</span>
                </div>
                <div class="announcement-body">${ann.content}</div>
                <div class="announcement-meta">
                    <span>Yayınlanma: ${dateStr}</span>
                </div>
            `;
            announceFeed.appendChild(card);
        });
    }

    function renderLogs() {
        // Kullanıcı log penceresinin altındaysa, yeni log geldiğinde otomatik aşağı kaydır
        const wasAtBottom = logConsole.scrollHeight - logConsole.clientHeight <= logConsole.scrollTop + 30;
        
        logConsole.innerHTML = '';
        logs.forEach(log => {
            const entry = document.createElement('div');
            entry.className = 'log-entry';
            
            // Log satırını renklendir
            if (log.includes('[PUBLISHER]')) {
                entry.style.color = '#a78bfa'; // Mor
            } else if (log.includes('[CAMPUS MANAGER]')) {
                entry.style.color = '#38bdf8'; // Açık Mavi
            } else if (log.includes('OBSERVER')) {
                entry.style.color = '#f472b6'; // Pembe
            } else if (log.includes('Bildirim Gönderildi')) {
                entry.style.color = '#4ade80'; // Yeşil
            } else if (log.includes('Hata') || log.includes('Hata:')) {
                entry.style.color = '#f87171'; // Kırmızı
            }

            entry.textContent = log;
            logConsole.appendChild(entry);
        });

        if (wasAtBottom || logConsole.scrollTop === 0) {
            logConsole.scrollTop = logConsole.scrollHeight;
        }
    }

    // Toast Mesajı Gösterimi
    function showToast(message, type = 'success') {
        // Varsa eskiyi temizle
        const oldToast = document.querySelector('.toast');
        if (oldToast) oldToast.remove();

        const toast = document.createElement('div');
        toast.className = 'toast';
        if (type === 'danger') {
            toast.style.background = 'var(--danger)';
            toast.style.boxShadow = '0 5px 15px rgba(239, 68, 68, 0.3)';
        }
        toast.textContent = message;
        document.body.appendChild(toast);
        setTimeout(() => {
            toast.remove();
        }, 3000);
    }

    // Form Gönderimleri
    userForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        const name = document.getElementById('userName').value.trim();
        const role = document.getElementById('userRole').value;
        const email = document.getElementById('userEmail').value.trim();
        const phone = document.getElementById('userPhone').value.trim();
        
        // Seçilen bildirim kanallarını al
        const channels = [];
        if (document.getElementById('chanEmail').checked) channels.push('Email');
        if (document.getElementById('chanSMS').checked) channels.push('SMS');
        if (document.getElementById('chanPush').checked) channels.push('Push');

        if (channels.length === 0) {
            showToast('Lütfen en az bir bildirim kanalı seçin.', 'danger');
            return;
        }

        try {
            const response = await fetch('/api/users', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ name, role, email, phoneNumber: phone, preferredChannels: channels })
            });

            if (response.ok) {
                showToast('Kullanıcı kaydedildi ve yayıncıya Observer olarak abone yapıldı!');
                userForm.reset();
                fetchUsers();
                fetchLogs();
            } else {
                const errText = await response.text();
                showToast(`Hata: ${errText}`, 'danger');
            }
        } catch (error) {
            console.error('Kullanıcı eklenirken hata:', error);
            showToast('Bağlantı hatası oluştu.', 'danger');
        }
    });

    announceForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        const type = document.getElementById('announceType').value;
        const title = document.getElementById('announceTitle').value.trim();
        const content = document.getElementById('announceContent').value.trim();

        try {
            const response = await fetch('/api/publish', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ type, title, content })
            });

            if (response.ok) {
                showToast('Duyuru oluşturuldu! Factory, Observer ve Singleton yapıları tetiklendi.');
                announceForm.reset();
                fetchAnnouncements();
                fetchLogs();
            } else {
                const errText = await response.text();
                showToast(`Hata: ${errText}`, 'danger');
            }
        } catch (error) {
            console.error('Duyuru yayınlanırken hata:', error);
            showToast('Bağlantı hatası oluştu.', 'danger');
        }
    });

    clearLogsBtn.addEventListener('click', async () => {
        try {
            const response = await fetch('/api/logs/clear', { method: 'POST' });
            if (response.ok) {
                logs = [];
                renderLogs();
                showToast('Sistem logları temizlendi.');
            }
        } catch (error) {
            console.error('Loglar temizlenirken hata:', error);
        }
    });

    // Sayfa Açılış Yüklemeleri
    fetchUsers();
    fetchAnnouncements();
    fetchLogs();

    // Canlı akış için her 1.5 saniyede bir logları ve listeleri güncelle
    setInterval(() => {
        fetchLogs();
        fetchUsers();
        fetchAnnouncements();
    }, 1500);
});
