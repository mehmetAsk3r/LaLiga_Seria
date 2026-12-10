(function () {
    'use strict';

    const alertBox = document.querySelector('[data-detail-alert]');
    const forms = document.querySelectorAll('[data-event-form]');

    function showMessage(message, type) {
        if (!alertBox) return;
        alertBox.textContent = message;
        alertBox.className = `admin-detail-alert is-visible admin-detail-alert--${type}`;
        alertBox.hidden = false;
    }

    async function sendForm(form) {
        const button = form.querySelector('button[type="submit"]');
        if (button) button.disabled = true;
        let succeeded = false;

        try {
            const response = await fetch(form.action, {
                method: 'POST',
                body: new FormData(form)
            });
            const data = await response.json().catch(() => ({}));

            if (!response.ok || !data.ok) {
                showMessage(data.message || 'İşlem gerçekleştirilemedi.', 'error');
                return;
            }

            showMessage('İşlem başarıyla tamamlandı.', 'success');
            succeeded = true;
            window.setTimeout(() => window.location.reload(), 500);
        } catch {
            showMessage('API’ye ulaşılamıyor.', 'error');
        } finally {
            if (button && !succeeded) button.disabled = false;
        }
    }

    forms.forEach((form) => {
        form.addEventListener('submit', (event) => {
            event.preventDefault();
            sendForm(form);
        });
    });

    document.querySelectorAll('[data-delete-url]').forEach((button) => {
        button.addEventListener('click', async () => {
            const label = button.dataset.deleteLabel || 'kaydı';
            if (!window.confirm(`${label} silinsin mi? Bu işlem geri alınamaz.`)) return;

            button.disabled = true;
            let succeeded = false;
            const token = button.closest('[data-tab-panel]')?.querySelector('input[name="__RequestVerificationToken"]')?.value;
            const formData = new FormData();
            if (token) formData.append('__RequestVerificationToken', token);

            try {
                const response = await fetch(button.dataset.deleteUrl, {
                    method: 'POST',
                    body: formData
                });
                const data = await response.json().catch(() => ({}));

                if (!response.ok || !data.ok) {
                    showMessage(data.message || 'Kayıt silinemedi.', 'error');
                    return;
                }

                succeeded = true;
                showMessage('Kayıt silindi.', 'success');
                window.setTimeout(() => window.location.reload(), 500);
            } catch {
                showMessage('API’ye ulaşılamıyor.', 'error');
            } finally {
                if (!succeeded) button.disabled = false;
            }
        });
    });

    const tabs = [...document.querySelectorAll('[data-tab]')];

    function activateTab(target) {
        tabs.forEach((item) => item.classList.toggle('is-active', item.dataset.tab === target));
        document.querySelectorAll('[data-tab-panel]').forEach((panel) => {
            panel.hidden = panel.dataset.tabPanel !== target;
            panel.classList.toggle('is-active', panel.dataset.tabPanel === target);
        });
    }

    // Seçili sekme adreste (#cards gibi) tutulur; sayfa yenilenince korunur
    tabs.forEach((tab) => {
        tab.addEventListener('click', () => {
            activateTab(tab.dataset.tab);
            window.history.replaceState(null, '', `#${tab.dataset.tab}`);
        });
    });

    const saved = window.location.hash.slice(1);
    if (tabs.some((tab) => tab.dataset.tab === saved)) activateTab(saved);
})();
