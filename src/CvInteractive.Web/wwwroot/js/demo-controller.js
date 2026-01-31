/**
 * DemoController - Parent page controller for demo iframe interaction
 *
 * This module handles:
 * - Injecting DemoBridge.js into the demo iframe
 * - Sending commands to the demo
 * - Receiving events from the demo
 * - Coordinating with Blazor via interop
 */

window.DemoController = (function() {
    'use strict';

    let iframe = null;
    let iframeOrigin = null;
    let bridgeReady = false;
    let pendingCommands = [];
    let dotNetRef = null;

    // Event callbacks
    const callbacks = {
        onBridgeReady: null,
        onUserClick: null,
        onNavigation: null,
        onCommandResult: null,
        onStateReport: null
    };

    /**
     * Initialize the controller with an iframe element
     */
    function initialize(iframeElement, blazorRef) {
        iframe = iframeElement;
        dotNetRef = blazorRef;
        iframeOrigin = window.location.origin;

        // Listen for messages from iframe
        window.addEventListener('message', handleMessage);

        // Inject bridge when iframe loads
        iframe.addEventListener('load', injectBridge);

        console.log('[DemoController] Initialized');
    }

    /**
     * Inject DemoBridge.js into the iframe
     */
    function injectBridge() {
        if (!iframe || !iframe.contentWindow) {
            console.error('[DemoController] No iframe or content window');
            return;
        }

        bridgeReady = false;

        try {
            // Try to inject the bridge script
            const doc = iframe.contentDocument || iframe.contentWindow.document;

            // Check if already injected
            if (doc.querySelector('script[data-demo-bridge]')) {
                console.log('[DemoController] Bridge already injected');
                return;
            }

            const script = doc.createElement('script');
            script.src = '/js/demo-bridge.js';
            script.setAttribute('data-demo-bridge', 'true');
            doc.head.appendChild(script);

            console.log('[DemoController] Bridge script injected');
        } catch (e) {
            // Cross-origin restriction - try postMessage approach
            console.warn('[DemoController] Cannot inject directly, using postMessage');
            // The demo would need to include the bridge itself
        }
    }

    /**
     * Handle messages from the iframe
     */
    function handleMessage(event) {
        // Verify origin if needed
        if (iframe && event.source !== iframe.contentWindow) return;

        const { type, ...data } = event.data;

        switch (type) {
            case 'BRIDGE_READY':
                bridgeReady = true;
                console.log('[DemoController] Bridge ready');
                callbacks.onBridgeReady?.(data);
                notifyBlazor('OnBridgeReady', data);
                // Process any pending commands
                processPendingCommands();
                break;

            case 'USER_CLICK':
                console.log('[DemoController] User clicked:', data.selector);
                callbacks.onUserClick?.(data);
                notifyBlazor('OnUserClick', data);
                break;

            case 'NAVIGATION':
                console.log('[DemoController] Navigation:', data.url);
                callbacks.onNavigation?.(data);
                notifyBlazor('OnDemoNavigation', data);
                break;

            case 'COMMAND_RESULT':
                console.log('[DemoController] Command result:', data);
                callbacks.onCommandResult?.(data);
                notifyBlazor('OnCommandResult', data);
                break;

            case 'STATE_REPORT':
                callbacks.onStateReport?.(data);
                notifyBlazor('OnStateReport', data);
                break;
        }
    }

    /**
     * Notify Blazor component of an event
     */
    function notifyBlazor(methodName, data) {
        if (dotNetRef) {
            try {
                dotNetRef.invokeMethodAsync(methodName, data);
            } catch (e) {
                console.error('[DemoController] Failed to notify Blazor:', e);
            }
        }
    }

    /**
     * Send a command to the demo iframe
     */
    function sendCommand(command) {
        if (!bridgeReady) {
            pendingCommands.push(command);
            return false;
        }

        if (!iframe || !iframe.contentWindow) {
            console.error('[DemoController] No iframe to send command to');
            return false;
        }

        iframe.contentWindow.postMessage(command, iframeOrigin);
        return true;
    }

    /**
     * Process commands that were queued before bridge was ready
     */
    function processPendingCommands() {
        while (pendingCommands.length > 0) {
            const command = pendingCommands.shift();
            sendCommand(command);
        }
    }

    /**
     * Click an element in the demo
     */
    function click(selector) {
        return sendCommand({ type: 'CLICK', selector });
    }

    /**
     * Navigate to a URL in the demo
     */
    function navigate(url) {
        return sendCommand({ type: 'NAVIGATE', url });
    }

    /**
     * Scroll an element into view
     */
    function scroll(selector) {
        return sendCommand({ type: 'SCROLL', selector });
    }

    /**
     * Highlight an element
     */
    function highlight(selector, duration = 2000) {
        return sendCommand({ type: 'HIGHLIGHT', selector, duration });
    }

    /**
     * Show indicator at element
     */
    function showIndicator(selector) {
        return sendCommand({ type: 'SHOW_INDICATOR', selector });
    }

    /**
     * Hide the current indicator
     */
    function hideIndicator() {
        return sendCommand({ type: 'HIDE_INDICATOR' });
    }

    /**
     * Request current state from demo
     */
    function getState() {
        return sendCommand({ type: 'GET_STATE' });
    }

    /**
     * Execute a DemoAction object from Blazor
     */
    function executeAction(action) {
        const type = action.type?.toUpperCase() || action.Type?.toUpperCase();
        const params = action.parameters || action.Parameters || {};

        switch (type) {
            case 'CLICK':
                return click(params.selector || params.Selector);
            case 'NAVIGATE':
                return navigate(params.url || params.Url);
            case 'SCROLL':
                return scroll(params.selector || params.Selector);
            case 'HIGHLIGHT':
                return highlight(
                    params.selector || params.Selector,
                    parseInt(params.duration || params.Duration || '2000')
                );
            case 'WAIT':
                // Waits are handled by the orchestrator, nothing to do here
                return true;
            default:
                console.warn('[DemoController] Unknown action type:', type);
                return false;
        }
    }

    /**
     * Set event callbacks
     */
    function setCallbacks(newCallbacks) {
        Object.assign(callbacks, newCallbacks);
    }

    /**
     * Cleanup
     */
    function dispose() {
        window.removeEventListener('message', handleMessage);
        if (iframe) {
            iframe.removeEventListener('load', injectBridge);
        }
        iframe = null;
        dotNetRef = null;
        bridgeReady = false;
        pendingCommands = [];
    }

    // Public API
    return {
        initialize,
        click,
        navigate,
        scroll,
        highlight,
        showIndicator,
        hideIndicator,
        getState,
        executeAction,
        setCallbacks,
        dispose,
        get isReady() { return bridgeReady; }
    };
})();
