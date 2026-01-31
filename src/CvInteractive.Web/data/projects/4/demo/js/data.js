/**
 * Sample Container Data and State Management for Docker Metrics Demo
 * Settings are passed between pages via URL parameters (REST-style)
 */

const SPARKLINE_POINTS = 20;
const URL_PARAM_KEY = 's'; // URL parameter key: ?s=encodedSettings

// =========================================================================
// Session State Management
// =========================================================================

// Default state
const defaultState = {
  selectedMetrics: ['cpu', 'mem', 'mem-pct', 'rx', 'tx', 'up'],
  controlsEnabled: true,
  allowedActions: ['start', 'stop', 'restart'],
  confirmDangerous: true,
  stripMode: false,
  containersPerRow: 3,
  metricsPerRow: 3
};

// Encode state to URL-safe string using encodeURIComponent
function encodeState(stateObj) {
  try {
    return encodeURIComponent(JSON.stringify(stateObj));
  } catch (e) {
    console.error('[DockerData] Failed to encode state:', e);
    return null;
  }
}

// Decode state from URL-safe string (handles both URI-encoded and base64 formats)
function decodeState(encoded) {
  // Try URI-encoded format first (new format)
  try {
    const decoded = JSON.parse(decodeURIComponent(encoded));
    console.log('[DockerData] Decoded using URI encoding');
    return decoded;
  } catch (e1) {
    // Try base64 format (old format) as fallback
    try {
      let base64 = encoded.replace(/-/g, '+').replace(/_/g, '/');
      while (base64.length % 4) base64 += '=';
      const json = atob(base64);
      const decoded = JSON.parse(json);
      console.log('[DockerData] Decoded using base64 encoding');
      return decoded;
    } catch (e2) {
      console.error('[DockerData] Failed to decode state with both methods:', e1, e2);
      return null;
    }
  }
}

// Get state from URL parameters
function getStateFromURL() {
  try {
    const params = new URLSearchParams(window.location.search);
    const encoded = params.get(URL_PARAM_KEY);
    console.log('[DockerData] URL search:', window.location.search);
    console.log('[DockerData] Encoded param:', encoded ? encoded.substring(0, 50) + '...' : 'null');

    if (encoded) {
      const decoded = decodeState(encoded);
      console.log('[DockerData] Decoded state:', decoded);
      if (decoded) {
        return { ...defaultState, ...decoded };
      }
    }
  } catch (e) {
    console.error('[DockerData] Error reading URL state:', e);
  }
  return null;
}

// Get current state object for saving
function getCurrentStateForSave() {
  return {
    selectedMetrics: [...state.selectedMetrics],
    controlsEnabled: state.controlsEnabled,
    allowedActions: [...state.allowedActions],
    confirmDangerous: state.confirmDangerous,
    stripMode: state.stripMode,
    containersPerRow: state.containersPerRow,
    metricsPerRow: state.metricsPerRow
  };
}

// Build URL with state parameters
function buildURLWithState(baseURL) {
  const stateToSave = getCurrentStateForSave();
  const encoded = encodeState(stateToSave);

  if (encoded) {
    // Handle both relative and absolute URLs
    try {
      const url = new URL(baseURL, window.location.href);
      url.searchParams.set(URL_PARAM_KEY, encoded);
      return url.toString();
    } catch (e) {
      // Fallback for simple relative URLs
      const separator = baseURL.includes('?') ? '&' : '?';
      return `${baseURL.split('?')[0]}${separator}${URL_PARAM_KEY}=${encoded}`;
    }
  }
  return baseURL;
}

// Update current page URL to reflect state (without navigation)
function updateCurrentURL() {
  const stateToSave = getCurrentStateForSave();
  const encoded = encodeState(stateToSave);

  if (encoded) {
    const url = new URL(window.location.href);
    url.searchParams.set(URL_PARAM_KEY, encoded);

    // Use replaceState to update URL without adding to history
    try {
      window.history.replaceState({ state: stateToSave }, '', url.toString());
      console.log('[DockerData] Updated current URL with state');
    } catch (e) {
      console.warn('[DockerData] Could not update URL (file:// protocol?):', e);
    }
  }
}

// Navigate to URL with current state
function navigateWithState(baseURL) {
  window.location.href = buildURLWithState(baseURL);
}

