/**
 * DemoBridge.js - Injected into demo iframes to enable LLM control
 *
 * This script is automatically injected by the parent page and handles:
 * - Receiving commands from the parent (CLICK, NAVIGATE, SCROLL, HIGHLIGHT)
 * - Reporting user interactions back to the parent
 * - Managing visual indicators for LLM-controlled actions
 */

(function() {
    'use strict';

    // Prevent double initialization
    if (window.__demoBridgeInitialized) return;
    window.__demoBridgeInitialized = true;

    const PARENT_ORIGIN = window.location.origin;

    /**
     * Send a message to the parent window
     */
    function sendToParent(type, data = {}) {
        window.parent.postMessage({ type, ...data }, PARENT_ORIGIN);
    }

    /**
     * Generate a CSS selector for an element
     */
    function generateSelector(element) {
        if (!element || element === document.body) return 'body';

        // Try ID first
        if (element.id) {
            return `#${element.id}`;
        }

        // Try unique class
        if (element.className && typeof element.className === 'string') {
            const classes = element.className.split(' ').filter(c => c);
            if (classes.length > 0) {
                const selector = '.' + classes.join('.');
                if (document.querySelectorAll(selector).length === 1) {
                    return selector;
                }
            }
        }

        // Try tag + nth-child
        const parent = element.parentElement;
        if (parent) {
            const siblings = Array.from(parent.children);
            const index = siblings.indexOf(element) + 1;
            const parentSelector = generateSelector(parent);
            return `${parentSelector} > ${element.tagName.toLowerCase()}:nth-child(${index})`;
        }

        return element.tagName.toLowerCase();
    }

    /**
     * Create a visual highlight overlay for an element
     */
    function createHighlight(element, duration = 2000) {
        const rect = element.getBoundingClientRect();

        const overlay = document.createElement('div');
        overlay.className = 'demo-bridge-highlight';
        overlay.style.cssText = `
            position: fixed;
            top: ${rect.top - 4}px;
            left: ${rect.left - 4}px;
            width: ${rect.width + 8}px;
            height: ${rect.height + 8}px;
            border: 2px solid #1392ec;
            border-radius: 4px;
            background: rgba(19, 146, 236, 0.1);
            pointer-events: none;
            z-index: 999999;
            animation: demo-bridge-pulse 0.5s ease-in-out infinite;
        `;

        // Add animation keyframes if not already present
        if (!document.getElementById('demo-bridge-styles')) {
            const style = document.createElement('style');
            style.id = 'demo-bridge-styles';
            style.textContent = `
                @keyframes demo-bridge-pulse {
                    0%, 100% { opacity: 1; transform: scale(1); }
                    50% { opacity: 0.7; transform: scale(1.02); }
                }
                @keyframes demo-bridge-indicator {
                    0% { transform: scale(0.8); opacity: 0; }
                    50% { transform: scale(1.2); opacity: 1; }
                    100% { transform: scale(1); opacity: 1; }
                }
            `;
            document.head.appendChild(style);
        }

        document.body.appendChild(overlay);

        setTimeout(() => {
            overlay.remove();
        }, duration);

        return overlay;
    }

    /**
     * Create a pulsating indicator at an element
     */
    function createIndicator(element) {
        const rect = element.getBoundingClientRect();
        const centerX = rect.left + rect.width / 2;
        const centerY = rect.top + rect.height / 2;

        const indicator = document.createElement('div');
        indicator.className = 'demo-bridge-indicator';
        indicator.style.cssText = `
            position: fixed;
            top: ${centerY - 12}px;
            left: ${centerX - 12}px;
            width: 24px;
            height: 24px;
            border-radius: 50%;
            background: #1392ec;
            pointer-events: none;
            z-index: 999999;
            animation: demo-bridge-indicator 0.3s ease-out forwards, demo-bridge-pulse 0.5s ease-in-out 0.3s infinite;
        `;

        document.body.appendChild(indicator);

        return indicator;
    }

    /**
     * Handle commands from the parent window
     */
    function handleCommand(event) {
        if (event.origin !== PARENT_ORIGIN) return;

        const { type, selector, url, duration, ms } = event.data;

        let success = true;
        let error = null;
        let element = null;

        try {
            switch (type) {
                case 'CLICK':
                    element = document.querySelector(selector);
                    if (element) {
                        element.click();
                    } else {
                        success = false;
                        error = `Element not found: ${selector}`;
                    }
                    break;

                case 'NAVIGATE':
                    window.location.href = url;
                    break;

                case 'SCROLL':
                    element = document.querySelector(selector);
                    if (element) {
                        element.scrollIntoView({ behavior: 'smooth', block: 'center' });
                    } else {
                        success = false;
                        error = `Element not found: ${selector}`;
                    }
                    break;

                case 'HIGHLIGHT':
                    element = document.querySelector(selector);
                    if (element) {
                        createHighlight(element, duration || 2000);
                    } else {
                        success = false;
                        error = `Element not found: ${selector}`;
                    }
                    break;

                case 'SHOW_INDICATOR':
                    element = document.querySelector(selector);
                    if (element) {
                        const indicator = createIndicator(element);
                        // Store reference for later removal
                        window.__currentIndicator = indicator;
                    } else {
                        success = false;
                        error = `Element not found: ${selector}`;
                    }
                    break;

                case 'HIDE_INDICATOR':
                    if (window.__currentIndicator) {
                        window.__currentIndicator.remove();
                        window.__currentIndicator = null;
                    }
                    break;

                case 'WAIT':
                    // Handled by parent, this is just acknowledgment
                    break;

                case 'GET_STATE':
                    // Report current state to parent
                    sendToParent('STATE_REPORT', {
                        url: window.location.pathname,
                        title: document.title,
                        scrollY: window.scrollY
                    });
                    return; // Don't send COMMAND_RESULT for GET_STATE

                default:
                    success = false;
                    error = `Unknown command type: ${type}`;
            }
        } catch (e) {
            success = false;
            error = e.message;
        }

        // Report result back to parent
        sendToParent('COMMAND_RESULT', { success, error, command: type });
    }

    /**
     * Track user clicks and report to parent
     */
    function handleUserClick(event) {
        const selector = generateSelector(event.target);
        sendToParent('USER_CLICK', {
            selector,
            tagName: event.target.tagName.toLowerCase(),
            text: event.target.textContent?.substring(0, 50) || ''
        });
    }

    /**
     * Track navigation changes
     */
    function handleNavigation() {
        sendToParent('NAVIGATION', {
            url: window.location.pathname,
            title: document.title
        });
    }

    // Set up event listeners
    window.addEventListener('message', handleCommand);
    document.addEventListener('click', handleUserClick, { capture: true });

    // Monitor for navigation (SPA-style or full page)
    let lastUrl = window.location.href;
    const navigationObserver = new MutationObserver(() => {
        if (window.location.href !== lastUrl) {
            lastUrl = window.location.href;
            handleNavigation();
        }
    });
    navigationObserver.observe(document.body, { childList: true, subtree: true });

    // Report initial state
    sendToParent('BRIDGE_READY', {
        url: window.location.pathname,
        title: document.title
    });

    console.log('[DemoBridge] Initialized');
})();
