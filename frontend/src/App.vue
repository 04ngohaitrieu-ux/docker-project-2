<template>
  <div class="container">
    <div class="card">
      <h1>🚀 Docker Full Stack App</h1>
      <div class="content">
        <p class="subtitle">Vue.js 3 + ASP.NET Core + SQL Server</p>
        
        <div class="section">
          <h2>📝 Add Item</h2>
          <div class="input-group">
            <input 
              v-model="newItem" 
              @keyup.enter="addItem"
              type="text" 
              placeholder="Enter item name..."
              class="input"
            >
            <button @click="addItem" class="btn btn-primary">Add</button>
          </div>
        </div>

        <div class="section">
          <h2>📋 Items List</h2>
          <div v-if="loading" class="loading">Loading...</div>
          <div v-else-if="items.length === 0" class="empty">
            No items yet. Add one to get started!
          </div>
          <ul v-else class="list">
            <li v-for="item in items" :key="item.id" class="list-item">
              <span>{{ item.name }}</span>
              <button @click="deleteItem(item.id)" class="btn btn-danger">Delete</button>
            </li>
          </ul>
        </div>

        <div class="info">
          <p><strong>Frontend:</strong> Vue.js 3 on Port 5173</p>
          <p><strong>Backend:</strong> ASP.NET Core on Port 5000</p>
          <p><strong>Database:</strong> SQL Server on Port 1433</p>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import axios from 'axios'

export default {
  name: 'App',
  data() {
    return {
      items: [],
      newItem: '',
      loading: false
    }
  },
  mounted() {
    this.fetchItems()
  },
  methods: {
    async fetchItems() {
      this.loading = true
      try {
        const response = await axios.get('http://localhost:5000/api/items')
        this.items = response.data
      } catch (error) {
        console.error('Error fetching items:', error)
        // Mock data for demo
        this.items = [
          { id: 1, name: 'Welcome to Docker Project' },
          { id: 2, name: 'Vue.js + ASP.NET Core' }
        ]
      }
      this.loading = false
    },
    async addItem() {
      if (!this.newItem.trim()) return
      
      try {
        const response = await axios.post('http://localhost:5000/api/items', {
          name: this.newItem
        })
        this.items.push(response.data)
        this.newItem = ''
      } catch (error) {
        console.error('Error adding item:', error)
        // Mock add for demo
        this.items.push({
          id: Date.now(),
          name: this.newItem
        })
        this.newItem = ''
      }
    },
    async deleteItem(id) {
      try {
        await axios.delete(`http://localhost:5000/api/items/${id}`)
        this.items = this.items.filter(item => item.id !== id)
      } catch (error) {
        console.error('Error deleting item:', error)
        this.items = this.items.filter(item => item.id !== id)
      }
    }
  }
}
</script>

<style scoped>
.container {
  padding: 20px;
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
}

.card {
  background: white;
  border-radius: 10px;
  box-shadow: 0 10px 40px rgba(0, 0, 0, 0.2);
  padding: 30px;
  max-width: 600px;
  width: 100%;
}

h1 {
  color: #667eea;
  margin-bottom: 10px;
  text-align: center;
  font-size: 2em;
}

.subtitle {
  text-align: center;
  color: #666;
  margin-bottom: 30px;
  font-size: 1.1em;
}

.section {
  margin: 25px 0;
}

.section h2 {
  color: #333;
  margin-bottom: 15px;
  font-size: 1.3em;
}

.input-group {
  display: flex;
  gap: 10px;
  margin-bottom: 20px;
}

.input {
  flex: 1;
  padding: 12px;
  border: 2px solid #e0e0e0;
  border-radius: 5px;
  font-size: 1em;
  transition: border-color 0.3s;
}

.input:focus {
  outline: none;
  border-color: #667eea;
}

.btn {
  padding: 12px 20px;
  border: none;
  border-radius: 5px;
  font-size: 1em;
  cursor: pointer;
  transition: all 0.3s;
  font-weight: 600;
}

.btn-primary {
  background: #667eea;
  color: white;
}

.btn-primary:hover {
  background: #5568d3;
  transform: translateY(-2px);
  box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
}

.btn-danger {
  background: #ff6b6b;
  color: white;
  padding: 8px 12px;
  font-size: 0.9em;
}

.btn-danger:hover {
  background: #ee5a52;
}

.list {
  list-style: none;
  padding: 0;
}

.list-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px;
  background: #f5f5f5;
  border-radius: 5px;
  margin-bottom: 10px;
}

.loading, .empty {
  text-align: center;
  padding: 20px;
  color: #999;
  font-size: 1.1em;
}

.info {
  background: #f0f4ff;
  border-left: 4px solid #667eea;
  padding: 15px;
  border-radius: 5px;
  margin-top: 20px;
  font-size: 0.95em;
}

.info p {
  margin: 5px 0;
  color: #333;
}
</style>