// Load state from URL or use defaults
function loadState() {
  console.log('[DockerData] Loading state...');
  const urlState = getStateFromURL();
  if (urlState) {
    console.log('[DockerData] Using state from URL:', urlState.selectedMetrics);
    return urlState;
  }
  console.log('[DockerData] Using default state');
  return { ...defaultState };
}

// Save state - updates URL and navigation links
function saveState() {
  // Update current page URL
  updateCurrentURL();
  // Update navigation links
  updateNavigationLinks();
}

// Update all navigation links to include current state
function updateNavigationLinks() {
  // Find all links to index.html or panel-edit.html
  const links = document.querySelectorAll('a');
  links.forEach(link => {
    const href = link.getAttribute('href');
    if (href && (href.startsWith('index.html') || href.startsWith('panel-edit.html'))) {
      const baseHref = href.split('?')[0];
      const newHref = buildURLWithState(baseHref);
      link.href = newHref;

      // Also add click handler to ensure fresh state is used
      if (!link.dataset.stateHandlerAttached) {
        link.dataset.stateHandlerAttached = 'true';
        link.addEventListener('click', function(e) {
          e.preventDefault();
          const freshUrl = buildURLWithState(baseHref);
          console.log('[DockerData] Navigating to:', freshUrl.substring(0, 100) + '...');
          window.location.href = freshUrl;
        });
      }
    }
  });
  console.log('[DockerData] Updated navigation links');
}

// Initialize state from URL
const savedState = loadState();
console.log('[DockerData] Initialized with selectedMetrics:', savedState.selectedMetrics);

const state = {
  // Selected metrics to display
  selectedMetrics: savedState.selectedMetrics,

  // All available metrics
  availableMetrics: [
    { id: 'cpu', label: 'CPU', unit: '%', color: 'cpu' },
    { id: 'mem', label: 'Mem', unit: 'MB', color: 'memory' },
    { id: 'mem-pct', label: 'Mem%', unit: '%', color: 'memory' },
    { id: 'rx', label: 'RX', unit: 'KB/s', color: 'network-rx' },
    { id: 'tx', label: 'TX', unit: 'KB/s', color: 'network-tx' },
    { id: 'dskr', label: 'DskR', unit: 'KB/s', color: 'disk' },
    { id: 'dskw', label: 'DskW', unit: 'KB/s', color: 'disk' },
    { id: 'up', label: 'Up', unit: '', color: 'success' },
    { id: 'cpup', label: 'CPUp', unit: '%', color: 'cpu' },
    { id: 'cpuf', label: 'CPUf', unit: 'MHz', color: 'cpu' },
    { id: 'memp', label: 'MemP', unit: '%', color: 'memory' },
    { id: 'memf', label: 'Memf', unit: 'MB', color: 'memory' },
    { id: 'iop', label: 'IOp', unit: '%', color: 'disk' },
    { id: 'iof', label: 'IOf', unit: 'IOPS', color: 'disk' }
  ],

  // Controls settings
  controlsEnabled: savedState.controlsEnabled,
  allowedActions: savedState.allowedActions,
  confirmDangerous: savedState.confirmDangerous,

  // Layout settings
  stripMode: savedState.stripMode,
  containersPerRow: savedState.containersPerRow,
  metricsPerRow: savedState.metricsPerRow,

  // Listeners for state changes
  listeners: []
};

// Subscribe to state changes
function subscribe(callback) {
  state.listeners.push(callback);
  return () => {
    state.listeners = state.listeners.filter(l => l !== callback);
  };
}

// Notify all listeners and save to storage
function notifyListeners() {
  saveState();
  state.listeners.forEach(callback => callback(state));
}

// Toggle a metric selection
function toggleMetric(metricId) {
  console.log('[DockerData] toggleMetric called:', metricId);
  const index = state.selectedMetrics.indexOf(metricId);
  if (index === -1) {
    state.selectedMetrics.push(metricId);
    console.log('[DockerData] Added metric:', metricId);
  } else {
    state.selectedMetrics.splice(index, 1);
    console.log('[DockerData] Removed metric:', metricId);
  }
  console.log('[DockerData] Current selectedMetrics:', [...state.selectedMetrics]);
  notifyListeners();
}

