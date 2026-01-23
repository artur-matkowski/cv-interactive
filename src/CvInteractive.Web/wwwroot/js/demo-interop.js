let dotNetHelper = null;

window.initDemoInterop = function(helper) {
    dotNetHelper = helper;

    window.addEventListener('message', function(event) {
        if (event.data.type === 'demoClick') {
            dotNetHelper.invokeMethodAsync('OnDemoClick', event.data.x, event.data.y, event.data.elementInfo);
        } else if (event.data.type === 'demoNavigation') {
            dotNetHelper.invokeMethodAsync('OnDemoNavigation', event.data.url);
        }
    });
};

window.navigateDemo = function(path) {
    const iframe = document.querySelector('iframe[title="Demo"]');
    if (iframe && iframe.contentWindow) {
        iframe.contentWindow.postMessage({ type: 'navigate', path: path }, '*');
    }
};

window.getDemoState = function() {
    const iframe = document.querySelector('iframe[title="Demo"]');
    if (iframe && iframe.contentWindow) {
        try {
            return {
                url: iframe.contentWindow.location.href,
                scrollX: iframe.contentWindow.scrollX,
                scrollY: iframe.contentWindow.scrollY
            };
        } catch (e) {
            return { url: '', scrollX: 0, scrollY: 0 };
        }
    }
    return { url: '', scrollX: 0, scrollY: 0 };
};

window.scrollToBottom = function(element) {
    if (element) {
        element.scrollTop = element.scrollHeight;
    }
};

window.injectDemoScript = function() {
    const iframe = document.querySelector('iframe[title="Demo"]');
    if (iframe && iframe.contentWindow) {
        const script = iframe.contentDocument.createElement('script');
        script.textContent = `
            document.addEventListener('click', function(e) {
                parent.postMessage({
                    type: 'demoClick',
                    x: e.clientX,
                    y: e.clientY,
                    elementInfo: e.target.tagName + (e.target.id ? '#' + e.target.id : '') + (e.target.className ? '.' + e.target.className.split(' ').join('.') : '')
                }, '*');
            });

            window.addEventListener('message', function(e) {
                if (e.data.type === 'navigate') {
                    window.location.href = e.data.path;
                }
            });

            let lastUrl = location.href;
            new MutationObserver(function() {
                if (location.href !== lastUrl) {
                    lastUrl = location.href;
                    parent.postMessage({ type: 'demoNavigation', url: lastUrl }, '*');
                }
            }).observe(document, { subtree: true, childList: true });
        `;
        iframe.contentDocument.head.appendChild(script);
    }
};
