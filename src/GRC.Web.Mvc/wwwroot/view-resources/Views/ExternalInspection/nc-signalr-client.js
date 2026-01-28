/**
 * NC Communication SignalR Client for External Users
 *
 * ============================================
 * HOW TO ENABLE (Future Implementation)
 * ============================================
 *
 * 1. Include SignalR client library in _ExternalLayout.cshtml:
 *    <script src="https://cdnjs.cloudflare.com/ajax/libs/microsoft-signalr/6.0.0/signalr.min.js"></script>
 *
 * 2. Include this file in Index.cshtml:
 *    <script src="~/view-resources/Views/ExternalInspection/nc-signalr-client.js"></script>
 *
 * 3. Initialize in document ready:
 *    NcSignalRClient.init(inspectionId, ncId, accessToken);
 *
 * 4. Set up event handlers:
 *    NcSignalRClient.onMessageReceived = function(message) { ... };
 *    NcSignalRClient.onMessageDeleted = function(data) { ... };
 *    NcSignalRClient.onFileUploaded = function(fileInfo) { ... };
 *    NcSignalRClient.onFileStatusChanged = function(data) { ... };
 *
 * 5. Remove polling code when SignalR is enabled
 */

var NcSignalRClient = (function () {
    'use strict';

    var connection = null;
    var inspectionId = null;
    var ncId = null;
    var accessToken = null;
    var isConnected = false;
    var reconnectAttempts = 0;
    var maxReconnectAttempts = 5;

    // Event handlers (to be set by consuming code)
    var onMessageReceived = null;
    var onMessageDeleted = null;
    var onFileUploaded = null;
    var onFileStatusChanged = null;
    var onConnectionStateChanged = null;

    /**
     * Initialize the SignalR connection
     * @param {number} _inspectionId - The inspection ID
     * @param {string} _ncId - The NC ID (GUID)
     * @param {string} _accessToken - The access token for external user
     */
    function init(_inspectionId, _ncId, _accessToken) {
        inspectionId = _inspectionId;
        ncId = _ncId;
        accessToken = _accessToken;

        // Create connection to the NC Communication Hub
        connection = new signalR.HubConnectionBuilder()
            .withUrl("/signalr-nc")
            .withAutomaticReconnect([0, 2000, 5000, 10000, 30000]) // Retry intervals
            .configureLogging(signalR.LogLevel.Warning)
            .build();

        // Set up event handlers
        setupEventHandlers();

        // Start connection
        startConnection();
    }

    /**
     * Set up SignalR event handlers
     */
    function setupEventHandlers() {
        // Handle incoming messages
        connection.on("receiveNcMessage", function (message) {
            console.log("Received NC message:", message);
            if (onMessageReceived && typeof onMessageReceived === 'function') {
                onMessageReceived(message);
            }
        });

        // Handle message deletions
        connection.on("receiveNcMessageDeleted", function (data) {
            console.log("Received NC message deletion:", data);
            if (onMessageDeleted && typeof onMessageDeleted === 'function') {
                onMessageDeleted(data);
            }
        });

        // Handle file uploads
        connection.on("receiveNcFileUploaded", function (fileInfo) {
            console.log("Received NC file upload:", fileInfo);
            if (onFileUploaded && typeof onFileUploaded === 'function') {
                onFileUploaded(fileInfo);
            }
        });

        // Handle file status changes
        connection.on("receiveNcFileStatusChanged", function (data) {
            console.log("Received NC file status change:", data);
            if (onFileStatusChanged && typeof onFileStatusChanged === 'function') {
                onFileStatusChanged(data);
            }
        });

        // Handle reconnection
        connection.onreconnecting(function (error) {
            console.log("SignalR reconnecting...", error);
            isConnected = false;
            notifyConnectionStateChanged(false, "reconnecting");
        });

        connection.onreconnected(function (connectionId) {
            console.log("SignalR reconnected with ID:", connectionId);
            isConnected = true;
            reconnectAttempts = 0;
            // Rejoin the room after reconnection
            joinRoom();
            notifyConnectionStateChanged(true, "connected");
        });

        connection.onclose(function (error) {
            console.log("SignalR connection closed", error);
            isConnected = false;
            notifyConnectionStateChanged(false, "disconnected");

            // Try to reconnect manually if automatic reconnect failed
            if (reconnectAttempts < maxReconnectAttempts) {
                reconnectAttempts++;
                setTimeout(function () {
                    startConnection();
                }, 5000 * reconnectAttempts); // Exponential backoff
            }
        });
    }

    /**
     * Start the SignalR connection
     */
    function startConnection() {
        connection.start()
            .then(function () {
                console.log("SignalR connected to NC hub");
                isConnected = true;
                reconnectAttempts = 0;
                joinRoom();
                notifyConnectionStateChanged(true, "connected");
            })
            .catch(function (err) {
                console.error("SignalR connection error:", err);
                isConnected = false;
                notifyConnectionStateChanged(false, "error");

                // Retry connection
                if (reconnectAttempts < maxReconnectAttempts) {
                    reconnectAttempts++;
                    setTimeout(function () {
                        startConnection();
                    }, 5000 * reconnectAttempts);
                }
            });
    }

    /**
     * Join the NC room/group
     */
    function joinRoom() {
        if (connection && isConnected) {
            connection.invoke("JoinNcRoom", inspectionId, ncId, true, accessToken)
                .then(function () {
                    console.log("Joined NC room:", inspectionId, ncId);
                })
                .catch(function (err) {
                    console.error("Error joining NC room:", err);
                });
        }
    }

    /**
     * Leave the NC room/group
     */
    function leaveRoom() {
        if (connection && isConnected) {
            connection.invoke("LeaveNcRoom", inspectionId, ncId)
                .then(function () {
                    console.log("Left NC room:", inspectionId, ncId);
                })
                .catch(function (err) {
                    console.error("Error leaving NC room:", err);
                });
        }
    }

    /**
     * Stop the SignalR connection
     */
    function stop() {
        if (connection) {
            leaveRoom();
            connection.stop()
                .then(function () {
                    console.log("SignalR connection stopped");
                    isConnected = false;
                })
                .catch(function (err) {
                    console.error("Error stopping SignalR:", err);
                });
        }
    }

    /**
     * Notify connection state changed
     */
    function notifyConnectionStateChanged(connected, state) {
        if (onConnectionStateChanged && typeof onConnectionStateChanged === 'function') {
            onConnectionStateChanged(connected, state);
        }
    }

    /**
     * Check if connected
     */
    function getIsConnected() {
        return isConnected;
    }

    // Public API
    return {
        init: init,
        stop: stop,
        leaveRoom: leaveRoom,
        isConnected: getIsConnected,

        // Event handler setters
        set onMessageReceived(handler) { onMessageReceived = handler; },
        set onMessageDeleted(handler) { onMessageDeleted = handler; },
        set onFileUploaded(handler) { onFileUploaded = handler; },
        set onFileStatusChanged(handler) { onFileStatusChanged = handler; },
        set onConnectionStateChanged(handler) { onConnectionStateChanged = handler; }
    };
})();