// Set all metrics selected or not
function setAllMetrics(selected) {
  if (selected) {
    state.selectedMetrics = state.availableMetrics.map(m => m.id);
  } else {
    state.selectedMetrics = [];
  }
  notifyListeners();
}

// Check if metric is selected
function isMetricSelected(metricId) {
  return state.selectedMetrics.includes(metricId);
}

// Set controls enabled/disabled
function setControlsEnabled(enabled) {
  state.controlsEnabled = enabled;
  notifyListeners();
}

// Toggle an allowed action
function toggleAction(action) {
  const index = state.allowedActions.indexOf(action);
  if (index === -1) {
    state.allowedActions.push(action);
  } else {
    state.allowedActions.splice(index, 1);
  }
  notifyListeners();
}

// Check if action is allowed
function isActionAllowed(action) {
  return state.controlsEnabled && state.allowedActions.includes(action);
}

// =========================================================================
// Container Data
// =========================================================================

// Generate random historical data points
function generateHistory(baseValue, variance = 0.3, points = SPARKLINE_POINTS) {
  const data = [];
  let current = baseValue;
  for (let i = 0; i < points; i++) {
    current = Math.max(0, current + (Math.random() - 0.5) * baseValue * variance);
    data.push(current);
  }
  return data;
}

// Container data structure
const hosts = {
  'lan-cache': {
    name: 'Lan Cache',
    version: 'v1.3.5',
    status: 'online',
    containers: [
      {
        id: 'docker-compose',
        name: 'docker-compose',
        status: 'running',
        uptime: '2d 14h',
        uptimeSeconds: 224400,
        cpu: 0.0,
        cpuHistory: generateHistory(0.5, 0.8),
        mem: 79,
        memLimit: 2048,
        memHistory: generateHistory(79, 0.1),
        'mem-pct': 3.8,
        rx: 0.0,
        tx: 0.0,
        rxHistory: generateHistory(0.5, 1.0),
        txHistory: generateHistory(0.3, 1.0),
        dskr: 0,
        dskw: 0,
        cpup: 0.0,
        cpuf: 0,
        memp: 3.8,
        memf: 79,
        iop: 0,
        iof: 0
      },
      {
        id: 'docker-metrics-agent-1',
        name: 'docker-metrics-agent',
        status: 'running',
        uptime: '5d 8h',
        uptimeSeconds: 460800,
        cpu: 0.0,
        cpuHistory: generateHistory(0.3, 0.5),
        mem: 44,
        memLimit: 512,
        memHistory: generateHistory(44, 0.05),
        'mem-pct': 8.6,
        rx: 2.0,
        tx: 0.1,
        rxHistory: generateHistory(2.0, 0.3),
        txHistory: generateHistory(0.1, 0.5),
        dskr: 0,
        dskw: 0.5,
        cpup: 0.0,
        cpuf: 0,
        memp: 8.6,
        memf: 44,
        iop: 0,
        iof: 12
      },
      {
        id: 'pihole-primary',
        name: 'pihole-primary',
        status: 'running',
        uptime: '12d 3h',
        uptimeSeconds: 1047600,
        cpu: 0.1,
        cpuHistory: generateHistory(0.15, 0.5),
        mem: 210,
        memLimit: 512,
        memHistory: generateHistory(210, 0.05),
        'mem-pct': 41.0,
        rx: 0.0,
        tx: 0.0,
        rxHistory: generateHistory(0.8, 0.8),
        txHistory: generateHistory(0.5, 0.8),
        dskr: 0.1,
        dskw: 0.2,
        cpup: 0.1,
        cpuf: 150,
        memp: 41.0,
        memf: 210,
        iop: 2,
        iof: 45
      }
    ]
  },
  'server-a': {
    name: 'ServerA',
    version: 'v1.3.5',
    status: 'online',
    containers: [
      {
        id: 'grafana',
        name: 'grafana',
        status: 'running',
        uptime: '7d 22h',
        uptimeSeconds: 684000,
        cpu: 4.5,
        cpuHistory: generateHistory(4.5, 0.3),
        mem: 165,
        memLimit: 1024,
        memHistory: generateHistory(165, 0.1),
        'mem-pct': 16.1,
        rx: 114.7,
        tx: 272.7,
        rxHistory: generateHistory(114.7, 0.4),
        txHistory: generateHistory(272.7, 0.4),
        dskr: 1.0,
        dskw: 2.0,
        cpup: 4.5,
        cpuf: 850,
        memp: 16.1,
        memf: 165,
        iop: 5,
        iof: 120
      },
      {
        id: 'gotify',
        name: 'gotify',
        status: 'running',
        uptime: '14d 5h',
        uptimeSeconds: 1231200,
        cpu: 0.0,
        cpuHistory: generateHistory(0.1, 0.8),
        mem: 12,
        memLimit: 256,
        memHistory: generateHistory(12, 0.1),
        'mem-pct': 4.7,
        rx: 0.1,
        tx: 0.1,
        rxHistory: generateHistory(0.1, 0.5),
        txHistory: generateHistory(0.1, 0.5),
        dskr: 0,
        dskw: 0.1,
        cpup: 0.0,
        cpuf: 0,
        memp: 4.7,
        memf: 12,
        iop: 0,
        iof: 5
      },
      {
        id: 'gitea',
        name: 'gitea',
        status: 'running',
        uptime: '21d 11h',
        uptimeSeconds: 1857600,
        cpu: 0.0,
        cpuHistory: generateHistory(0.2, 0.7),
        mem: 182,
        memLimit: 1024,
        memHistory: generateHistory(182, 0.08),
        'mem-pct': 17.8,
        rx: 0.0,
        tx: 0.0,
        rxHistory: generateHistory(0.5, 0.9),
        txHistory: generateHistory(0.3, 0.9),
        dskr: 0.5,
        dskw: 0.2,
        cpup: 0.0,
        cpuf: 0,
        memp: 17.8,
        memf: 182,
        iop: 1,
        iof: 35
      },
      {
        id: 'docker-metrics-agent-2',
        name: 'docker-metrics-agent',
        status: 'running',
        uptime: '7d 22h',
        uptimeSeconds: 684000,
        cpu: 0.1,
        cpuHistory: generateHistory(0.15, 0.4),
        mem: 63,
        memLimit: 512,
        memHistory: generateHistory(63, 0.05),
        'mem-pct': 12.3,
        rx: 7.3,
        tx: 0.2,
        rxHistory: generateHistory(7.3, 0.3),
        txHistory: generateHistory(0.2, 0.5),
        dskr: 0.1,
        dskw: 0.2,
        cpup: 0.1,
        cpuf: 50,
        memp: 12.3,
        memf: 63,
        iop: 1,
        iof: 25
      },
      {
        id: 'invoice-monitor',
        name: 'invoice-monitor',
        status: 'running',
        uptime: '3d 16h',
        uptimeSeconds: 316800,
        cpu: 0.0,
        cpuHistory: generateHistory(0.05, 0.9),
        mem: 24,
        memLimit: 256,
        memHistory: generateHistory(24, 0.1),
        'mem-pct': 9.4,
        rx: 0.0,
        tx: 0.0,
        rxHistory: generateHistory(0.1, 1.0),
        txHistory: generateHistory(0.1, 1.0),
        dskr: 0,
        dskw: 0.1,
        cpup: 0.0,
        cpuf: 0,
        memp: 9.4,
        memf: 24,
        iop: 0,
        iof: 8
      },
      {
        id: 'haproxy',
        name: 'haproxy',
        status: 'running',
        uptime: '30d 2h',
        uptimeSeconds: 2599200,
        cpu: 0.2,
        cpuHistory: generateHistory(0.25, 0.4),
        mem: 18,
        memLimit: 256,
        memHistory: generateHistory(18, 0.08),
        'mem-pct': 7.0,
        rx: 1.5,
        tx: 2.1,
        rxHistory: generateHistory(1.5, 0.5),
        txHistory: generateHistory(2.1, 0.5),
        dskr: 0,
        dskw: 0,
        cpup: 0.2,
        cpuf: 100,
        memp: 7.0,
        memf: 18,
        iop: 0,
        iof: 15
      }
    ]
  }
};

