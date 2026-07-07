/**
 * Dashboard — Live Fleet Map, Polling, Toast Notifications
 * 
 * Production-quality dashboard with:
 * - Leaflet.js map with dark-styled tiles
 * - Drone markers color-coded by status
 * - No-fly zone polygons
 * - 3-second polling with error handling and retry
 * - Toast notification system
 * - Connection status indicator
 */

(function () {
    'use strict';

    // ── Constants ──
    const POLL_INTERVAL = 3000;
    const MAX_RETRIES = 3;
    let retryCount = 0;
    let pollTimer = null;

    // ── State ──
    const droneMarkers = {};
    let nfzLayers = [];
    let isFirstLoad = true;

    // ── Status Mappings ──
    const statusColors = {
        'Idle': '#3fb950',
        'InFlight': '#39d5ff',
        'Charging': '#e3b341',
        'Maintenance': '#f0883e'
    };

    // ═══════════════════════════════════════════
    // TOAST NOTIFICATION SYSTEM
    // ═══════════════════════════════════════════
    function ensureToastContainer() {
        let container = document.getElementById('toast-container');
        if (!container) {
            container = document.createElement('div');
            container.id = 'toast-container';
            container.className = 'toast-container';
            container.setAttribute('role', 'status');
            container.setAttribute('aria-live', 'polite');
            document.body.appendChild(container);
        }
        return container;
    }

    function showToast(message, type = 'info', duration = 4000) {
        const container = ensureToastContainer();
        const toast = document.createElement('div');
        toast.className = `toast toast-${type}`;
        toast.textContent = message;
        container.appendChild(toast);

        setTimeout(() => {
            toast.classList.add('removing');
            setTimeout(() => toast.remove(), 250);
        }, duration);
    }

    // Expose globally for Razor views
    window.showToast = showToast;

    // ═══════════════════════════════════════════
    // MAP INITIALIZATION
    // ═══════════════════════════════════════════
    const mapEl = document.getElementById('drone-map');
    if (!mapEl) return;

    const map = L.map('drone-map', {
        zoomControl: true,
        attributionControl: false
    }).setView([28.6139, 77.2090], 12);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 18
    }).addTo(map);

    // Dark-themed attribution
    L.control.attribution({
        prefix: false,
        position: 'bottomright'
    }).addAttribution('© <a href="https://openstreetmap.org" tabindex="-1">OSM</a>').addTo(map);

    // ═══════════════════════════════════════════
    // DRONE MARKER MANAGEMENT
    // ═══════════════════════════════════════════
    function createDroneIcon(drone) {
        const color = statusColors[drone.status] || '#8b949e';
        const emoji = drone.type === 'Delivery' ? '📦' : '📷';
        const isFlying = drone.status === 'InFlight';

        return L.divIcon({
            className: 'drone-map-marker',
            html: `<div style="
                position:relative; width:38px; height:38px;
                display:flex; align-items:center; justify-content:center;
                font-size:18px; cursor:pointer;
                transition: transform 0.2s ease;
            " onmouseover="this.style.transform='scale(1.2)'" onmouseout="this.style.transform='scale(1)'">
                ${emoji}
                <span style="
                    position:absolute; bottom:-3px; right:-3px;
                    width:10px; height:10px;
                    background:${color}; border-radius:50%;
                    border:2px solid #070a12;
                    ${isFlying ? 'box-shadow:0 0 6px ' + color + ';' : ''}
                "></span>
            </div>`,
            iconSize: [38, 38],
            iconAnchor: [19, 19],
            popupAnchor: [0, -19]
        });
    }

    function buildPopup(drone) {
        const batteryColor = drone.batteryPercent > 50 ? '#3fb950'
            : drone.batteryPercent > 20 ? '#e3b341' : '#f85149';

        return `<div style="min-width:200px;font-family:Inter,sans-serif;font-size:13px;color:#e6edf3;">
            <div style="font-size:14px;font-weight:700;margin-bottom:4px;">${drone.name}</div>
            <div style="color:#8b949e;font-size:11px;margin-bottom:8px;">${drone.type} Drone</div>
            <div style="display:flex;justify-content:space-between;margin-bottom:4px;">
                <span style="color:#8b949e;">Status</span>
                <span style="font-weight:600;">${drone.status}</span>
            </div>
            <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:4px;">
                <span style="color:#8b949e;">Battery</span>
                <span style="font-weight:600;color:${batteryColor};">${drone.batteryPercent.toFixed(0)}%</span>
            </div>
            <div style="height:4px;background:#161b22;border-radius:2px;margin-bottom:8px;">
                <div style="height:100%;width:${drone.batteryPercent}%;background:${batteryColor};border-radius:2px;transition:width 0.3s;"></div>
            </div>
            ${drone.currentMission
                ? `<div style="color:#58a6ff;font-size:12px;">🎯 ${drone.currentMission}</div>`
                : '<div style="color:#656d76;font-size:12px;">No active mission</div>'}
        </div>`;
    }

    function updateDroneMarkers(drones) {
        if (!Array.isArray(drones)) return;

        const activeIds = new Set();

        drones.forEach(drone => {
            if (!drone || typeof drone.id === 'undefined') return;
            activeIds.add(drone.id);

            const popup = buildPopup(drone);

            if (droneMarkers[drone.id]) {
                droneMarkers[drone.id].setLatLng([drone.lat, drone.lng]);
                droneMarkers[drone.id].setIcon(createDroneIcon(drone));
                droneMarkers[drone.id].getPopup().setContent(popup);
            } else {
                const marker = L.marker([drone.lat, drone.lng], {
                    icon: createDroneIcon(drone),
                    title: drone.name
                }).addTo(map).bindPopup(popup);
                droneMarkers[drone.id] = marker;
            }
        });

        // Remove stale markers
        Object.keys(droneMarkers).forEach(id => {
            if (!activeIds.has(parseInt(id))) {
                map.removeLayer(droneMarkers[id]);
                delete droneMarkers[id];
            }
        });

        // Fit bounds on first load
        if (isFirstLoad && drones.length > 0) {
            const coords = drones.map(d => [d.lat, d.lng]);
            map.fitBounds(coords, { padding: [40, 40], maxZoom: 13 });
            isFirstLoad = false;
        }
    }

    // ═══════════════════════════════════════════
    // NO-FLY ZONE RENDERING
    // ═══════════════════════════════════════════
    function renderNoFlyZones(zones) {
        if (!Array.isArray(zones)) return;

        nfzLayers.forEach(layer => map.removeLayer(layer));
        nfzLayers = [];

        zones.forEach(zone => {
            if (!zone.coordinates || zone.coordinates.length < 3) return;

            const polygon = L.polygon(zone.coordinates, {
                color: '#f85149',
                fillColor: '#f85149',
                fillOpacity: 0.1,
                weight: 2,
                dashArray: '6,4'
            }).addTo(map);

            polygon.bindPopup(`<div style="font-family:Inter,sans-serif;">
                <strong style="color:#f85149;">🚫 ${zone.name}</strong><br/>
                <span style="color:#8b949e;font-size:12px;">Restricted Airspace</span>
            </div>`);
            nfzLayers.push(polygon);
        });
    }

    // ═══════════════════════════════════════════
    // STAT CARD UPDATES (with animation)
    // ═══════════════════════════════════════════
    function updateStats(data) {
        if (!data) return;

        const update = (id, val) => {
            const el = document.getElementById(id);
            if (!el) return;
            const current = el.textContent;
            if (current !== String(val)) {
                el.textContent = val;
                el.style.transform = 'scale(1.12)';
                setTimeout(() => { el.style.transform = 'scale(1)'; }, 200);
            }
        };

        update('stat-total', data.totalDrones ?? 0);
        update('stat-idle', data.idleDrones ?? 0);
        update('stat-inflight', data.inFlightDrones ?? 0);
        update('stat-charging', data.chargingDrones ?? 0);
        update('stat-maintenance', data.maintenanceDrones ?? 0);
    }

    // ═══════════════════════════════════════════
    // ACTIVE MISSIONS TABLE
    // ═══════════════════════════════════════════
    function updateMissionsTable(missions) {
        const container = document.getElementById('active-missions-table');
        if (!container) return;

        if (!Array.isArray(missions) || missions.length === 0) {
            container.innerHTML = `
                <div class="empty-state">
                    <div class="empty-state-icon">🎯</div>
                    <h3>No Active Missions</h3>
                    <p>All missions are complete or none have been started yet.</p>
                    <a href="/Missions/Create" class="btn btn-primary btn-sm">+ Plan New Mission</a>
                </div>`;
            return;
        }

        container.innerHTML = `
            <table class="data-table" role="table">
                <thead>
                    <tr><th scope="col">Mission</th><th scope="col">Drone</th><th scope="col">Status</th><th scope="col">Progress</th></tr>
                </thead>
                <tbody>
                    ${missions.map(m => `
                        <tr>
                            <td><a href="/Missions/Details/${m.id}" class="link">${m.name}</a></td>
                            <td>${m.droneName || 'Unassigned'}</td>
                            <td><span class="status-badge status-${(m.status || '').toLowerCase()}">${m.status}</span></td>
                            <td>
                                <div class="progress-bar-container">
                                    <div class="progress-bar-fill" style="width:${m.progressPercent}%"></div>
                                    <span class="progress-text">${m.progressPercent}%</span>
                                </div>
                            </td>
                        </tr>
                    `).join('')}
                </tbody>
            </table>`;
    }

    // ═══════════════════════════════════════════
    // CONNECTION STATUS
    // ═══════════════════════════════════════════
    function updateConnectionStatus(connected) {
        const indicator = document.getElementById('live-indicator');
        if (!indicator) return;

        if (connected) {
            indicator.innerHTML = '<span class="live-dot"></span> LIVE';
            indicator.style.color = '';
            indicator.style.borderColor = '';
            indicator.style.background = '';
        } else {
            indicator.innerHTML = '⚠️ OFFLINE';
            indicator.style.color = 'var(--accent-red)';
            indicator.style.borderColor = 'rgba(248,81,73,0.15)';
            indicator.style.background = 'rgba(248,81,73,0.08)';
        }
    }

    // ═══════════════════════════════════════════
    // POLLING ENGINE
    // ═══════════════════════════════════════════
    async function pollDashboard() {
        try {
            const response = await fetch('/api/dashboard/live');
            if (!response.ok) throw new Error(`HTTP ${response.status}`);
            const data = await response.json();

            updateDroneMarkers(data.dronePositions || []);
            updateStats(data);
            updateMissionsTable(data.activeMissions || []);

            // Render NFZ only once
            if (nfzLayers.length === 0 && data.noFlyZones && data.noFlyZones.length > 0) {
                renderNoFlyZones(data.noFlyZones);
            }

            updateConnectionStatus(true);
            retryCount = 0;
        } catch (err) {
            retryCount++;
            console.warn(`Dashboard poll error (attempt ${retryCount}):`, err.message);

            if (retryCount >= MAX_RETRIES) {
                updateConnectionStatus(false);
            }
        }
    }

    // ═══════════════════════════════════════════
    // INITIALIZATION
    // ═══════════════════════════════════════════
    if (typeof initialData !== 'undefined' && initialData) {
        updateDroneMarkers(initialData.dronePositions || []);
        renderNoFlyZones(initialData.noFlyZones || []);
    }

    // Inject pulse animation CSS
    const style = document.createElement('style');
    style.textContent = `
        @keyframes pulse-marker {
            0%, 100% { box-shadow: 0 0 0 0 rgba(57,213,255,0.4); }
            50% { box-shadow: 0 0 0 6px rgba(57,213,255,0); }
        }
        .drone-map-marker { background: none !important; border: none !important; }
    `;
    document.head.appendChild(style);

    // Start polling
    pollTimer = setInterval(pollDashboard, POLL_INTERVAL);

    // Cleanup on page unload
    window.addEventListener('beforeunload', () => {
        if (pollTimer) clearInterval(pollTimer);
    });

})();
