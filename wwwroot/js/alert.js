(() => {
    const styles = {
        success: { color: 'bg-green-500', icon: '✓', label: 'Éxito' },
        error: { color: 'bg-red-500', icon: '×', label: 'Error' },
        info: { color: 'bg-blue-500', icon: 'i', label: 'Información' },
        warning: { color: 'bg-amber-500', icon: '!', label: 'Advertencia' }
    };

    function container() {
        let element = document.getElementById('toast-container');
        if (!element) {
            element = document.createElement('div');
            element.id = 'toast-container';
            element.className = 'pointer-events-none fixed right-4 top-4 z-[100] flex w-[calc(100%-2rem)] max-w-sm flex-col gap-3';
            element.setAttribute('aria-live', 'polite');
            element.setAttribute('aria-relevant', 'additions');
            document.body.appendChild(element);
        }
        return element;
    }

    function show(message, type = 'info', duration = 5000) {
        const style = styles[type] || styles.info;
        const milliseconds = Number.isFinite(duration) ? Math.max(0, duration) : 5000;
        const toast = document.createElement('div');
        toast.className = 'pointer-events-auto relative overflow-hidden rounded-xl border border-slate-100 bg-white shadow-lg';
        toast.setAttribute('role', type === 'error' ? 'alert' : 'status');

        const content = document.createElement('div');
        content.className = 'flex items-start gap-3 px-4 py-4';
        const icon = document.createElement('span');
        icon.className = `${style.color} grid h-6 w-6 shrink-0 place-items-center rounded-full text-sm font-bold text-white`;
        icon.setAttribute('aria-hidden', 'true');
        icon.textContent = style.icon;
        const text = document.createElement('span');
        text.className = 'min-w-0 flex-1 break-words pt-0.5 text-sm text-slate-700';
        text.textContent = message;
        const close = document.createElement('button');
        close.type = 'button';
        close.className = 'rounded text-xl leading-none text-slate-400 hover:text-slate-700 focus-visible:outline-2 focus-visible:outline-indigo-600';
        close.setAttribute('aria-label', `Cerrar notificación de ${style.label.toLowerCase()}`);
        close.textContent = '×';
        let timer;
        close.addEventListener('click', () => { clearTimeout(timer); toast.remove(); });
        content.append(icon, text, close);
        toast.appendChild(content);
        if (milliseconds > 0) {
            const track = document.createElement('div');
            track.className = 'h-1 bg-slate-100';
            const progress = document.createElement('div');
            progress.className = `${style.color} h-full origin-left`;
            progress.style.animation = `toast-progress ${milliseconds}ms linear forwards`;
            track.appendChild(progress);
            toast.appendChild(track);
            timer = setTimeout(() => toast.remove(), milliseconds);
        }
        container().appendChild(toast);
        return toast;
    }

    window.alertas = {
        mostrar: show,
        success: (message, duration) => show(message, 'success', duration),
        error: (message, duration) => show(message, 'error', duration),
        info: (message, duration) => show(message, 'info', duration),
        warning: (message, duration) => show(message, 'warning', duration)
    };

    document.querySelectorAll('[data-toast-message]').forEach(element => {
        show(element.dataset.toastMessage, element.dataset.toastType || 'info');
        element.remove();
    });
})();