// Get all hosts
function getHosts() {
  return hosts;
}

// Get a specific host
function getHost(hostId) {
  return hosts[hostId];
}

// Get a specific container
function getContainer(containerId) {
  for (const host of Object.values(hosts)) {
    const container = host.containers.find(c => c.id === containerId);
    if (container) return container;
  }
  return null;
}

// Get container count for a host
function getContainerCount(hostId) {
  const host = hosts[hostId];
  if (!host) return { total: 0, running: 0 };
  const total = host.containers.length;
  const running = host.containers.filter(c => c.status === 'running').length;
  return { total, running };
}

// Update container metrics with random variation (for demo animation)
function updateContainerMetrics(container) {
  // Update CPU
  container.cpu = Math.max(0, container.cpu + (Math.random() - 0.5) * 0.5);
  container.cpuHistory.shift();
  container.cpuHistory.push(container.cpu);
  container.cpup = container.cpu;

  // Update Memory (slight variations)
  const memVariation = container.mem * 0.02;
  container.mem = Math.max(1, container.mem + (Math.random() - 0.5) * memVariation);
  container.memHistory.shift();
  container.memHistory.push(container.mem);
  container['mem-pct'] = (container.mem / container.memLimit) * 100;
  container.memp = container['mem-pct'];
  container.memf = container.mem;

  // Update Network
  container.rx = Math.max(0, container.rx + (Math.random() - 0.5) * container.rx * 0.3);
  container.tx = Math.max(0, container.tx + (Math.random() - 0.5) * container.tx * 0.3);
  container.rxHistory.shift();
  container.rxHistory.push(container.rx);
  container.txHistory.shift();
  container.txHistory.push(container.tx);

  return container;
}

