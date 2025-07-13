/**
 * Image Annotation Tool - jQuery Implementation
 * Features: Drawing tools, multiple comments, JSON save/load
 * Primary Color: #341F97
 */

(function() {
    'use strict';

    // Global variables
    var annotationTool = {
        canvas: null,
        ctx: null,
        isDrawing: false,
        currentTool: 'select',
        currentAnnotation: null,
        annotations: [],
        comments: [],
        selectedAnnotation: null,
        undoStack: [],
        redoStack: [],
        autoSaveInterval: null,
        settings: {
            strokeColor: '#341F97',
            fillColor: '#341F9750',
            strokeWidth: 2,
            autoSaveInterval: 5,
            showAnnotationNumbers: true,
            enableSnapToGrid: false
        }
    };

    // Annotation object constructor
    function Annotation(id, type, startX, startY, endX, endY, properties) {
        this.id = id || Date.now();
        this.type = type;
        this.startX = startX;
        this.startY = startY;
        this.endX = endX;
        this.endY = endY;
        this.properties = properties || {};
        this.comments = [];
        this.selected = false;
        this.created = new Date();
    }

    // Comment object constructor
    function Comment(id, annotationId, text, type, author) {
        this.id = id || Date.now();
        this.annotationId = annotationId || null; // null for general comments
        this.text = text;
        this.type = type || 'general'; // 'general' or 'annotation'
        this.author = author || 'Current User';
        this.created = new Date();
    }

    // Initialize the annotation tool
    function initializeAnnotationTool() {
        // Get canvas and context
        annotationTool.canvas = document.getElementById('annotationCanvas');
        annotationTool.ctx = annotationTool.canvas.getContext('2d');

        // Load saved settings
        loadSettings();

        // Set up event listeners
        setupEventListeners();

        // Initialize canvas
        setupCanvas();

        // Load any existing annotations
        loadSavedAnnotations();

        // Setup auto-save
        setupAutoSave();

        console.log('Image Annotation Tool initialized successfully');
    }

    // Set up all event listeners
    function setupEventListeners() {
        // Tab navigation
        $(document).on('click', '.tab-link', function(e) {
            e.preventDefault();
            var targetTab = $(this).data('tab');
            switchTab(targetTab);
        });

        // Tool selection
        $(document).on('click', '.tool-btn', function(e) {
            e.preventDefault();
            $('.tool-btn').removeClass('active');
            $(this).addClass('active');
            annotationTool.currentTool = $(this).data('tool');
            updateCanvasCursor();
        });

        // Canvas events
        $(annotationTool.canvas).on('mousedown', handleMouseDown);
        $(annotationTool.canvas).on('mousemove', handleMouseMove);
        $(annotationTool.canvas).on('mouseup', handleMouseUp);
        $(annotationTool.canvas).on('click', handleCanvasClick);

        // Color and width controls
        $('#strokeColor').on('change', function() {
            annotationTool.settings.strokeColor = $(this).val();
        });

        $('#fillColor').on('change', function() {
            annotationTool.settings.fillColor = $(this).val();
        });

        $('#strokeWidth').on('input', function() {
            annotationTool.settings.strokeWidth = parseInt($(this).val());
            $('#strokeWidthValue').text($(this).val() + 'px');
        });

        // Action buttons
        $('#clearAnnotations').on('click', clearAllAnnotations);
        $('#undoAnnotation').on('click', undoLastAction);
        $('#redoAnnotation').on('click', redoLastAction);

        // Comment functionality
        $('#addGeneralComment').on('click', showAddCommentDialog);
        $('#saveAnnotationComment').on('click', saveAnnotationComment);

        // Save/Load functionality
        $('#saveAnnotations').on('click', saveAnnotationsToLocalStorage);
        $('#exportAnnotations').on('click', exportAnnotationsToFile);
        $('#loadAnnotations').on('click', loadAnnotationsFromFile);
        $('#annotationFile').on('change', handleFileSelect);

        // Settings
        $('#saveSettings').on('click', saveSettings);
        $('#resetSettings').on('click', resetSettings);

        // Image upload
        $('#imageFileInput').on('change', handleImageUpload);
        $('#loadImageForAnnotation').on('click', loadSelectedImage);

        // Keyboard shortcuts
        $(document).on('keydown', handleKeyboardShortcuts);
    }

    // Setup canvas properties
    function setupCanvas() {
        annotationTool.ctx.lineCap = 'round';
        annotationTool.ctx.lineJoin = 'round';
        updateCanvasCursor();
    }

    // Switch between tabs
    function switchTab(tabName) {
        $('.tab-link').removeClass('active');
        $('.tab-panel').removeClass('active');
        
        $(`[data-tab="${tabName}"]`).addClass('active');
        $(`#tab-${tabName}`).addClass('active');

        // Refresh annotations list if switching to comments tab
        if (tabName === 'comments') {
            refreshCommentsList();
        }

        // Refresh saved annotations list if switching to save-load tab
        if (tabName === 'save-load') {
            refreshSavedAnnotationsList();
        }
    }

    // Update canvas cursor based on current tool
    function updateCanvasCursor() {
        var cursor = 'default';
        switch (annotationTool.currentTool) {
            case 'select':
                cursor = 'default';
                break;
            case 'rectangle':
            case 'circle':
                cursor = 'crosshair';
                break;
            case 'arrow':
                cursor = 'crosshair';
                break;
            case 'text':
                cursor = 'text';
                break;
            case 'freehand':
                cursor = 'pointer';
                break;
        }
        $(annotationTool.canvas).css('cursor', cursor);
    }

    // Handle mouse down events
    function handleMouseDown(e) {
        if (annotationTool.currentTool === 'select') {
            handleSelectTool(e);
            return;
        }

        var rect = annotationTool.canvas.getBoundingClientRect();
        var startX = e.clientX - rect.left;
        var startY = e.clientY - rect.top;

        annotationTool.isDrawing = true;
        annotationTool.currentAnnotation = new Annotation(
            null,
            annotationTool.currentTool,
            startX,
            startY,
            startX,
            startY,
            {
                strokeColor: annotationTool.settings.strokeColor,
                fillColor: annotationTool.settings.fillColor,
                strokeWidth: annotationTool.settings.strokeWidth
            }
        );

        // For freehand drawing, start the path
        if (annotationTool.currentTool === 'freehand') {
            annotationTool.currentAnnotation.path = [{ x: startX, y: startY }];
        }
    }

    // Handle mouse move events
    function handleMouseMove(e) {
        if (!annotationTool.isDrawing || !annotationTool.currentAnnotation) return;

        var rect = annotationTool.canvas.getBoundingClientRect();
        var currentX = e.clientX - rect.left;
        var currentY = e.clientY - rect.top;

        if (annotationTool.currentTool === 'freehand') {
            // Add point to freehand path
            annotationTool.currentAnnotation.path.push({ x: currentX, y: currentY });
        } else {
            // Update end coordinates for other tools
            annotationTool.currentAnnotation.endX = currentX;
            annotationTool.currentAnnotation.endY = currentY;
        }

        // Redraw canvas with current annotation
        redrawCanvas();
        drawCurrentAnnotation();
    }

    // Handle mouse up events
    function handleMouseUp(e) {
        if (!annotationTool.isDrawing) return;

        annotationTool.isDrawing = false;

        // Add completed annotation to the list
        if (annotationTool.currentAnnotation) {
            // Save state for undo
            saveState();
            
            annotationTool.annotations.push(annotationTool.currentAnnotation);
            annotationTool.currentAnnotation = null;
            
            redrawCanvas();
        }
    }

    // Handle canvas clicks for text tool
    function handleCanvasClick(e) {
        if (annotationTool.currentTool === 'text') {
            var rect = annotationTool.canvas.getBoundingClientRect();
            var x = e.clientX - rect.left;
            var y = e.clientY - rect.top;

            var text = prompt('Enter text:');
            if (text && text.trim()) {
                var textAnnotation = new Annotation(
                    null,
                    'text',
                    x,
                    y,
                    x,
                    y,
                    {
                        text: text,
                        strokeColor: annotationTool.settings.strokeColor,
                        fontSize: 16,
                        fontFamily: 'Arial'
                    }
                );

                saveState();
                annotationTool.annotations.push(textAnnotation);
                redrawCanvas();
            }
        }
    }

    // Handle select tool functionality
    function handleSelectTool(e) {
        var rect = annotationTool.canvas.getBoundingClientRect();
        var x = e.clientX - rect.left;
        var y = e.clientY - rect.top;

        // Find annotation at click point
        var clickedAnnotation = findAnnotationAtPoint(x, y);
        
        // Clear previous selection
        annotationTool.annotations.forEach(function(ann) {
            ann.selected = false;
        });

        if (clickedAnnotation) {
            clickedAnnotation.selected = true;
            annotationTool.selectedAnnotation = clickedAnnotation;
            showAnnotationComments(clickedAnnotation);
        } else {
            annotationTool.selectedAnnotation = null;
            hideAnnotationComments();
        }

        redrawCanvas();
    }

    // Find annotation at specific point
    function findAnnotationAtPoint(x, y) {
        for (var i = annotationTool.annotations.length - 1; i >= 0; i--) {
            var ann = annotationTool.annotations[i];
            
            switch (ann.type) {
                case 'rectangle':
                    if (isPointInRectangle(x, y, ann)) return ann;
                    break;
                case 'circle':
                    if (isPointInCircle(x, y, ann)) return ann;
                    break;
                case 'text':
                    if (isPointNearText(x, y, ann)) return ann;
                    break;
                case 'freehand':
                    if (isPointNearPath(x, y, ann)) return ann;
                    break;
            }
        }
        return null;
    }

    // Point-in-shape detection functions
    function isPointInRectangle(x, y, ann) {
        var minX = Math.min(ann.startX, ann.endX);
        var maxX = Math.max(ann.startX, ann.endX);
        var minY = Math.min(ann.startY, ann.endY);
        var maxY = Math.max(ann.startY, ann.endY);
        
        return x >= minX && x <= maxX && y >= minY && y <= maxY;
    }

    function isPointInCircle(x, y, ann) {
        var centerX = (ann.startX + ann.endX) / 2;
        var centerY = (ann.startY + ann.endY) / 2;
        var radius = Math.sqrt(Math.pow(ann.endX - ann.startX, 2) + Math.pow(ann.endY - ann.startY, 2)) / 2;
        
        var distance = Math.sqrt(Math.pow(x - centerX, 2) + Math.pow(y - centerY, 2));
        return distance <= radius;
    }

    function isPointNearText(x, y, ann) {
        // Simple bounding box check for text
        var textWidth = ann.properties.text.length * 10; // Rough estimate
        return Math.abs(x - ann.startX) <= textWidth && Math.abs(y - ann.startY) <= 20;
    }

    function isPointNearPath(x, y, ann) {
        if (!ann.path) return false;
        
        for (var i = 0; i < ann.path.length; i++) {
            var point = ann.path[i];
            var distance = Math.sqrt(Math.pow(x - point.x, 2) + Math.pow(y - point.y, 2));
            if (distance <= 10) return true;
        }
        return false;
    }

    // Draw current annotation being created
    function drawCurrentAnnotation() {
        if (!annotationTool.currentAnnotation) return;

        var ann = annotationTool.currentAnnotation;
        annotationTool.ctx.strokeStyle = ann.properties.strokeColor;
        annotationTool.ctx.fillStyle = ann.properties.fillColor;
        annotationTool.ctx.lineWidth = ann.properties.strokeWidth;

        drawAnnotation(ann);
    }

    // Draw a single annotation
    function drawAnnotation(ann) {
        annotationTool.ctx.strokeStyle = ann.properties.strokeColor || '#341F97';
        annotationTool.ctx.fillStyle = ann.properties.fillColor || '#341F9750';
        annotationTool.ctx.lineWidth = ann.properties.strokeWidth || 2;

        // Add selection highlight
        if (ann.selected) {
            annotationTool.ctx.shadowColor = '#FFD700';
            annotationTool.ctx.shadowBlur = 10;
        }

        switch (ann.type) {
            case 'rectangle':
                drawRectangle(ann);
                break;
            case 'circle':
                drawCircle(ann);
                break;
            case 'arrow':
                drawArrow(ann);
                break;
            case 'text':
                drawText(ann);
                break;
            case 'freehand':
                drawFreehand(ann);
                break;
        }

        // Reset shadow
        annotationTool.ctx.shadowColor = 'transparent';
        annotationTool.ctx.shadowBlur = 0;

        // Draw annotation number if enabled
        if (annotationTool.settings.showAnnotationNumbers && ann.id) {
            drawAnnotationNumber(ann);
        }
    }

    // Drawing functions for different shapes
    function drawRectangle(ann) {
        var width = ann.endX - ann.startX;
        var height = ann.endY - ann.startY;
        
        annotationTool.ctx.fillRect(ann.startX, ann.startY, width, height);
        annotationTool.ctx.strokeRect(ann.startX, ann.startY, width, height);
    }

    function drawCircle(ann) {
        var centerX = (ann.startX + ann.endX) / 2;
        var centerY = (ann.startY + ann.endY) / 2;
        var radius = Math.sqrt(Math.pow(ann.endX - ann.startX, 2) + Math.pow(ann.endY - ann.startY, 2)) / 2;
        
        annotationTool.ctx.beginPath();
        annotationTool.ctx.arc(centerX, centerY, radius, 0, 2 * Math.PI);
        annotationTool.ctx.fill();
        annotationTool.ctx.stroke();
    }

    function drawArrow(ann) {
        var headLength = 15;
        var angle = Math.atan2(ann.endY - ann.startY, ann.endX - ann.startX);
        
        // Draw line
        annotationTool.ctx.beginPath();
        annotationTool.ctx.moveTo(ann.startX, ann.startY);
        annotationTool.ctx.lineTo(ann.endX, ann.endY);
        annotationTool.ctx.stroke();
        
        // Draw arrowhead
        annotationTool.ctx.beginPath();
        annotationTool.ctx.moveTo(ann.endX, ann.endY);
        annotationTool.ctx.lineTo(
            ann.endX - headLength * Math.cos(angle - Math.PI / 6),
            ann.endY - headLength * Math.sin(angle - Math.PI / 6)
        );
        annotationTool.ctx.moveTo(ann.endX, ann.endY);
        annotationTool.ctx.lineTo(
            ann.endX - headLength * Math.cos(angle + Math.PI / 6),
            ann.endY - headLength * Math.sin(angle + Math.PI / 6)
        );
        annotationTool.ctx.stroke();
    }

    function drawText(ann) {
        annotationTool.ctx.font = `${ann.properties.fontSize || 16}px ${ann.properties.fontFamily || 'Arial'}`;
        annotationTool.ctx.fillStyle = ann.properties.strokeColor;
        annotationTool.ctx.fillText(ann.properties.text, ann.startX, ann.startY);
    }

    function drawFreehand(ann) {
        if (!ann.path || ann.path.length < 2) return;
        
        annotationTool.ctx.beginPath();
        annotationTool.ctx.moveTo(ann.path[0].x, ann.path[0].y);
        
        for (var i = 1; i < ann.path.length; i++) {
            annotationTool.ctx.lineTo(ann.path[i].x, ann.path[i].y);
        }
        
        annotationTool.ctx.stroke();
    }

    function drawAnnotationNumber(ann) {
        var index = annotationTool.annotations.indexOf(ann) + 1;
        var x = ann.startX;
        var y = ann.startY - 5;
        
        // Draw background circle
        annotationTool.ctx.fillStyle = '#341F97';
        annotationTool.ctx.beginPath();
        annotationTool.ctx.arc(x, y, 10, 0, 2 * Math.PI);
        annotationTool.ctx.fill();
        
        // Draw number
        annotationTool.ctx.fillStyle = '#ffffff';
        annotationTool.ctx.font = '12px Arial';
        annotationTool.ctx.textAlign = 'center';
        annotationTool.ctx.fillText(index.toString(), x, y + 4);
        annotationTool.ctx.textAlign = 'left';
    }

    // Redraw entire canvas
    function redrawCanvas() {
        // Clear canvas
        annotationTool.ctx.clearRect(0, 0, annotationTool.canvas.width, annotationTool.canvas.height);
        
        // Draw background image if loaded
        var bgImage = document.getElementById('backgroundImage');
        if (bgImage && bgImage.src && bgImage.complete) {
            annotationTool.ctx.drawImage(bgImage, 0, 0, annotationTool.canvas.width, annotationTool.canvas.height);
        }
        
        // Draw all annotations
        annotationTool.annotations.forEach(function(ann) {
            drawAnnotation(ann);
        });
    }

    // State management for undo/redo
    function saveState() {
        annotationTool.undoStack.push(JSON.stringify(annotationTool.annotations));
        annotationTool.redoStack = []; // Clear redo stack when new action is performed
        
        // Limit undo stack size
        if (annotationTool.undoStack.length > 50) {
            annotationTool.undoStack.shift();
        }
    }

    // Clear all annotations
    function clearAllAnnotations(e) {
        e.preventDefault();
        
        if (confirm('Are you sure you want to clear all annotations? This action cannot be undone.')) {
            saveState();
            annotationTool.annotations = [];
            annotationTool.selectedAnnotation = null;
            redrawCanvas();
            refreshCommentsList();
        }
    }

    // Undo last action
    function undoLastAction(e) {
        e.preventDefault();
        
        if (annotationTool.undoStack.length > 0) {
            annotationTool.redoStack.push(JSON.stringify(annotationTool.annotations));
            var previousState = annotationTool.undoStack.pop();
            annotationTool.annotations = JSON.parse(previousState);
            redrawCanvas();
        }
    }

    // Redo last undone action
    function redoLastAction(e) {
        e.preventDefault();
        
        if (annotationTool.redoStack.length > 0) {
            annotationTool.undoStack.push(JSON.stringify(annotationTool.annotations));
            var nextState = annotationTool.redoStack.pop();
            annotationTool.annotations = JSON.parse(nextState);
            redrawCanvas();
        }
    }

    // Comment management functions
    function showAddCommentDialog(e) {
        e.preventDefault();
        
        var text = prompt('Enter your comment:');
        if (text && text.trim()) {
            var comment = new Comment(null, null, text.trim(), 'general', 'Current User');
            annotationTool.comments.push(comment);
            refreshCommentsList();
        }
    }

    function saveAnnotationComment(e) {
        e.preventDefault();
        
        var commentText = $('#newAnnotationComment').val().trim();
        if (commentText && annotationTool.selectedAnnotation) {
            var comment = new Comment(
                null,
                annotationTool.selectedAnnotation.id,
                commentText,
                'annotation',
                'Current User'
            );
            
            annotationTool.comments.push(comment);
            annotationTool.selectedAnnotation.comments.push(comment);
            
            $('#newAnnotationComment').val('');
            refreshCommentsList();
            showAnnotationComments(annotationTool.selectedAnnotation);
        }
    }

    function showAnnotationComments(annotation) {
        $('#selectedAnnotationComments').show();
        var commentsList = $('#annotationCommentsList');
        commentsList.empty();
        
        var annotationComments = annotationTool.comments.filter(function(comment) {
            return comment.annotationId === annotation.id;
        });
        
        annotationComments.forEach(function(comment) {
            commentsList.append(createCommentElement(comment));
        });
    }

    function hideAnnotationComments() {
        $('#selectedAnnotationComments').hide();
    }

    function refreshCommentsList() {
        var commentsList = $('#commentsList');
        commentsList.empty();
        
        annotationTool.comments.forEach(function(comment) {
            commentsList.append(createCommentElement(comment));
        });
    }

    function createCommentElement(comment) {
        var typeLabel = comment.type === 'general' ? 'General' : 'Annotation';
        var timeStr = comment.created.toLocaleString();
        
        return $(`
            <div class="comment-item" data-comment-id="${comment.id}">
                <div class="comment-header">
                    <span class="comment-type">${typeLabel}</span>
                    <span class="comment-time">${timeStr}</span>
                </div>
                <div class="comment-text">${comment.text}</div>
            </div>
        `);
    }

    // Save/Load functionality
    function saveAnnotationsToLocalStorage(e) {
        e.preventDefault();
        
        var name = $('#annotationName').val().trim() || 'Untitled_' + Date.now();
        var data = {
            name: name,
            created: new Date(),
            annotations: annotationTool.annotations,
            comments: annotationTool.comments
        };
        
        var savedAnnotations = JSON.parse(localStorage.getItem('savedAnnotations') || '[]');
        savedAnnotations.push(data);
        localStorage.setItem('savedAnnotations', JSON.stringify(savedAnnotations));
        
        $('#annotationName').val('');
        refreshSavedAnnotationsList();
        
        abp.notify.success('Annotations saved successfully!');
    }

    function exportAnnotationsToFile(e) {
        e.preventDefault();
        
        var name = $('#annotationName').val().trim() || 'annotations';
        var data = {
            name: name,
            created: new Date(),
            annotations: annotationTool.annotations,
            comments: annotationTool.comments,
            settings: annotationTool.settings
        };
        
        var blob = new Blob([JSON.stringify(data, null, 2)], { type: 'application/json' });
        var url = URL.createObjectURL(blob);
        
        var a = document.createElement('a');
        a.href = url;
        a.download = name + '_annotations.json';
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
        
        $('#annotationName').val('');
    }

    function loadAnnotationsFromFile(e) {
        e.preventDefault();
        $('#annotationFile').click();
    }

    function handleFileSelect(e) {
        var file = e.target.files[0];
        if (!file) return;
        
        var reader = new FileReader();
        reader.onload = function(e) {
            try {
                var data = JSON.parse(e.target.result);
                
                if (data.annotations && Array.isArray(data.annotations)) {
                    annotationTool.annotations = data.annotations;
                    annotationTool.comments = data.comments || [];
                    
                    if (data.settings) {
                        Object.assign(annotationTool.settings, data.settings);
                        applySettingsToUI();
                    }
                    
                    redrawCanvas();
                    refreshCommentsList();
                    
                    abp.notify.success('Annotations loaded successfully!');
                } else {
                    abp.notify.error('Invalid annotation file format.');
                }
            } catch (error) {
                abp.notify.error('Error loading annotation file: ' + error.message);
            }
        };
        
        reader.readAsText(file);
    }

    function refreshSavedAnnotationsList() {
        var savedList = $('#savedAnnotationsList');
        savedList.empty();
        
        var savedAnnotations = JSON.parse(localStorage.getItem('savedAnnotations') || '[]');
        
        savedAnnotations.forEach(function(item, index) {
            var timeStr = new Date(item.created).toLocaleString();
            var element = $(`
                <div class="saved-item">
                    <div>
                        <div class="saved-item-name">${item.name}</div>
                        <small class="text-muted">${timeStr}</small>
                    </div>
                    <div class="saved-item-actions">
                        <a href="#" class="btn btn-sm btn-primary" data-action="load" data-index="${index}">Load</a>
                        <a href="#" class="btn btn-sm btn-warning" data-action="export" data-index="${index}">Export</a>
                        <a href="#" class="btn btn-sm btn-danger" data-action="delete" data-index="${index}">Delete</a>
                    </div>
                </div>
            `);
            
            savedList.append(element);
        });
        
        // Handle saved annotation actions
        $('.saved-item-actions a').off('click').on('click', function(e) {
            e.preventDefault();
            
            var action = $(this).data('action');
            var index = $(this).data('index');
            var savedAnnotations = JSON.parse(localStorage.getItem('savedAnnotations') || '[]');
            var item = savedAnnotations[index];
            
            switch (action) {
                case 'load':
                    annotationTool.annotations = item.annotations || [];
                    annotationTool.comments = item.comments || [];
                    redrawCanvas();
                    refreshCommentsList();
                    abp.notify.success('Annotations loaded successfully!');
                    break;
                    
                case 'export':
                    var blob = new Blob([JSON.stringify(item, null, 2)], { type: 'application/json' });
                    var url = URL.createObjectURL(blob);
                    var a = document.createElement('a');
                    a.href = url;
                    a.download = item.name + '_annotations.json';
                    document.body.appendChild(a);
                    a.click();
                    document.body.removeChild(a);
                    URL.revokeObjectURL(url);
                    break;
                    
                case 'delete':
                    if (confirm('Are you sure you want to delete this annotation set?')) {
                        savedAnnotations.splice(index, 1);
                        localStorage.setItem('savedAnnotations', JSON.stringify(savedAnnotations));
                        refreshSavedAnnotationsList();
                        abp.notify.success('Annotation set deleted.');
                    }
                    break;
            }
        });
    }

    // Settings management
    function loadSettings() {
        var saved = localStorage.getItem('annotationToolSettings');
        if (saved) {
            try {
                Object.assign(annotationTool.settings, JSON.parse(saved));
                applySettingsToUI();
            } catch (e) {
                console.warn('Failed to load settings:', e);
            }
        }
    }

    function saveSettings(e) {
        e.preventDefault();
        
        // Get settings from UI
        annotationTool.settings.strokeColor = $('#defaultStrokeColor').val();
        annotationTool.settings.fillColor = $('#defaultFillColor').val();
        annotationTool.settings.autoSaveInterval = parseInt($('#autoSaveInterval').val());
        annotationTool.settings.showAnnotationNumbers = $('#showAnnotationNumbers').is(':checked');
        annotationTool.settings.enableSnapToGrid = $('#enableSnapToGrid').is(':checked');
        
        // Save to localStorage
        localStorage.setItem('annotationToolSettings', JSON.stringify(annotationTool.settings));
        
        // Apply settings
        applySettingsToUI();
        setupAutoSave();
        
        abp.notify.success('Settings saved successfully!');
    }

    function resetSettings(e) {
        e.preventDefault();
        
        if (confirm('Are you sure you want to reset all settings to defaults?')) {
            annotationTool.settings = {
                strokeColor: '#341F97',
                fillColor: '#341F9750',
                strokeWidth: 2,
                autoSaveInterval: 5,
                showAnnotationNumbers: true,
                enableSnapToGrid: false
            };
            
            applySettingsToUI();
            localStorage.removeItem('annotationToolSettings');
            
            abp.notify.success('Settings reset to defaults.');
        }
    }

    function applySettingsToUI() {
        $('#strokeColor').val(annotationTool.settings.strokeColor);
        $('#fillColor').val(annotationTool.settings.fillColor);
        $('#strokeWidth').val(annotationTool.settings.strokeWidth);
        $('#strokeWidthValue').text(annotationTool.settings.strokeWidth + 'px');
        
        $('#defaultStrokeColor').val(annotationTool.settings.strokeColor);
        $('#defaultFillColor').val(annotationTool.settings.fillColor);
        $('#autoSaveInterval').val(annotationTool.settings.autoSaveInterval);
        $('#showAnnotationNumbers').prop('checked', annotationTool.settings.showAnnotationNumbers);
        $('#enableSnapToGrid').prop('checked', annotationTool.settings.enableSnapToGrid);
    }

    // Auto-save functionality
    function setupAutoSave() {
        if (annotationTool.autoSaveInterval) {
            clearInterval(annotationTool.autoSaveInterval);
        }
        
        if (annotationTool.settings.autoSaveInterval > 0) {
            annotationTool.autoSaveInterval = setInterval(function() {
                var data = {
                    name: 'AutoSave_' + new Date().toISOString(),
                    created: new Date(),
                    annotations: annotationTool.annotations,
                    comments: annotationTool.comments
                };
                
                localStorage.setItem('annotationToolAutoSave', JSON.stringify(data));
                console.log('Auto-saved annotations');
            }, annotationTool.settings.autoSaveInterval * 60 * 1000);
        }
    }

    function loadSavedAnnotations() {
        var autoSaved = localStorage.getItem('annotationToolAutoSave');
        if (autoSaved) {
            try {
                var data = JSON.parse(autoSaved);
                if (data.annotations && data.annotations.length > 0) {
                    if (confirm('Auto-saved annotations found. Would you like to restore them?')) {
                        annotationTool.annotations = data.annotations;
                        annotationTool.comments = data.comments || [];
                        redrawCanvas();
                        refreshCommentsList();
                    }
                }
            } catch (e) {
                console.warn('Failed to load auto-saved annotations:', e);
            }
        }
    }

    // Image upload functionality
    function handleImageUpload(e) {
        var file = e.target.files[0];
        if (!file) return;
        
        var reader = new FileReader();
        reader.onload = function(e) {
            $('#previewImage').attr('src', e.target.result);
            $('#imagePreview').show();
        };
        
        reader.readAsDataURL(file);
    }

    function loadSelectedImage(e) {
        e.preventDefault();
        
        var previewSrc = $('#previewImage').attr('src');
        if (previewSrc) {
            var bgImage = document.getElementById('backgroundImage');
            bgImage.onload = function() {
                // Resize canvas to match image
                annotationTool.canvas.width = Math.min(bgImage.naturalWidth, 1200);
                annotationTool.canvas.height = Math.min(bgImage.naturalHeight, 800);
                
                redrawCanvas();
                $('#imageUploadModal').modal('hide');
            };
            
            bgImage.src = previewSrc;
        }
    }

    // Keyboard shortcuts
    function handleKeyboardShortcuts(e) {
        if (e.ctrlKey || e.metaKey) {
            switch (e.key) {
                case 'z':
                    e.preventDefault();
                    if (e.shiftKey) {
                        redoLastAction(e);
                    } else {
                        undoLastAction(e);
                    }
                    break;
                case 's':
                    e.preventDefault();
                    saveAnnotationsToLocalStorage(e);
                    break;
            }
        }
        
        // Tool shortcuts
        switch (e.key) {
            case 'v':
                $('.tool-btn[data-tool="select"]').click();
                break;
            case 'r':
                $('.tool-btn[data-tool="rectangle"]').click();
                break;
            case 'c':
                $('.tool-btn[data-tool="circle"]').click();
                break;
            case 'a':
                $('.tool-btn[data-tool="arrow"]').click();
                break;
            case 't':
                $('.tool-btn[data-tool="text"]').click();
                break;
            case 'f':
                $('.tool-btn[data-tool="freehand"]').click();
                break;
            case 'Delete':
                if (annotationTool.selectedAnnotation) {
                    var index = annotationTool.annotations.indexOf(annotationTool.selectedAnnotation);
                    if (index > -1) {
                        saveState();
                        annotationTool.annotations.splice(index, 1);
                        annotationTool.selectedAnnotation = null;
                        redrawCanvas();
                    }
                }
                break;
        }
    }

    // Public API
    window.ImageAnnotationTool = {
        init: initializeAnnotationTool,
        loadImage: function(imageUrl) {
            var bgImage = document.getElementById('backgroundImage');
            bgImage.onload = function() {
                annotationTool.canvas.width = Math.min(bgImage.naturalWidth, 1200);
                annotationTool.canvas.height = Math.min(bgImage.naturalHeight, 800);
                redrawCanvas();
            };
            bgImage.src = imageUrl;
        },
        getAnnotations: function() {
            return {
                annotations: annotationTool.annotations,
                comments: annotationTool.comments,
                settings: annotationTool.settings
            };
        },
        setAnnotations: function(data) {
            annotationTool.annotations = data.annotations || [];
            annotationTool.comments = data.comments || [];
            if (data.settings) {
                Object.assign(annotationTool.settings, data.settings);
                applySettingsToUI();
            }
            redrawCanvas();
            refreshCommentsList();
        }
    };

    // Initialize when document is ready
    $(document).ready(function() {
        // Only initialize if the annotation tool container exists
        if ($('#annotationToolContainer').length > 0) {
            initializeAnnotationTool();
        }
    });

})();