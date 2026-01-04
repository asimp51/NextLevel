class KanbanConnections {
  constructor(kanbanInstance) {
    this.kanban = kanbanInstance;
    this.connections = {};
    this.init();
  }

  init() {
    this.createConnectionControls();
    this.setupEventListeners();
  }

  createConnectionControls() {
    // Add connection controls to DOM
    const controlsHTML = `
      <div class="connection-controls">
        <button id="toggle-connections">Show Connections</button>
        <button id="open-connections-panel">Connections Panel</button>
      </div>
      <div class="connections-panel">
        <h3>Task Connections</h3>
        <div id="connections-list"></div>
      </div>
    `;
    document.body.insertAdjacentHTML('beforeend', controlsHTML);
    
    // Initialize SVG for connection lines
    const svg = document.createElementNS("http://www.w3.org/2000/svg", "svg");
    svg.id = "connection-lines";
    svg.classList.add('connection-line');
    svg.style.position = 'absolute';
    svg.style.top = '0';
    svg.style.left = '0';
    svg.style.width = '100%';
    svg.style.height = '100%';
    document.querySelector('.kanban-container').appendChild(svg);
  }

  setupEventListeners() {
    document.getElementById('toggle-connections').addEventListener('click', this.toggleConnections.bind(this));
    document.getElementById('open-connections-panel').addEventListener('click', () => {
      document.querySelector('.connections-panel').classList.toggle('open');
    });
    
    // Example of how you might add connections (in real app, this would come from your data)
    document.querySelectorAll('.kanban-item').forEach(item => {
      item.addEventListener('click', (e) => {
        if(e.ctrlKey) {
          this.handleConnectionCreation(item);
        }
      });
      
      item.addEventListener('mouseenter', this.highlightConnections.bind(this, item));
      item.addEventListener('mouseleave', this.removeHighlights.bind(this));
    });
  }

  handleConnectionCreation(item) {
    // In a real implementation, you'd have a way to select which task to connect to
    const taskId = item.dataset.eid;
    const connectedTaskId = prompt("Enter ID of task to connect to:");
    
    if(connectedTaskId) {
      this.addConnection(taskId, connectedTaskId, 'related');
      this.updateConnectionsDisplay();
    }
  }

  addConnection(taskId1, taskId2, type) {
    if(!this.connections[taskId1]) this.connections[taskId1] = [];
    if(!this.connections[taskId2]) this.connections[taskId2] = [];
    
    this.connections[taskId1].push({ taskId: taskId2, type });
    this.connections[taskId2].push({ taskId: taskId1, type });
  }

  updateConnectionsDisplay() {
    // Update connection badges
    document.querySelectorAll('.connection-badge').forEach(badge => badge.remove());
    
    Object.keys(this.connections).forEach(taskId => {
      const item = document.querySelector(`.kanban-item[data-eid="${taskId}"]`);
      if(item && this.connections[taskId].length > 0) {
        const badge = document.createElement('div');
        badge.className = 'connection-badge';
        badge.textContent = this.connections[taskId].length;
        item.appendChild(badge);
      }
    });
    
    // Redraw connection lines
    this.drawConnectionLines();
  }

  drawConnectionLines() {
    const svg = document.getElementById('connection-lines');
    svg.innerHTML = '';
    
    Object.keys(this.connections).forEach(sourceTaskId => {
      const sourceItem = document.querySelector(`.kanban-item[data-eid="${sourceTaskId}"]`);
      if(!sourceItem) return;
      
      const sourceRect = sourceItem.getBoundingClientRect();
      const containerRect = document.querySelector('.kanban-container').getBoundingClientRect();
      
      const sourceX = sourceRect.left + sourceRect.width/2 - containerRect.left;
      const sourceY = sourceRect.top + sourceRect.height/2 - containerRect.top;
      
      this.connections[sourceTaskId].forEach(connection => {
        const targetItem = document.querySelector(`.kanban-item[data-eid="${connection.taskId}"]`);
        if(!targetItem) return;
        
        const targetRect = targetItem.getBoundingClientRect();
        const targetX = targetRect.left + targetRect.width/2 - containerRect.left;
        const targetY = targetRect.top + targetRect.height/2 - containerRect.top;
        
        const line = document.createElementNS("http://www.w3.org/2000/svg", "path");
        const curve = 50; // curve amount
        
        // Create a curved path
        const path = `M${sourceX},${sourceY} 
                     C${sourceX + curve},${sourceY} 
                     ${targetX - curve},${targetY} 
                     ${targetX},${targetY}`;
        
        line.setAttribute('d', path);
        line.setAttribute('stroke', this.getConnectionColor(connection.type));
        line.setAttribute('stroke-width', '2');
        line.setAttribute('fill', 'none');
        line.setAttribute('opacity', '0.7');
        svg.appendChild(line);
      });
    });
  }

  getConnectionColor(type) {
    const colors = {
      'related': '#4CAF50',
      'dependency': '#2196F3',
      'blocking': '#F44336'
    };
    return colors[type] || '#9E9E9E';
  }

  highlightConnections(item) {
    const taskId = item.dataset.eid;
    if(!this.connections[taskId]) return;
    
    item.classList.add('highlight-connection');
    this.connections[taskId].forEach(connection => {
      const connectedItem = document.querySelector(`.kanban-item[data-eid="${connection.taskId}"]`);
      if(connectedItem) {
        connectedItem.classList.add('highlight-connection');
      }
    });
  }

  removeHighlights() {
    document.querySelectorAll('.highlight-connection').forEach(item => {
      item.classList.remove('highlight-connection');
    });
  }

  toggleConnections() {
    const lines = document.getElementById('connection-lines');
    lines.style.display = lines.style.display === 'none' ? 'block' : 'none';
  }
}