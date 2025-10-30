<template>
  <div>
    <h2>Products</h2>
    <input v-model="search" placeholder="Search" />
    <button @click="loadProducts">Search</button>
    <ul>
      <li v-for="p in products" :key="p.id">
        <strong>{{ p.name }}</strong> - <span v-html="p.description"></span> <!-- XSS vulnerability -->
        <br />Price: {{ p.price }}
      </li>
    </ul>
  </div>
</template>
<script>
import { getProducts } from '../api';
export default {
  data() {
    return { products: [], search: '' };
  },
  methods: {
    async loadProducts() {
      this.products = await getProducts(this.search);
    }
  },
  mounted() {
    this.loadProducts();
  }
};
</script>