// Update all container metrics
function updateAllMetrics() {
  Object.values(hosts).forEach(host => {
    host.containers.forEach(container => {
      if (container.status === 'running') {
        updateContainerMetrics(container);
      }
    });
  });
}

// Format metric value for display
function formatMetricValue(metricId, value) {
  const metric = state.availableMetrics.find(m => m.id === metricId);
  if (!metric) return String(value);

  switch (metricId) {
    case 'cpu':
    case 'mem-pct':
    case 'cpup':
    case 'memp':
    case 'iop':
      return value.toFixed(1) + '%';
    case 'mem':
    case 'memf':
      return Math.round(value) + ' MB';
    case 'rx':
    case 'tx':
    case 'dskr':
    case 'dskw':
      return value.toFixed(1) + ' KB/s';
    case 'cpuf':
      return Math.round(value) + ' MHz';
    case 'iof':
      return Math.round(value) + ' IOPS';
    case 'up':
      return ''; // Uptime shown separately
    default:
      return String(value);
  }
}

// Get metric color class
function getMetricColorClass(metricId) {
  const metric = state.availableMetrics.find(m => m.id === metricId);
  return metric ? metric.color : 'cpu';
}

// Reset state to defaults
function resetState() {
  state.selectedMetrics = [...defaultState.selectedMetrics];
  state.controlsEnabled = defaultState.controlsEnabled;
  state.allowedActions = [...defaultState.allowedActions];
  state.confirmDangerous = defaultState.confirmDangerous;
  state.stripMode = defaultState.stripMode;
  state.containersPerRow = defaultState.containersPerRow;
  state.metricsPerRow = defaultState.metricsPerRow;
  notifyListeners();
}

// Export for use in other modules
window.DockerData = {
  hosts,
  state,
  getHosts,
  getHost,
  getContainer,
  getContainerCount,
  updateContainerMetrics,
  updateAllMetrics,
  generateHistory,
  formatMetricValue,
  getMetricColorClass,
  // State management
  subscribe,
  toggleMetric,
  setAllMetrics,
  isMetricSelected,
  setControlsEnabled,
  toggleAction,
  isActionAllowed,
  // URL-based state
  saveState,
  resetState,
  buildURLWithState,
  navigateWithState,
  updateNavigationLinks,
  SPARKLINE_POINTS
};

// Initialize navigation links when DOM is ready
if (document.readyState === 'loading') {
  document.addEventListener('DOMContentLoaded', () => {
    console.log('[DockerData] DOM ready, updating navigation links');
    updateNavigationLinks();
  });
} else {
  // DOM already loaded
  console.log('[DockerData] DOM already ready, updating navigation links');
  updateNavigationLinks();
}
