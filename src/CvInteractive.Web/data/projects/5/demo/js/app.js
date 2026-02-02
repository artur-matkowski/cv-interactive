/**
 * Main Application Logic
 * Handles UI interactions, dynamic rendering, and state management
 */

(function() {
  'use strict';

  // State
  const appState = {
    sidebarExpanded: false,
    timeRange: 'Last 6 hours',
    updateInterval: null
  };

  // =========================================================================
  // Container Card Rendering
  // =========================================================================

  function renderContainerCard(container) {
    const state = window.DockerData.state;
    const selectedMetrics = state.selectedMetrics;
    const controlsEnabled = state.controlsEnabled;

    // Build metrics HTML
    let metricsHTML = '';

    selectedMetrics.forEach(metricId => {
      if (metricId === 'up') {
        // Uptime is shown in header, skip in metrics
        return;
      }

      const metric = state.availableMetrics.find(m => m.id === metricId);
      if (!metric) return;

      const value = container[metricId];
      if (value === undefined) return;

      const formattedValue = window.DockerData.formatMetricValue(metricId, value);
      const colorClass = window.DockerData.getMetricColorClass(metricId);

      // Determine if this metric should show a bar or just value
      const showBar = ['cpu', 'mem-pct', 'memp', 'iop'].includes(metricId);
      const barPercent = showBar ? Math.min(value, 100) : 0;

      if (showBar) {
        metricsHTML += `
          <div class="metric-row" data-metric="${metricId}">
            <span class="metric-label">${metric.label}</span>
            <div class="metric-bar"><div class="metric-bar-fill ${colorClass}" style="width: ${barPercent}%"></div></div>
            <span class="metric-value ${colorClass}">${formattedValue}</span>
          </div>
        `;
      } else {
        metricsHTML += `
          <div class="metric-row" data-metric="${metricId}">
            <span class="metric-label">${metric.label}</span>
            <span class="metric-value ${colorClass}" style="flex: 1; text-align: right;">${formattedValue}</span>
          </div>
        `;
      }
    });

    // Build controls HTML
    let controlsHTML = '';
    if (controlsEnabled) {
      const actions = [];
      if (state.allowedActions.includes('stop') && container.status === 'running') {
        actions.push(`
          <button class="control-btn stop" title="Stop" data-action="stop" data-container="${container.id}">
            <svg viewBox="0 0 24 24" fill="currentColor"><rect x="6" y="6" width="12" height="12" rx="1"/></svg>
          </button>
        `);
      }
      if (state.allowedActions.includes('start') && container.status !== 'running') {
        actions.push(`
          <button class="control-btn start" title="Start" data-action="start" data-container="${container.id}">
            <svg viewBox="0 0 24 24" fill="currentColor"><polygon points="5 3 19 12 5 21 5 3"/></svg>
          </button>
        `);
      }
      if (state.allowedActions.includes('restart')) {
        actions.push(`
          <button class="control-btn restart" title="Restart" data-action="restart" data-container="${container.id}">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M1 4v6h6M23 20v-6h-6"/><path d="M20.49 9A9 9 0 0 0 5.64 5.64L1 10m22 4l-4.64 4.36A9 9 0 0 1 3.51 15"/></svg>
          </button>
        `);
      }
      if (actions.length > 0) {
        controlsHTML = `<div class="container-controls">${actions.join('')}</div>`;
      }
    }

    // Show uptime if selected
    const showUptime = selectedMetrics.includes('up');
    const uptimeHTML = showUptime ? `<span class="container-uptime">${container.uptime}</span>` : '';

    return `
      <article class="container-card" data-container-id="${container.id}">
        <div class="container-header">
          <span class="container-name">${container.name}</span>
          <span class="container-status ${container.status === 'running' ? '' : 'stopped'}">${container.status === 'running' ? 'Running' : 'Stopped'}</span>
          ${uptimeHTML}
          ${controlsHTML}
        </div>
        <div class="container-metrics">
          ${metricsHTML || '<div style="padding: 8px; color: var(--g-text-disabled); font-size: 12px;">No metrics selected</div>'}
        </div>
      </article>
    `;
  }

  function renderHostGroup(hostId, host) {
    const containerCount = host.containers.length;
    const runningCount = host.containers.filter(c => c.status === 'running').length;

    const containersHTML = host.containers.map(c => renderContainerCard(c)).join('');

    return `
      <section class="host-group" id="host-${hostId}">
        <div class="host-header">
          <svg class="host-chevron" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
            <polyline points="6 9 12 15 18 9"/>
          </svg>
          <div class="host-status ${host.status === 'online' ? '' : 'offline'}"></div>
          <span class="host-name">${host.name}</span>
          <span class="host-version">${host.version}</span>
          <span class="host-container-count">${runningCount}/${containerCount} running</span>
        </div>
        <div class="host-content">
          <div class="container-grid">
            ${containersHTML}
          </div>
        </div>
      </section>
    `;
  }

  function renderAllHosts() {
    const hosts = window.DockerData.getHosts();
    const container = document.getElementById('hostsContainer');
    if (!container) return;

    let html = '';
    for (const [hostId, host] of Object.entries(hosts)) {
      html += renderHostGroup(hostId, host);
    }

    container.innerHTML = html;

    // Re-initialize host group collapse handlers
    initHostGroups();
    // Re-initialize container controls
    initContainerControls();
  }

  // =========================================================================
  // Update Metrics Display (without full re-render)
  // =========================================================================

  function updateMetricsDisplay() {
    const state = window.DockerData.state;
    const hosts = window.DockerData.getHosts();

    Object.values(hosts).forEach(host => {
      host.containers.forEach(container => {
        const card = document.querySelector(`[data-container-id="${container.id}"]`);
        if (!card) return;

        // Update each metric value
        state.selectedMetrics.forEach(metricId => {
          if (metricId === 'up') return;

          const row = card.querySelector(`[data-metric="${metricId}"]`);
          if (!row) return;

          const value = container[metricId];
          if (value === undefined) return;

          const formattedValue = window.DockerData.formatMetricValue(metricId, value);
          const valueEl = row.querySelector('.metric-value');
          if (valueEl) {
            valueEl.textContent = formattedValue;
          }

          // Update bar if present
          const barFill = row.querySelector('.metric-bar-fill');
          if (barFill) {
            barFill.style.width = Math.min(value, 100) + '%';
          }
        });
      });
    });
  }

  // =========================================================================
  // Sidebar Toggle
  // =========================================================================

  function initSidebar() {
    const sidebar = document.querySelector('.sidebar');
    const dashboardCanvas = document.querySelector('.dashboard-canvas');

    if (!sidebar) return;

    sidebar.addEventListener('click', (e) => {
      const item = e.target.closest('.sidebar-item');
      if (item && !appState.sidebarExpanded) {
        sidebar.classList.add('expanded');
        if (dashboardCanvas) dashboardCanvas.style.marginLeft = 'var(--g-sidebar-width-expanded)';
        appState.sidebarExpanded = true;
      }
    });

    document.addEventListener('click', (e) => {
      if (appState.sidebarExpanded && !sidebar.contains(e.target)) {
        sidebar.classList.remove('expanded');
        if (dashboardCanvas) dashboardCanvas.style.marginLeft = '';
        appState.sidebarExpanded = false;
      }
    });
  }

  // =========================================================================
  // Time Range Picker
  // =========================================================================

  function initTimePicker() {
    const picker = document.querySelector('.time-picker');
    if (!picker) return;

    const btn = picker.querySelector('.time-picker-btn');
    const dropdown = picker.querySelector('.time-picker-dropdown');
    const options = picker.querySelectorAll('.time-option');
    const display = btn?.querySelector('span');

    if (!btn || !dropdown) return;

    btn.addEventListener('click', (e) => {
      e.stopPropagation();
      dropdown.classList.toggle('open');
    });

    options.forEach(option => {
      option.addEventListener('click', () => {
        options.forEach(o => o.classList.remove('selected'));
        option.classList.add('selected');
        appState.timeRange = option.textContent.trim();
        if (display) display.textContent = appState.timeRange;
        dropdown.classList.remove('open');
      });
    });

    document.addEventListener('click', (e) => {
      if (!picker.contains(e.target)) {
        dropdown.classList.remove('open');
      }
    });
  }

  // =========================================================================
  // Panel Menu Dropdown
  // =========================================================================

  function initPanelMenu() {
    const menus = document.querySelectorAll('.panel-menu');

    menus.forEach(menu => {
      const btn = menu.querySelector('.icon-btn, .panel-menu-btn');
      const dropdown = menu.querySelector('.panel-menu-dropdown');

      if (!btn || !dropdown) return;

      btn.addEventListener('click', (e) => {
        e.stopPropagation();
        document.querySelectorAll('.panel-menu-dropdown.open').forEach(d => {
          if (d !== dropdown) d.classList.remove('open');
        });
        dropdown.classList.toggle('open');
      });

      dropdown.querySelectorAll('.panel-menu-item').forEach(item => {
        item.addEventListener('click', () => {
          const action = item.dataset.action;
          handlePanelAction(action);
          dropdown.classList.remove('open');
        });
      });
    });

    document.addEventListener('click', () => {
      document.querySelectorAll('.panel-menu-dropdown.open').forEach(d => {
        d.classList.remove('open');
      });
    });
  }

  function handlePanelAction(action) {
    switch (action) {
      case 'edit':
        window.location.href = 'panel-edit.html';
        break;
      case 'view':
        showToast('View Mode', 'Entering fullscreen view...', 'info');
        break;
      case 'share':
        showToast('Share Panel', 'Share link copied to clipboard', 'success');
        break;
      case 'inspect':
        showToast('Inspect', 'Opening data inspector...', 'info');
        break;
      case 'remove':
        showToast('Remove Panel', 'Panel removal requires confirmation', 'warning');
        break;
    }
  }

  // =========================================================================
  // Host Group Collapse/Expand
  // =========================================================================

  function initHostGroups() {
    document.querySelectorAll('.host-header').forEach(header => {
      // Remove existing listeners by cloning
      const newHeader = header.cloneNode(true);
      header.parentNode.replaceChild(newHeader, header);

      newHeader.addEventListener('click', () => {
        const group = newHeader.closest('.host-group');
        if (group) {
          group.classList.toggle('collapsed');
        }
      });
    });
  }

  // =========================================================================
  // Toggle Switches
  // =========================================================================

  function initToggles() {
    document.querySelectorAll('.toggle').forEach(toggle => {
      toggle.addEventListener('click', () => {
        toggle.classList.toggle('active');
        const name = toggle.dataset.toggle;

        if (name === 'enable-controls') {
          window.DockerData.setControlsEnabled(toggle.classList.contains('active'));
        }
      });
    });
  }

  // =========================================================================
  // Collapsible Sections
  // =========================================================================

  function initSections() {
    document.querySelectorAll('.section-header').forEach(header => {
      header.addEventListener('click', () => {
        const section = header.closest('.section');
        if (section) {
          section.classList.toggle('collapsed');
        }
      });
    });
  }

  // =========================================================================
  // Tabs
  // =========================================================================

  function initTabs() {
    document.querySelectorAll('.tabs, .query-tabs').forEach(tabContainer => {
      const tabs = tabContainer.querySelectorAll('.tab');

      tabs.forEach(tab => {
        tab.addEventListener('click', () => {
          const tabId = tab.dataset.tab;

          tabs.forEach(t => t.classList.remove('active'));
          tab.classList.add('active');

          if (tabId) {
            document.querySelectorAll('.tab-content').forEach(content => {
              content.classList.remove('active');
            });
            const targetContent = document.getElementById(`tab-${tabId}`);
            if (targetContent) {
              targetContent.classList.add('active');
            }
          }
        });
      });
    });
  }

  // =========================================================================
  // Chips (Actions)
  // =========================================================================

  function initChips() {
    document.querySelectorAll('.chip').forEach(chip => {
      chip.addEventListener('click', () => {
        chip.classList.toggle('active');
        const action = chip.dataset.chip;
        if (action) {
          window.DockerData.toggleAction(action);
        }
      });
    });
  }

  // =========================================================================
  // Metric Checkboxes
  // =========================================================================

  function initMetricCheckboxes() {
    document.querySelectorAll('.metric-checkbox').forEach(checkbox => {
      checkbox.addEventListener('click', () => {
        checkbox.classList.toggle('active');
        const metricId = checkbox.dataset.metric;
        if (metricId) {
          window.DockerData.toggleMetric(metricId);
        }
      });
    });

    const selectAllBtn = document.getElementById('selectAllMetrics');
    const clearAllBtn = document.getElementById('clearAllMetrics');

    if (selectAllBtn) {
      selectAllBtn.addEventListener('click', () => {
        document.querySelectorAll('.metric-checkbox').forEach(cb => {
          cb.classList.add('active');
        });
        window.DockerData.setAllMetrics(true);
      });
    }

    if (clearAllBtn) {
      clearAllBtn.addEventListener('click', () => {
        document.querySelectorAll('.metric-checkbox').forEach(cb => {
          cb.classList.remove('active');
        });
        window.DockerData.setAllMetrics(false);
      });
    }
  }

  // Sync checkboxes with current state
  function syncMetricCheckboxes() {
    const state = window.DockerData.state;
    document.querySelectorAll('.metric-checkbox').forEach(checkbox => {
      const metricId = checkbox.dataset.metric;
      if (metricId) {
        checkbox.classList.toggle('active', state.selectedMetrics.includes(metricId));
      }
    });
  }

  // Sync chips with current state
  function syncChips() {
    const state = window.DockerData.state;
    document.querySelectorAll('.chip').forEach(chip => {
      const action = chip.dataset.chip;
      if (action) {
        chip.classList.toggle('active', state.allowedActions.includes(action));
      }
    });
  }

  // Sync toggles with current state
  function syncToggles() {
    const state = window.DockerData.state;
    document.querySelectorAll('.toggle').forEach(toggle => {
      const name = toggle.dataset.toggle;
      if (name === 'enable-controls') {
        toggle.classList.toggle('active', state.controlsEnabled);
      }
    });
  }

  // =========================================================================
  // Mode Toggle Buttons (WL/BL)
  // =========================================================================

  function initModeToggles() {
    document.querySelectorAll('.mode-toggle').forEach(toggle => {
      const buttons = toggle.querySelectorAll('.mode-btn');
      buttons.forEach(btn => {
        btn.addEventListener('click', () => {
          buttons.forEach(b => b.classList.remove('active'));
          btn.classList.add('active');
        });
      });
    });
  }

  // =========================================================================
  // Container Control Buttons
  // =========================================================================

  function initContainerControls() {
    document.querySelectorAll('.control-btn').forEach(btn => {
      // Remove existing listeners
      const newBtn = btn.cloneNode(true);
      btn.parentNode.replaceChild(newBtn, btn);

      newBtn.addEventListener('click', (e) => {
        e.stopPropagation();
        const action = newBtn.dataset.action;
        const container = newBtn.dataset.container;

        if (!action || !container) return;

        switch (action) {
          case 'stop':
            showToast('Stopping Container', `Sending stop signal to ${container}...`, 'warning');
            break;
          case 'start':
            showToast('Starting Container', `Starting ${container}...`, 'success');
            break;
          case 'restart':
            showToast('Restarting Container', `Restarting ${container}...`, 'info');
            break;
          case 'kill':
            showToast('Kill Container', `Force killing ${container}...`, 'error');
            break;
          default:
            showToast('Container Action', `${action} on ${container}`, 'info');
        }
      });
    });
  }

  // =========================================================================
  // Toast Notifications
  // =========================================================================

  function showToast(title, message, type = 'success') {
    const container = document.getElementById('toastContainer') || createToastContainer();

    const toast = document.createElement('div');
    toast.className = 'toast';

    const icons = {
      success: `<svg class="toast-icon success" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
        <circle cx="12" cy="12" r="10"/>
        <polyline points="9 12 12 15 16 10"/>
      </svg>`,
      warning: `<svg class="toast-icon warning" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
        <circle cx="12" cy="12" r="10"/>
        <line x1="12" y1="8" x2="12" y2="12"/>
        <line x1="12" y1="16" x2="12.01" y2="16"/>
      </svg>`,
      error: `<svg class="toast-icon error" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
        <circle cx="12" cy="12" r="10"/>
        <line x1="15" y1="9" x2="9" y2="15"/>
        <line x1="9" y1="9" x2="15" y2="15"/>
      </svg>`,
      info: `<svg class="toast-icon info" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
        <circle cx="12" cy="12" r="10"/>
        <line x1="12" y1="16" x2="12" y2="12"/>
        <line x1="12" y1="8" x2="12.01" y2="8"/>
      </svg>`
    };

    toast.innerHTML = `
      ${icons[type] || icons.info}
      <div class="toast-content">
        <div class="toast-title">${title}</div>
        <div class="toast-message">${message}</div>
      </div>
    `;

    container.appendChild(toast);

    setTimeout(() => {
      toast.classList.add('hiding');
      setTimeout(() => toast.remove(), 300);
    }, 3000);

    return toast;
  }

  function createToastContainer() {
    const container = document.createElement('div');
    container.id = 'toastContainer';
    container.className = 'toast-container';
    document.body.appendChild(container);
    return container;
  }

  window.showToast = showToast;

  // =========================================================================
  // Refresh Button
  // =========================================================================

  function initRefreshButton() {
    const refreshBtn = document.querySelector('.refresh-btn, [data-action="refresh"]');
    if (!refreshBtn) return;

    refreshBtn.addEventListener('click', () => {
      refreshBtn.classList.add('spinning');

      if (window.DockerData) {
        window.DockerData.updateAllMetrics();
      }
      updateMetricsDisplay();

      showToast('Refreshed', 'Dashboard data updated', 'success');

      setTimeout(() => {
        refreshBtn.classList.remove('spinning');
      }, 500);
    });
  }

  // =========================================================================
  // Live Updates
  // =========================================================================

  function startLiveUpdates(interval = 2500) {
    if (appState.updateInterval) {
      clearInterval(appState.updateInterval);
    }

    appState.updateInterval = setInterval(() => {
      if (window.DockerData) {
        window.DockerData.updateAllMetrics();
      }
      updateMetricsDisplay();
    }, interval);
  }

  function stopLiveUpdates() {
    if (appState.updateInterval) {
      clearInterval(appState.updateInterval);
      appState.updateInterval = null;
    }
  }

  // =========================================================================
  // State Change Handler
  // =========================================================================

  function onStateChange(state) {
    // Re-render containers when state changes
    renderAllHosts();
  }

  // =========================================================================
  // Initialization
  // =========================================================================

  function init() {
    // Subscribe to state changes
    if (window.DockerData) {
      window.DockerData.subscribe(onStateChange);
    }

    // Check if we're on the dashboard page
    const hostsContainer = document.getElementById('hostsContainer');
    if (hostsContainer) {
      // Initial render
      renderAllHosts();
    }

    // Initialize all interactive components
    initSidebar();
    initTimePicker();
    initPanelMenu();
    initHostGroups();
    initToggles();
    initSections();
    initTabs();
    initChips();
    initMetricCheckboxes();
    initModeToggles();
    initContainerControls();
    initRefreshButton();

    // Sync UI with current state
    syncMetricCheckboxes();
    syncChips();
    syncToggles();

    // Update navigation links with current state (for URL-based state passing)
    if (window.DockerData?.updateNavigationLinks) {
      window.DockerData.updateNavigationLinks();
    }

    // Start live updates only on dashboard
    if (hostsContainer) {
      startLiveUpdates();
    }

    console.log('Docker Metrics Demo initialized');
  }

  // Run on DOM ready
  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', init);
  } else {
    init();
  }

  // Export functions
  window.App = {
    init,
    showToast,
    startLiveUpdates,
    stopLiveUpdates,
    renderAllHosts,
    updateMetricsDisplay,
    syncMetricCheckboxes,
    syncChips,
    syncToggles,
    state: appState
  };
})();
