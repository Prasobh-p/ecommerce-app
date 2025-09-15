<template>
  <div class="container">
    <h2 class="page-title">🛒 Products</h2>

    <!-- Search & Filter -->
    <div class="filters">
      <input
        v-model="search"
        placeholder="Search products..."
        @input="fetchProducts"
        class="search-box"
      />
      <select v-model="category" @change="fetchProducts" class="dropdown">
        <option value="">All Categories</option>
        <option value="Electronics">Electronics</option>
        <option value="Fashion">Fashion</option>
      </select>
    </div>

    <!-- Product Grid -->
    <div class="grid">
      <div v-for="p in products" :key="p.id" class="card">
        <img :src="`http://localhost:5188${p.imageUrl}`" alt="product" />
        <h3>{{ p.name }}</h3>
        <p class="price">₹ {{ p.price.toLocaleString() }}</p>
        <router-link :to="`/products/${p.id}`" class="btn">View Details</router-link>
      </div>
    </div>
  </div>
</template>

<script>
import axios from "axios";

export default {
  data() {
    return {
      products: [],
      search: "",
      category: ""
    };
  },
  methods: {
    async fetchProducts() {
      const res = await axios.get("http://localhost:5188/api/products", {
        params: { search: this.search, category: this.category }
      });
      this.products = res.data.products;
    }
  },
  mounted() {
    this.fetchProducts();
  }
};
</script>

<style scoped>
.container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 20px;
}

.page-title {
  text-align: center;
  margin-bottom: 25px;
  font-size: 28px;
  color: #333;
}

.filters {
  display: flex;
  justify-content: center;
  gap: 15px;
  margin-bottom: 25px;
}

.search-box,
.dropdown {
  padding: 8px 12px;
  border: 1px solid #ccc;
  border-radius: 6px;
  font-size: 14px;
}

.grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
  gap: 20px;
}

.card {
  background: #fff;
  border-radius: 10px;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
  padding: 15px;
  text-align: center;
  transition: transform 0.2s ease, box-shadow 0.2s ease;
}

.card:hover {
  transform: translateY(-5px);
  box-shadow: 0 6px 15px rgba(0, 0, 0, 0.15);
}

.card img {
  max-width: 100%;
  height: 180px;
  object-fit: cover;
  border-radius: 8px;
  margin-bottom: 10px;
}

.price {
  font-weight: bold;
  color: #007bff;
  margin: 8px 0;
}

.btn {
  display: inline-block;
  margin-top: 10px;
  padding: 8px 14px;
  background-color: #007bff;
  color: white;
  border-radius: 6px;
  text-decoration: none;
  transition: background-color 0.2s ease;
}

.btn:hover {
  background-color: #0056b3;
}
</style>
