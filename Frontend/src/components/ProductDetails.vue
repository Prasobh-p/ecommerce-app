<template>
  <div v-if="product">
    <h2>{{ product.name }}</h2>
    <img :src="`http://localhost:5188${product.imageUrl}`" alt="product" style="width:200px;" />
    <p>₹ {{ product.price }}</p>
    <p>Category: {{ product.category }}</p>
    <p v-if="product.isInStock">✅ In Stock</p>
    <p v-else>❌ Out of Stock</p>

    <h3>Related Products</h3>
    <div class="grid">
      <div v-for="r in related" :key="r.id" class="card">
        <img :src="`http://localhost:5188${r.imageUrl}`" alt="related" />
        <p>{{ r.name }}</p>
      </div>
    </div>
  </div>
  <div v-else>
    <p>Loading product...</p>
  </div>
</template>

<script>
import axios from 'axios'

export default {
  props: ['id'],
  data() {
    return {
      product: null,
      related: []
    }
  },
  async mounted() {
    try {
      const productRes = await axios.get(`http://localhost:5188/api/products/${this.$route.params.id}`)
      this.product = productRes.data

      const relatedRes = await axios.get(`http://localhost:5188/api/products/${this.$route.params.id}/related`)
      this.related = relatedRes.data
    } catch (err) {
      console.error(err)
    }
  }
}
</script>

<style>
.grid {
  display: flex;
  flex-wrap: wrap;
  gap: 15px;
}
.card {
  border: 1px solid #ccc;
  padding: 10px;
  width: 150px;
  text-align: center;
}
.card img {
  max-width: 100%;
  height: 100px;
  object-fit: cover;
}
</style>
