/**
 * Mission Create — Dynamic Waypoint Management & Route Preview
 * 
 * Production-quality mission creation with:
 * - Map click to add waypoints
 * - Inline coordinate editing with live preview
 * - Haversine distance estimation
 * - Form validation with toast notifications
 * - Loading state on submission
 * - Keyboard accessible controls
 */

(function () {
    'use strict';

    let missionMap;
    let waypointMarkers = [];
    let routeLine = null;
    let waypointCount = 0;

    // ═══════════════════════════════════════════
    // MAP INITIALIZATION
    // ═══════════════════════════════════════════
    document.addEventListener('DOMContentLoaded', function () {
        const mapEl = document.getElementById('mission-map');
        if (!mapEl) return;

        missionMap = L.map('mission-map', {
            zoomControl: true,
            attributionControl: false
        }).setView([28.6139, 77.2090], 12);

        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 18
        }).addTo(missionMap);

        // Click to add waypoint
        missionMap.on('click', function (e) {
            addWaypoint(e.latlng.lat, e.latlng.lng);
            if (typeof window.showToast === 'function') {
                window.showToast(`Waypoint added at ${e.latlng.lat.toFixed(4)}, ${e.latlng.lng.toFixed(4)}`, 'success', 2000);
            }
        });

        // Add 2 initial empty waypoints
        addWaypoint();
        addWaypoint();
    });

    // ═══════════════════════════════════════════
    // WAYPOINT MANAGEMENT
    // ═══════════════════════════════════════════
    window.addWaypoint = function (lat, lng) {
        waypointCount++;
        const list = document.getElementById('waypoint-list');
        if (!list) return;

        const item = document.createElement('div');
        item.className = 'waypoint-item';
        item.dataset.index = waypointCount;
        item.setAttribute('role', 'group');
        item.setAttribute('aria-label', `Waypoint ${waypointCount}`);

        item.innerHTML = `
            <span class="waypoint-number" aria-hidden="true">${waypointCount}</span>
            <input type="number" class="form-input form-input-sm wp-lat" step="0.0001"
                   placeholder="Latitude" value="${lat ? lat.toFixed(4) : ''}"
                   oninput="updateMapPreview()" aria-label="Latitude" />
            <input type="number" class="form-input form-input-sm wp-lng" step="0.0001"
                   placeholder="Longitude" value="${lng ? lng.toFixed(4) : ''}"
                   oninput="updateMapPreview()" aria-label="Longitude" />
            <label style="font-size:0.75rem;display:flex;align-items:center;gap:4px;cursor:pointer;white-space:nowrap;">
                <input type="checkbox" class="wp-delivery" aria-label="Delivery point" /> 📦 Delivery
            </label>
            <button type="button" class="waypoint-remove" onclick="removeWaypoint(this)"
                    aria-label="Remove waypoint ${waypointCount}" title="Remove waypoint">✕</button>
        `;

        list.appendChild(item);
        updateMapPreview();

        // Focus the latitude input of the new waypoint
        const latInput = item.querySelector('.wp-lat');
        if (latInput && lat) latInput.focus();
    };

    window.removeWaypoint = function (btn) {
        const item = btn.closest('.waypoint-item');
        if (item) {
            item.style.opacity = '0';
            item.style.transform = 'translateX(-20px)';
            setTimeout(() => {
                item.remove();
                renumberWaypoints();
                updateMapPreview();
            }, 150);
        }
    };

    function renumberWaypoints() {
        const items = document.querySelectorAll('.waypoint-item');
        items.forEach((item, i) => {
            const num = item.querySelector('.waypoint-number');
            if (num) num.textContent = i + 1;
            item.setAttribute('aria-label', `Waypoint ${i + 1}`);
        });
        waypointCount = items.length;
    }

    // ═══════════════════════════════════════════
    // MAP PREVIEW
    // ═══════════════════════════════════════════
    window.updateMapPreview = function () {
        if (!missionMap) return;

        // Clear
        waypointMarkers.forEach(m => missionMap.removeLayer(m));
        waypointMarkers = [];
        if (routeLine) { missionMap.removeLayer(routeLine); routeLine = null; }

        const waypoints = getWaypointsFromForm();
        const valid = waypoints.filter(w => !isNaN(w.lat) && !isNaN(w.lng));

        const preview = document.getElementById('route-preview');

        if (valid.length === 0) {
            if (preview) preview.style.display = 'none';
            return;
        }

        // Markers
        valid.forEach((wp, i) => {
            const color = wp.isDeliveryPoint ? '#e3b341' : '#58a6ff';
            const icon = L.divIcon({
                className: 'waypoint-marker',
                html: `<div style="background:${color};color:#fff;width:26px;height:26px;border-radius:50%;
                    display:flex;align-items:center;justify-content:center;
                    font-size:11px;font-weight:700;border:2px solid rgba(255,255,255,0.9);
                    box-shadow:0 2px 8px rgba(0,0,0,0.4);">${i + 1}</div>`,
                iconSize: [26, 26],
                iconAnchor: [13, 13]
            });
            const marker = L.marker([wp.lat, wp.lng], { icon }).addTo(missionMap);
            waypointMarkers.push(marker);
        });

        // Route line
        if (valid.length >= 2) {
            const coords = valid.map(w => [w.lat, w.lng]);
            routeLine = L.polyline(coords, {
                color: '#58a6ff',
                weight: 2.5,
                dashArray: '8,5',
                opacity: 0.75
            }).addTo(missionMap);
            missionMap.fitBounds(routeLine.getBounds().pad(0.15));
        }

        // Distance
        let totalDist = 0;
        for (let i = 0; i < valid.length - 1; i++) {
            totalDist += haversine(valid[i].lat, valid[i].lng, valid[i + 1].lat, valid[i + 1].lng);
        }

        if (preview) {
            preview.style.display = 'block';
            const distEl = document.getElementById('estimated-distance');
            const countEl = document.getElementById('waypoint-count');
            if (distEl) distEl.textContent = totalDist.toFixed(2);
            if (countEl) countEl.textContent = valid.length;
        }
    };

    function getWaypointsFromForm() {
        return Array.from(document.querySelectorAll('.waypoint-item')).map(item => ({
            lat: parseFloat(item.querySelector('.wp-lat')?.value),
            lng: parseFloat(item.querySelector('.wp-lng')?.value),
            isDeliveryPoint: item.querySelector('.wp-delivery')?.checked ?? false
        }));
    }

    function haversine(lat1, lng1, lat2, lng2) {
        const R = 6371;
        const dLat = (lat2 - lat1) * Math.PI / 180;
        const dLng = (lng2 - lng1) * Math.PI / 180;
        const a = Math.sin(dLat / 2) ** 2 +
            Math.cos(lat1 * Math.PI / 180) * Math.cos(lat2 * Math.PI / 180) *
            Math.sin(dLng / 2) ** 2;
        return R * 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));
    }

    // ═══════════════════════════════════════════
    // DRONE SELECTION TOGGLE
    // ═══════════════════════════════════════════
    window.toggleDroneSelect = function () {
        const manual = document.querySelector('input[name="autoAssign"][value="false"]');
        const group = document.getElementById('drone-select-group');
        if (group) {
            group.style.display = manual && manual.checked ? 'flex' : 'none';
        }
    };

    // ═══════════════════════════════════════════
    // FORM SUBMISSION
    // ═══════════════════════════════════════════
    const form = document.getElementById('mission-form');
    if (form) {
        form.addEventListener('submit', function (e) {
            const waypoints = getWaypointsFromForm().filter(w => !isNaN(w.lat) && !isNaN(w.lng));

            if (waypoints.length < 2) {
                e.preventDefault();
                if (typeof window.showToast === 'function') {
                    window.showToast('Please add at least 2 valid waypoints with coordinates.', 'error', 4000);
                }
                return;
            }

            const nameInput = document.getElementById('mission-name');
            if (nameInput && !nameInput.value.trim()) {
                e.preventDefault();
                nameInput.focus();
                if (typeof window.showToast === 'function') {
                    window.showToast('Please enter a mission name.', 'error', 3000);
                }
                return;
            }

            // Serialize waypoints
            const jsonField = document.getElementById('waypoints-json');
            if (jsonField) jsonField.value = JSON.stringify(waypoints);

            // Loading state
            const submitBtn = document.getElementById('submit-btn');
            if (submitBtn) {
                submitBtn.disabled = true;
                submitBtn.textContent = '⏳ Creating...';
                submitBtn.classList.add('loading');
            }
        });
    }

})();
