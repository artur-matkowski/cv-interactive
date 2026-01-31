/**
 * Sparkline Rendering Module
 * Canvas/SVG-based sparkline charts for metrics visualization
 */

const Sparklines = (function() {
  // Default configuration
  const defaults = {
    width: 100,
    height: 24,
    lineWidth: 1.5,
    fillOpacity: 0.15,
    animate: true,
    smoothing: 0.2
  };

  // Metric color mapping
  const colors = {
    cpu: '#5794f2',
    memory: '#73bf69',
    'network-rx': '#ff9830',
    'network-tx': '#f2495c',
    disk: '#8a6bc1'
  };

  /**
   * Generate SVG path data for a smooth curve
   * Uses Catmull-Rom to Bezier conversion for smooth curves
   */
  function generatePath(data, width, height, padding = 2) {
    if (!data || data.length < 2) return '';

    const min = Math.min(0, Math.min(...data));
    const max = Math.max(...data) * 1.1 || 1;
    const range = max - min || 1;

    const points = data.map((val, i) => ({
      x: padding + (i / (data.length - 1)) * (width - padding * 2),
      y: padding + (1 - (val - min) / range) * (height - padding * 2)
    }));

    // Generate smooth bezier curve
    let path = `M ${points[0].x} ${points[0].y}`;

    for (let i = 1; i < points.length; i++) {
      const prev = points[i - 1];
      const curr = points[i];
      const cpX = (prev.x + curr.x) / 2;
      path += ` C ${cpX} ${prev.y}, ${cpX} ${curr.y}, ${curr.x} ${curr.y}`;
    }

    return path;
  }

  /**
   * Generate fill path (closes the area under the line)
   */
  function generateFillPath(linePath, width, height, padding = 2) {
    return `${linePath} L ${width - padding} ${height - padding} L ${padding} ${height - padding} Z`;
  }

  /**
   * Create SVG sparkline element
   */
  function createSVG(data, options = {}) {
    const opts = { ...defaults, ...options };
    const { width, height, lineWidth, fillOpacity } = opts;
    const color = opts.color || colors[opts.metric] || colors.cpu;

    const linePath = generatePath(data, width, height);
    if (!linePath) return '';

    const fillPath = generateFillPath(linePath, width, height);

    return `
      <svg viewBox="0 0 ${width} ${height}" preserveAspectRatio="none" class="sparkline-svg">
        <defs>
          <linearGradient id="grad-${opts.id || 'default'}" x1="0%" y1="0%" x2="0%" y2="100%">
            <stop offset="0%" style="stop-color:${color};stop-opacity:${fillOpacity}" />
            <stop offset="100%" style="stop-color:${color};stop-opacity:0" />
          </linearGradient>
        </defs>
        <path class="sparkline-fill" d="${fillPath}" fill="url(#grad-${opts.id || 'default'})" />
        <path class="sparkline-line" d="${linePath}" fill="none" stroke="${color}" stroke-width="${lineWidth}" stroke-linecap="round" stroke-linejoin="round" />
      </svg>
    `;
  }

  /**
   * Create dual-line sparkline (for network RX/TX)
   */
  function createDualSVG(dataRx, dataTx, options = {}) {
    const opts = { ...defaults, ...options };
    const { width, height, lineWidth } = opts;

    const allData = [...dataRx, ...dataTx];
    const min = Math.min(0, Math.min(...allData));
    const max = Math.max(...allData) * 1.1 || 1;

    // Generate paths with shared scale
    const generatePathShared = (data) => {
      if (!data || data.length < 2) return '';
      const range = max - min || 1;
      const padding = 2;

      const points = data.map((val, i) => ({
        x: padding + (i / (data.length - 1)) * (width - padding * 2),
        y: padding + (1 - (val - min) / range) * (height - padding * 2)
      }));

      let path = `M ${points[0].x} ${points[0].y}`;
      for (let i = 1; i < points.length; i++) {
        const prev = points[i - 1];
        const curr = points[i];
        const cpX = (prev.x + curr.x) / 2;
        path += ` C ${cpX} ${prev.y}, ${cpX} ${curr.y}, ${curr.x} ${curr.y}`;
      }
      return path;
    };

    const rxPath = generatePathShared(dataRx);
    const txPath = generatePathShared(dataTx);

    return `
      <svg viewBox="0 0 ${width} ${height}" preserveAspectRatio="none" class="sparkline-svg dual">
        <path class="sparkline-line rx" d="${rxPath}" fill="none" stroke="${colors['network-rx']}" stroke-width="${lineWidth}" stroke-linecap="round" stroke-linejoin="round" />
        <path class="sparkline-line tx" d="${txPath}" fill="none" stroke="${colors['network-tx']}" stroke-width="${lineWidth}" stroke-linecap="round" stroke-linejoin="round" />
      </svg>
    `;
  }

  /**
   * Render sparkline to a DOM element
   */
  function render(element, data, options = {}) {
    if (!element) return;

    const rect = element.getBoundingClientRect();
    const opts = {
      ...options,
      width: options.width || rect.width || defaults.width,
      height: options.height || rect.height || defaults.height,
      id: options.id || element.dataset.container || Math.random().toString(36).substr(2, 9)
    };

    element.innerHTML = createSVG(data, opts);
  }

  /**
   * Render dual sparkline to a DOM element
   */
  function renderDual(element, dataRx, dataTx, options = {}) {
    if (!element) return;

    const rect = element.getBoundingClientRect();
    const opts = {
      ...options,
      width: options.width || rect.width || defaults.width,
      height: options.height || rect.height || defaults.height
    };

    element.innerHTML = createDualSVG(dataRx, dataTx, opts);
  }

  /**
   * Initialize all sparklines in a container
   */
  function initAll(container = document) {
    // Wall sparklines (larger)
    container.querySelectorAll('.sparkline[data-type="wall"]').forEach(el => {
      const metric = el.dataset.metric;
      const wallStats = window.DockerData?.calculateWallStats();

      if (wallStats) {
        const historyKey = metric.replace('-', '') + 'History';
        const data = wallStats[historyKey] || wallStats.cpuHistory;
        render(el, data, { metric, width: 200, height: 32 });
      }
    });

    // Container sparklines
    container.querySelectorAll('.metric-sparkline').forEach(el => {
      const metric = el.dataset.metric;
      const containerId = el.dataset.container;
      const containerData = window.DockerData?.getContainer(containerId);

      if (containerData) {
        if (metric === 'network') {
          renderDual(el, containerData.networkRxHistory, containerData.networkTxHistory);
        } else {
          const historyKey = metric + 'History';
          const data = containerData[historyKey];
          if (data) {
            render(el, data, { metric });
          }
        }
      }
    });
  }

  /**
   * Update all sparklines with new data
   */
  function updateAll(container = document) {
    // Update wall sparklines
    container.querySelectorAll('.sparkline[data-type="wall"]').forEach(el => {
      const metric = el.dataset.metric;
      const wallStats = window.DockerData?.calculateWallStats();

      if (wallStats) {
        const historyKey = metric.replace('-', '') + 'History';
        const data = wallStats[historyKey] || wallStats.cpuHistory;
        render(el, data, { metric, width: 200, height: 32 });

        // Update value display
        const card = el.closest('.wall-card');
        if (card) {
          const valueEl = card.querySelector('.wall-card-value');
          if (valueEl) {
            let value;
            switch (metric) {
              case 'cpu':
                value = wallStats.cpu.toFixed(1) + '%';
                break;
              case 'memory':
                value = Math.round(wallStats.memory) + ' MB';
                break;
              case 'network-rx':
                value = window.DockerData.formatRate(wallStats.networkRx);
                break;
              case 'network-tx':
                value = window.DockerData.formatRate(wallStats.networkTx);
                break;
            }
            if (value) valueEl.textContent = value;
          }
        }
      }
    });

    // Update container sparklines
    container.querySelectorAll('.metric-sparkline').forEach(el => {
      const metric = el.dataset.metric;
      const containerId = el.dataset.container;
      const containerData = window.DockerData?.getContainer(containerId);

      if (containerData) {
        if (metric === 'network') {
          renderDual(el, containerData.networkRxHistory, containerData.networkTxHistory);
        } else {
          const historyKey = metric + 'History';
          const data = containerData[historyKey];
          if (data) {
            render(el, data, { metric });
          }
        }

        // Update value display
        const row = el.closest('.metric-row');
        if (row) {
          if (metric === 'cpu') {
            const valueEl = row.querySelector('.metric-value.cpu');
            if (valueEl) valueEl.textContent = containerData.cpu.toFixed(1) + '%';

            // Update progress bar if present
            const bar = row.querySelector('.metric-bar-fill.cpu');
            if (bar) bar.style.width = Math.min(containerData.cpu, 100) + '%';
          } else if (metric === 'memory') {
            const valueEl = row.querySelector('.metric-value.memory');
            if (valueEl) valueEl.textContent = Math.round(containerData.memory) + ' MB';

            // Update progress bar if present
            const bar = row.querySelector('.metric-bar-fill.memory');
            if (bar) {
              const pct = (containerData.memory / containerData.memoryLimit) * 100;
              bar.style.width = Math.min(pct, 100) + '%';
            }
          } else if (metric === 'network') {
            const rxEl = row.querySelector('.metric-value.network-rx');
            const txEl = row.querySelector('.metric-value.network-tx');
            if (rxEl) rxEl.textContent = containerData.networkRx.toFixed(1);
            if (txEl) txEl.textContent = containerData.networkTx.toFixed(1);
          }
        }
      }
    });
  }

  // Export public API
  return {
    render,
    renderDual,
    createSVG,
    createDualSVG,
    initAll,
    updateAll,
    colors,
    defaults
  };
})();

// Export for use in other modules
window.Sparklines = Sparklines;
