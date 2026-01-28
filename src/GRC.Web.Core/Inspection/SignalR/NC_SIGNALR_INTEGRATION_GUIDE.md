# NC Communication SignalR Integration Guide

This guide explains how to enable real-time SignalR communication for **both** internal and external users viewing NC (Non-Conformity) details.

## Current State (Polling for External)
- **Internal Users**: Real-time via existing ChatHub SignalR
- **External Users**: Polling every 5 seconds

## Future State (Full SignalR)
- **Both Internal & External**: Real-time via dedicated NcCommunicationHub using Groups

## Files Created (Ready to Use)

### Backend
1. `NcCommunicationHub.cs` - The SignalR hub with group support
2. `INcCommunicationBroadcaster` - Interface for broadcasting
3. `NcCommunicationBroadcaster` - Implementation using hub groups

### Frontend
1. `nc-signalr-client.js` - JavaScript client for external portal

---

## Step-by-Step Integration

### Step 1: Register Hub in Startup.cs

In `GRC.Web.Mvc/Startup/Startup.cs`, add the hub endpoint:

```csharp
// In Configure method, inside app.UseEndpoints:
app.UseEndpoints(endpoints =>
{
    // ... existing endpoints ...

    // Add NC Communication Hub (allows anonymous for external users)
    endpoints.MapHub<NcCommunicationHub>("/signalr-nc");
});
```

### Step 2: Update InspectionsAppService

Replace the current `BroadcastNcCommunication` method:

```csharp
// Add dependency
private readonly INcCommunicationBroadcaster _ncBroadcaster;

// In constructor
public InspectionsAppService(
    // ... existing params ...
    INcCommunicationBroadcaster ncBroadcaster)  // Add this
{
    // ... existing assignments ...
    _ncBroadcaster = ncBroadcaster;
}

// Replace BroadcastNcCommunication method:
private async Task BroadcastNcCommunication(int inspectionId, string ncId, CommunicationDto communication, string action)
{
    try
    {
        var message = new NcCommunicationMessageDto
        {
            InspectionId = inspectionId,
            NcId = ncId,
            MessageId = communication.Id,
            Message = communication.Message,
            UserId = communication.UserId,
            UserName = communication.UserName,
            IsExternal = communication.IsExternal,
            Timestamp = communication.Timestamp,
            TimeAgo = GetTimeAgo(communication.Timestamp),
            AttachmentIds = communication.AttachmentIds,
            Action = action
        };

        if (action == "add")
        {
            await _ncBroadcaster.BroadcastMessage(inspectionId, ncId, message);
        }
        else if (action == "delete")
        {
            await _ncBroadcaster.BroadcastMessageDeleted(inspectionId, ncId, communication.Id);
        }
    }
    catch (Exception ex)
    {
        Logger.Error("Error broadcasting NC communication via SignalR", ex);
    }
}
```

### Step 3: Update Internal User JavaScript (NcDetails.js)

Replace the `initSignalR` function:

```javascript
// =================== SIGNALR SETUP ===================

var ncHubConnection = null;

function initSignalR() {
    // Connect to dedicated NC hub instead of chat hub
    ncHubConnection = new signalR.HubConnectionBuilder()
        .withUrl("/signalr-nc")
        .withAutomaticReconnect()
        .build();

    // Handle incoming messages
    ncHubConnection.on("receiveNcMessage", function (message) {
        if (message.inspectionId === inspectionId && message.ncId === ncId) {
            handleNewMessage(message);
        }
    });

    // Handle message deletions
    ncHubConnection.on("receiveNcMessageDeleted", function (data) {
        handleMessageDeleted(data.messageId);
    });

    // Handle file uploads
    ncHubConnection.on("receiveNcFileUploaded", function (fileInfo) {
        handleFileUploaded(fileInfo);
    });

    // Handle file status changes
    ncHubConnection.on("receiveNcFileStatusChanged", function (data) {
        handleFileStatusChanged(data.fileId, data.status);
    });

    // Start connection and join room
    ncHubConnection.start()
        .then(function () {
            console.log("Connected to NC hub");
            ncHubConnection.invoke("JoinNcRoom", inspectionId, ncId, false, null);
        })
        .catch(function (err) {
            console.error("Error connecting to NC hub:", err);
        });
}

function handleNewMessage(message) {
    // Append message to chat without full reload
    var html = renderSingleMessage(message);
    $('#chatContainer').append(html);
    scrollToBottom();
}

function handleMessageDeleted(messageId) {
    $('#msg-' + messageId).fadeOut(300, function () {
        $(this).remove();
        if ($('#chatContainer .chat-message').length === 0) {
            $('#chatContainer').html('<div class="text-center text-muted py-4">...</div>');
        }
    });
}

// Clean up on page unload
$(window).on('beforeunload', function () {
    if (ncHubConnection) {
        ncHubConnection.invoke("LeaveNcRoom", inspectionId, ncId);
        ncHubConnection.stop();
    }
});
```

### Step 4: Update External Portal (_ExternalLayout.cshtml)

Add SignalR client library:

```html
<!-- Before closing </body> tag -->
<script src="https://cdnjs.cloudflare.com/ajax/libs/microsoft-signalr/6.0.0/signalr.min.js"></script>
```

### Step 5: Update External Portal (Index.cshtml)

Include the client and initialize:

```html
@section Scripts {
    <script src="~/view-resources/Views/ExternalInspection/nc-signalr-client.js"></script>
    <script>
        $(document).ready(function () {
            var accessToken = $('#accessToken').val();
            var inspectionId = parseInt($('#inspectionId').val());
            var ncId = $('#ncId').val();

            // Initialize SignalR client
            NcSignalRClient.init(inspectionId, ncId, accessToken);

            // Handle new messages (append without reload)
            NcSignalRClient.onMessageReceived = function(message) {
                appendMessageToChat(message);
            };

            // Handle message deletions
            NcSignalRClient.onMessageDeleted = function(data) {
                $('#msg-' + data.messageId).fadeOut(300, function() {
                    $(this).remove();
                });
            };

            // REMOVE the polling code (startPolling, stopPolling, loadCommunicationsSilent)
            // ...

            function appendMessageToChat(msg) {
                // Build HTML for single message and append
                var html = buildMessageHtml(msg);
                $('#chatContainer').append(html);
                scrollToBottom();
            }
        });
    </script>
}
```

---

## Benefits of New Approach

| Feature | Polling (Current) | SignalR Groups (New) |
|---------|------------------|---------------------|
| Latency | 0-5 seconds | Instant |
| Server Load | Higher (constant requests) | Lower (push only) |
| Battery (Mobile) | Higher drain | Lower drain |
| Typing Disruption | Possible (full reload) | None (append only) |
| Bandwidth | Higher | Lower |
| Scalability | Limited | Better |

---

## Rollback

If issues occur, simply:
1. Remove the hub endpoint from Startup.cs
2. Revert InspectionsAppService to use `IOnlineClientManager`
3. Keep polling code in external portal
4. Internal users fall back to ChatHub

---

## Testing Checklist

- [ ] Internal user sends message → appears instantly for other internal users
- [ ] Internal user sends message → appears instantly for external users
- [ ] External user sends message → appears instantly for internal users
- [ ] External user sends message → appears instantly for other external users
- [ ] Message deletion syncs in real-time
- [ ] File upload notification works
- [ ] File status change (accept/reject) syncs
- [ ] Connection reconnects after network interruption
- [ ] Leaving page cleans up connection properly