/**
 * ============================================
 * EXAMPLE USAGE IN EXTERNAL PORTAL
 * ============================================
 *
 * // In Index.cshtml @section Scripts:
 *
 * // Initialize SignalR client
 * NcSignalRClient.init(inspectionId, ncId, accessToken);
 *
 * // Handle new messages
 * NcSignalRClient.onMessageReceived = function(message) {
 *     // Add message to chat - can append without full reload
 *     appendMessageToChat(message);
 * };
 *
 * // Handle message deletions
 * NcSignalRClient.onMessageDeleted = function(data) {
 *     // Remove message from chat
 *     $('#msg-' + data.messageId).fadeOut(300, function() {
 *         $(this).remove();
 *     });
 * };
 *
 * // Handle file uploads
 * NcSignalRClient.onFileUploaded = function(fileInfo) {
 *     // Add file to list without full reload
 *     appendFileToList(fileInfo);
 * };
 *
 * // Handle file status changes
 * NcSignalRClient.onFileStatusChanged = function(data) {
 *     // Update file status badge
 *     updateFileStatus(data.fileId, data.status);
 * };
 *
 * // Handle connection state changes (optional)
 * NcSignalRClient.onConnectionStateChanged = function(connected, state) {
 *     if (connected) {
 *         console.log('Real-time connection established');
 *     } else {
 *         console.log('Connection state:', state);
 *         // Could show a reconnecting indicator
 *     }
 * };
 *
 * // Clean up when leaving page
 * $(window).on('beforeunload', function() {
 *     NcSignalRClient.stop();
 * });
 */
