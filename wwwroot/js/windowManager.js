// =========================================================
// Enhanced JavaScript Interop for Blazor Desktop & Mobile
// ---------------------------------------------------------
// Features:
// • Window position & z-index management
// • Persistent state (localStorage)
// • Global mouse tracking for drag/resize
// • ResizeObserver-based auto-sizing
// • Mobile gesture & sidebar support
// • Optimized performance & safe cleanup
// =========================================================

window.windowManager = (function () {

    // ==========================
    // Constants and Config
    // ==========================
    const MIN_WIDTH = 400;
    const MIN_HEIGHT = 300;
    const PADDING = 30;
    const TITLE_BAR_HEIGHT = 60;
    const ZINDEX_BASE = 1000;
    const MOBILE_BREAKPOINT = 767;
    const DEBUG = false;

    // ==========================
    // Internal State
    // ==========================
    let _dotNetRef = null;
    let _activeRef = null;
    let _resizeObserver = null;
    let _observedWindows = new Map();
    let _windows = new Set();
    let _mouseHandlersAttached = false;
    let _throttleTimer = 0;
    let _mobileTouchHandlers = null;
    let _zCounter = ZINDEX_BASE;
    let _saveQueue = {};
    let _saveTimer = null;

    // ==========================
    // Utility
    // ==========================
    function log(msg, ...args) {
        if (DEBUG) console.log(`[WindowManager] ${msg}`, ...args);
    }

    function safeInvoke(ref, method, ...args) {
        if (ref && typeof ref.invokeMethodAsync === "function") {
            try {
                ref.invokeMethodAsync(method, ...args);
            } catch (err) {
                console.warn("Interop call failed:", err);
            }
        }
    }

    function throttle(fn, limit = 16) {
        return function (...args) {
            const now = Date.now();
            if (now - _throttleTimer > limit) {
                _throttleTimer = now;
                fn(...args);
            }
        };
    }

    // ==========================
    // State Persistence
    // ==========================
    function saveWindowState(windowId, left, top, width, height, zIndex, isMaximized, isMinimized) {
        
        const state = { left, top, width, height, zIndex, isMaximized: !!isMaximized, isMinimized: !!isMinimized };
        _saveQueue[windowId] = state;

        clearTimeout(_saveTimer);
        _saveTimer = setTimeout(() => {
            for (let id in _saveQueue) {
                localStorage.setItem("window_" + id, JSON.stringify(_saveQueue[id]));
            }
            _saveQueue = {};
        }, 800);
    }

    function loadWindowState(windowId) {
        const json = localStorage.getItem("window_" + windowId);
        return json ? JSON.parse(json) : null;
    }

    function clearWindowState(windowId) {
        localStorage.removeItem("window_" + windowId);
    }

    // ==========================
    // Z-Index Management
    // ==========================
    function getMaxZIndex() {
        let maxZ = ZINDEX_BASE;
        _windows.forEach(id => {
            const el = document.getElementById(id);
            if (el) {
                const z = parseInt(window.getComputedStyle(el).zIndex);
                if (!isNaN(z) && z > maxZ) maxZ = z;
            }
        });
        return maxZ;
    }

    function bringToFront(elementId) {
        const element = document.getElementById(elementId);
        if (!element) return;
        const newZ = ++_zCounter;
        element.style.zIndex = newZ;
        return newZ;
    }

    // ==========================
    // Workspace / Bounds
    // ==========================
    function getWorkspaceBounds() {
        const el = document.querySelector(".desktop-workspace");
        if (el) {
            const rect = el.getBoundingClientRect();
            return { width: rect.width, height: rect.height };
        }
        return { width: window.innerWidth, height: window.innerHeight };
    }

    // ==========================
    // Blazor Mouse Interop
    // ==========================
    function registerDotNetRef(dotNetRef) {
        _dotNetRef = dotNetRef;

        if (_mouseHandlersAttached) return;

        const handleMove = throttle(e => {
            const ref = _activeRef || _dotNetRef;
            safeInvoke(ref, "HandleMouseMove", e.clientX, e.clientY);
        });

        const handleUp = () => {
            const ref = _activeRef || _dotNetRef;
            safeInvoke(ref, "HandleMouseUp");
        };

        document.addEventListener("mousemove", handleMove);
        document.addEventListener("mouseup", handleUp);

        _mouseHandlersAttached = true;
    }

    function setActiveRef(dotNetRef) { _activeRef = dotNetRef; }
    function clearActiveRef() { _activeRef = null; }
    function unregisterDotNetRef() { _dotNetRef = null; _activeRef = null; }

    // ==========================
    // Window Manager State
    // ==========================
    function saveWindowManagerState(windowsData) {
        localStorage.setItem("windowManager_state", JSON.stringify(windowsData));
    }
    function loadWindowManagerState() {
        const json = localStorage.getItem("windowManager_state");
        return json ? JSON.parse(json) : null;
    }
    function clearWindowManagerState() {
        localStorage.removeItem("windowManager_state");
    }

    // ==========================
    // Auto-Size Logic (ResizeObserver)
    // ==========================
    function initializeAutoSizing(dotNetHelper) {
        
        if (_resizeObserver) return;
        _resizeObserver = new ResizeObserver(entries => {
            for (let entry of entries) {
                const windowId = entry.target.getAttribute("data-window-id");
                if (!windowId || !_observedWindows.has(windowId)) continue;
                const info = _observedWindows.get(windowId);
                if (!info.autoSize || info.manualResize) continue;

                const contentRect = entry.contentRect;
                const newWidth = Math.max(MIN_WIDTH, Math.min(contentRect.width + PADDING, window.innerWidth * 0.9));
                const newHeight = Math.max(MIN_HEIGHT, Math.min(contentRect.height + PADDING + TITLE_BAR_HEIGHT, window.innerHeight * 0.9));

                safeInvoke(dotNetHelper, "OnWindowContentResized", { windowId, width: newWidth, height: newHeight });
            }
        });
    }

    // Backward-compatible initializer using window/content IDs
    function initializeAutoSize(windowId, contentId) {
        if (!_resizeObserver) {
            initializeAutoSizing(_dotNetRef);
        }
        const content = document.getElementById(contentId);
        if (content) {
            content.setAttribute("data-window-id", windowId);
            _observedWindows.set(windowId, { autoSize: true, manualResize: false });
            _resizeObserver.observe(content);
        }
    }

    function observeWindowContent(windowId, autoSize = true, manualResize = false) {
        const content = document.querySelector(`[data-window-id="${windowId}"] .window-content`);
        if (content && _resizeObserver) {
            _observedWindows.set(windowId, { autoSize, manualResize });
            content.setAttribute("data-window-id", windowId);
            _resizeObserver.observe(content);
        }
    }

    function unobserveWindowContent(windowId) {
        const content = document.querySelector(`[data-window-id="${windowId}"] .window-content`);
        if (content && _resizeObserver) {
            _resizeObserver.unobserve(content);
            _observedWindows.delete(windowId);
        }
    }

    function updateWindowAutoSize(windowId, autoSize, manualResize) {
        if (_observedWindows.has(windowId)) {
            _observedWindows.set(windowId, { autoSize, manualResize });
        }
    }

    function measureContentSize(windowId) {
        
        const content = document.querySelector(`[data-window-id="${windowId}"] .window-content`);
        if (!content) return null;
        const rect = content.getBoundingClientRect();
        return {
            width: Math.max(MIN_WIDTH, Math.min(rect.width + PADDING, window.innerWidth * 0.9)),
            height: Math.max(MIN_HEIGHT, Math.min(rect.height + PADDING + TITLE_BAR_HEIGHT, window.innerHeight * 0.9))
        };
    }

    // Measure content size by element id (compat)
    function measureContentSizeById(contentId) {
        const content = document.getElementById(contentId);
        if (!content) return null;
        const rect = content.getBoundingClientRect();
        const w = Math.max(content.scrollWidth, rect.width);
        const h = Math.max(content.scrollHeight, rect.height);
        return {
            width: Math.max(MIN_WIDTH, Math.min(w + PADDING, window.innerWidth * 0.9)),
            height: Math.max(MIN_HEIGHT, Math.min(h + PADDING + TITLE_BAR_HEIGHT, window.innerHeight * 0.9))
        };
    }

    function applyWindowSize(windowId, width, height) {
        const win = document.getElementById(windowId);
        if (!win) return;

        win.classList.add("window-auto");
        win.style.width = width + "px";
        win.style.height = height + "px";

        const rect = win.getBoundingClientRect();
        const maxLeft = window.innerWidth - width;
        const maxTop = window.innerHeight - height;

        if (rect.left > maxLeft) win.style.left = Math.max(0, maxLeft) + "px";
        if (rect.top > maxTop) win.style.top = Math.max(0, maxTop) + "px";
    }

    function disposeAutoSizing() {
        if (_resizeObserver) _resizeObserver.disconnect();
        _resizeObserver = null;
        _observedWindows.clear();
    }

    // ==========================
    // Mobile Features
    // ==========================
    function isMobileDevice() { return window.innerWidth <= MOBILE_BREAKPOINT; }

    function toggleMobileSidebar(isOpen) {
        const sidebar = document.querySelector("#main-sidebar") || document.querySelector(".sidebar");
        const overlay = document.querySelector(".mobile-overlay");
        if (sidebar) sidebar.classList.toggle("mobile-open", !!isOpen);
        if (overlay) overlay.classList.toggle("active", !!isOpen);
    }

    function initializeMobileTouch(dotNetRef) {
        if (!isMobileDevice()) return;

        let startX = 0, startY = 0, startTime = 0;
        const minDist = 50, maxTime = 300;

        const onStart = e => {
            startX = e.touches[0].clientX;
            startY = e.touches[0].clientY;
            startTime = Date.now();
        };

        const onEnd = e => {
            const endX = e.changedTouches[0].clientX;
            const endY = e.changedTouches[0].clientY;
            const deltaX = endX - startX, deltaY = endY - startY, deltaTime = Date.now() - startTime;

            if (Math.abs(deltaX) > Math.abs(deltaY) && Math.abs(deltaX) > minDist && deltaTime < maxTime) {
                if (deltaX > 0) safeInvoke(dotNetRef, "NavigateToPreviousWindow");
                else safeInvoke(dotNetRef, "NavigateToNextWindow");
            }
        };

        document.querySelectorAll(".window-content").forEach(c => {
            c.addEventListener("touchstart", onStart, { passive: true });
            c.addEventListener("touchend", onEnd, { passive: true });
        });

        _mobileTouchHandlers = { onStart, onEnd };
    }

    function disposeMobileTouch() {
        if (!_mobileTouchHandlers) return;
        document.querySelectorAll(".window-content").forEach(c => {
            c.removeEventListener("touchstart", _mobileTouchHandlers.onStart);
            c.removeEventListener("touchend", _mobileTouchHandlers.onEnd);
        });
        _mobileTouchHandlers = null;
    }

    function optimizeMobilePerformance() {
        if (!isMobileDevice()) return;
        const style = document.createElement("style");
        style.textContent = `
            @media (max-width: ${MOBILE_BREAKPOINT}px) {
                * { -webkit-transform: translate3d(0,0,0); transform: translate3d(0,0,0); }
                .floating-window, .sidebar { will-change: transform; }
            }
        `;
        document.head.appendChild(style);
    }

    function switchMobileWindow(windowId) {
        if (!isMobileDevice()) return;
        
        const all = document.querySelectorAll(".floating-window");
        const target = document.getElementById(windowId);
        if (!target) return;
        
        // Hide all other windows using visibility/opacity
        all.forEach(w => {
            if (w.id !== windowId) {
                w.classList.remove("active");
                w.style.visibility = "hidden";
                w.style.opacity = "0";
                w.style.pointerEvents = "none";
            }
        });
        
        // Show and activate target window
        target.classList.add("active");
        target.classList.remove("minimized"); // Ensure minimized class is removed
        target.style.visibility = "visible";
        target.style.opacity = "1";
        target.style.pointerEvents = "auto";
        
        // Force reflow for smooth transition
        target.offsetHeight;
    }

    function initializeMobile(dotNetRef) {
        if (!isMobileDevice()) return;
        initializeMobileTouch(dotNetRef);
        optimizeMobilePerformance();

        const setVH = () => {
            const vh = window.innerHeight * 0.01;
            document.documentElement.style.setProperty("--vh", `${vh}px`);
        };
        setVH();
        window.addEventListener("resize", setVH);
        window.addEventListener("orientationchange", setVH);
    }

    // Dispatch a resize event to trigger component recalculation
    function triggerResize() {
        window.dispatchEvent(new Event('resize'));
    }

    // ==========================
    // Cleanup
    // ==========================
    function dispose() {
        disposeAutoSizing();
        disposeMobileTouch();
        document.removeEventListener("mousemove", null);
        document.removeEventListener("mouseup", null);
        _windows.clear();
        _mouseHandlersAttached = false;
        _dotNetRef = null;
        _activeRef = null;
    }
    // ==========================
    // Window Management
    // ==========================
    function restoreWindow(windowId) {
        const win = document.getElementById(windowId);
        if (!win) return;

        // 1. Remove the minimized state
        win.classList.remove('minimized');

        // 2. Ensure it is the active window
        // Deactivate all other windows
        document.querySelectorAll('.floating-window.active').forEach(w => {
            w.classList.remove('active');
        });
        // Activate the restored window
        win.classList.add('active');

        // 3. Bring to front (if z-index is managed)
        bringToFront(windowId);

        // 4. Handle mobile-specific visibility (if applicable)
        if (isMobileDevice()) {
            document.querySelectorAll(".floating-window").forEach(w => {
                if (w.id !== windowId) {
                    w.style.display = "none";
                } else {
                    w.style.display = "block";
                }
            });
        }
    }


    // ==========================
    // Public API
    // ==========================
        return {
            version: "2.1.0",
        saveWindowState, loadWindowState, clearWindowState,
        getMaxZIndex, bringToFront, getWorkspaceBounds,
        registerDotNetRef, setActiveRef, clearActiveRef, unregisterDotNetRef,
        saveWindowManagerState, loadWindowManagerState, clearWindowManagerState,
        initializeAutoSizing, initializeAutoSize, observeWindowContent, unobserveWindowContent, updateWindowAutoSize,
        measureContentSize, measureContentSizeById, applyWindowSize, disposeAutoSizing,
        isMobileDevice, toggleMobileSidebar, initializeMobileTouch, disposeMobileTouch,
        optimizeMobilePerformance, switchMobileWindow, initializeMobile, triggerResize,
        dispose
    };

})();
